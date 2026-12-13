using MovieTools.App.Helpers;
using MovieTools.Core.Collections;
using MovieTools.Core.Movies;
using MovieTools.Core.Playlists;
using MovieTools.Core.Settings;

namespace MovieTools.App;

public partial class SoundtracksPage : UserControl
{
    private const int MaxListed = 10;

    private readonly AppSettings _settings;
    private readonly MovieCatalog _catalog;
    private readonly CreationPanel _create;
    private readonly Dictionary<string, bool> _exists = new(StringComparer.OrdinalIgnoreCase);
    private TrackList _tracks = new([]);
    private string? _currentId;
    private string? _currentPath;
    private string? _problem;
    private string _signature = "";
    private DateTime _fileStamp;
    private bool _filling;
    private bool _busy;

    public SoundtracksPage(AppSettings settings, MovieCatalog catalog)
    {
        InitializeComponent();
        _settings = settings;
        _catalog = catalog;

        _create = new CreationPanel(settings, catalog, "Soundtracks", FileTemplates.Playlist([]))
        {
            Dock = DockStyle.Fill
        };
        tabCreate.Controls.Add(_create);
        ShowStatus();
    }

    public bool IsBusy => _busy || _create.IsBusy;

    public async Task RefreshIfChangedAsync()
    {
        if (tabSoundtracks.SelectedTab != tabTracks)
        {
            await _create.RefreshIfChangedAsync();
            return;
        }

        await LoadPlaylistsAsync();
        RefreshOpenPlaylist();
    }

    public bool ConfirmDiscard()
    {
        if (_currentId is null || !_tracks.IsDirty) return true;

        var answer = MessageBox.Show($"Save changes to {_currentId}?", "Soundtracks",
            MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

        return answer switch
        {
            DialogResult.Yes => Save(),
            DialogResult.No => true,
            _ => false
        };
    }

    private void TabSoundtracks_SelectedIndexChanged(object sender, EventArgs e) =>
        _ = RefreshIfChangedAsync();

    private void ListPlaylists_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_filling || listPlaylists.SelectedItem is not string id || id == _currentId) return;

        if (ConfirmDiscard())
        {
            OpenPlaylist(id);
            return;
        }

        _filling = true;
        listPlaylists.SelectedItem = _currentId;
        _filling = false;
    }

    private void TableTracks_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Delete) return;

        e.Handled = true;
        RemoveSelected();
    }

    private void BtnTracksAdd_Click(object sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Add tracks",
            Multiselect = true,
            InitialDirectory = _settings.LastTracksFolder,
            Filter = "Audio|*.mp3;*.flac;*.wav;*.m4a;*.aac;*.ogg;*.opus;*.wma|All files|*.*"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        _settings.LastTracksFolder = Path.GetDirectoryName(dialog.FileNames[0]) ?? "";

        var result = _tracks.Add(dialog.FileNames);
        ShowTracks(Enumerable.Range(_tracks.Tracks.Count - result.Added, result.Added));

        if (result.Duplicates.Count > 0)
            ShowDuplicates(result.Duplicates);
    }

    private void BtnTracksRemove_Click(object sender, EventArgs e) => RemoveSelected();

    private void BtnTracksUp_Click(object sender, EventArgs e) => MoveSelected(_tracks.MoveUp);

    private void BtnTracksDown_Click(object sender, EventArgs e) => MoveSelected(_tracks.MoveDown);

    private void BtnTracksSave_Click(object sender, EventArgs e) => Save();

    private async Task LoadPlaylistsAsync()
    {
        string signature = Signature();
        if (!Visible || _busy || signature == _signature) return;

        string movieLog = _settings.MovieLogPath;
        string folder = _settings.SoundtracksFolder;

        var problems = new List<string>();
        if (!File.Exists(movieLog)) problems.Add("No movie log");
        if (!Directory.Exists(folder)) problems.Add("No folder: Soundtracks");

        List<string> ids = [];
        string? failure = null;

        _busy = true;
        try
        {
            if (problems.Count == 0)
                ids = await Task.Run(() => ExistingIds(movieLog, folder));
        }
        catch (Exception ex)
        {
            failure = ex.Message;
        }
        finally
        {
            _busy = false;
        }

        if (IsDisposed) return;

        if (failure is null)
        {
            _signature = signature;
            _problem = problems.Count > 0 ? string.Join(" · ", problems) : null;
            FillPlaylists(ids);
            return;
        }

        _problem = failure;
        ShowStatus();
    }

    private List<string> ExistingIds(string movieLog, string folder)
    {
        _catalog.Refresh(movieLog);

        var ids = _catalog.Entries
            .Select(entry => entry.Id)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        var missing = new CollectionFolder(folder, CollectionNaming.Playlists.Extension)
            .Scan(ids).Missing
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        return [.. ids.Where(id => !missing.Contains(id)).Order(StringComparer.OrdinalIgnoreCase)];
    }

    private void FillPlaylists(List<string> ids)
    {
        int index;
        _filling = true;
        try
        {
            listPlaylists.BeginUpdate();
            listPlaylists.Items.Clear();
            listPlaylists.Items.AddRange([.. ids]);
            index = _currentId is null ? -1 : ids.IndexOf(_currentId);
            listPlaylists.SelectedIndex = index;
        }
        finally
        {
            listPlaylists.EndUpdate();
            _filling = false;
        }

        if (index < 0 && _currentId is not null)
        {
            _currentId = null;
            _tracks = new TrackList([]);
            _exists.Clear();
            ShowTracks();
            return;
        }

        ShowStatus();
    }

    private void OpenPlaylist(string id)
    {
        string path = PathOf(id);
        try
        {
            DateTime stamp = File.GetLastWriteTimeUtc(path);
            _tracks = new TrackList(PlaylistFile.Read(path));
            _fileStamp = stamp;
            _currentId = id;
            _currentPath = path;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _tracks = new TrackList([]);
            _currentId = null;
            _currentPath = null;
            _exists.Clear();
            ShowTracks();
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        _exists.Clear();
        ShowTracks();
    }

    private bool Save()
    {
        if (_currentId is null || _currentPath is null || !_tracks.IsDirty) return true;

        string path = _currentPath;
        if (ChangedOutside(path) && !ConfirmOverwrite()) return false;

        try
        {
            PlaylistFile.Save(path, _tracks.Tracks);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }

        _fileStamp = File.GetLastWriteTimeUtc(path);
        _tracks.MarkSaved();
        ShowStatus();
        return true;
    }

    private void RefreshOpenPlaylist()
    {
        if (!Visible || _currentId is null || _currentPath is null) return;

        bool moved = !string.Equals(_currentPath, PathOf(_currentId), StringComparison.OrdinalIgnoreCase);
        if (!_tracks.IsDirty && (moved || ChangedOutside(_currentPath)))
        {
            OpenPlaylist(_currentId);
            return;
        }

        if (_tracks.Tracks.All(track => Exists(track) == File.Exists(track))) return;

        _exists.Clear();
        ShowTracks(SelectedIndexes());
    }

    private bool ChangedOutside(string path) =>
        File.Exists(path) && File.GetLastWriteTimeUtc(path) != _fileStamp;

    private static bool ConfirmOverwrite() =>
        MessageBox.Show("The playlist was changed outside the program. Overwrite it with your version?",
            "Soundtracks", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2) == DialogResult.Yes;

    private static void ShowDuplicates(List<string> duplicates)
    {
        var names = duplicates.Take(MaxListed).Select(path => Path.GetFileName(path));
        string text = "Already in the playlist:" + Environment.NewLine + string.Join(Environment.NewLine, names);
        if (duplicates.Count > MaxListed)
            text += Environment.NewLine + $"…and {duplicates.Count - MaxListed} more";

        MessageBox.Show(text, "Soundtracks", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void RemoveSelected()
    {
        var selected = SelectedIndexes();
        if (selected.Count == 0) return;

        _tracks.Remove(selected);
        ShowTracks();
    }

    private void MoveSelected(Func<IEnumerable<int>, List<int>> move)
    {
        var selected = SelectedIndexes();
        if (selected.Count == 0) return;

        ShowTracks(move(selected));
    }

    private void ShowTracks(IEnumerable<int>? select = null)
    {
        tableTracks.SuspendLayout();
        tableTracks.Rows.Clear();
        for (int i = 0; i < _tracks.Tracks.Count; i++)
        {
            string track = _tracks.Tracks[i];
            string name = Path.GetFileName(track) ?? "";
            string folder = Path.GetDirectoryName(track) ?? "";

            var row = tableTracks.Rows[tableTracks.Rows.Add(i + 1, name, folder)];
            row.Cells[columnTrackName.Index].ToolTipText = track;

            if (Exists(track)) continue;

            row.DefaultCellStyle.ForeColor = Color.Firebrick;
            row.DefaultCellStyle.SelectionForeColor = Color.Firebrick;
        }
        tableTracks.ResumeLayout();

        SelectRows(select);
        ShowStatus();
    }

    private void SelectRows(IEnumerable<int>? indexes)
    {
        tableTracks.ClearSelection();
        if (indexes is null) return;

        bool first = true;
        foreach (int index in indexes)
        {
            if ((uint)index >= (uint)tableTracks.Rows.Count) continue;

            if (first)
            {
                tableTracks.CurrentCell = tableTracks.Rows[index].Cells[columnTrackName.Index];
                first = false;
            }

            tableTracks.Rows[index].Selected = true;
        }
    }

    private void ShowStatus()
    {
        bool open = _currentId is not null;
        int missing = open ? _tracks.Tracks.Count(track => !Exists(track)) : 0;

        fieldTracksCount.Text = _problem
            ?? (open ? $"Tracks: {_tracks.Tracks.Count}" : $"Playlists: {listPlaylists.Items.Count}");
        fieldTracksCount.ForeColor = _problem is null ? SystemColors.ControlText : Color.Firebrick;

        var parts = new List<string>();
        if (missing > 0) parts.Add($"Missing: {missing}");
        if (_tracks.IsDirty) parts.Add("Unsaved");

        fieldTracksState.Text = string.Join(" · ", parts);
        fieldTracksState.ForeColor = missing > 0 ? Color.Firebrick : SystemColors.ControlText;

        bool any = open && _tracks.Tracks.Count > 0;
        btnTracksAdd.Enabled = open;
        btnTracksRemove.Enabled = any;
        btnTracksUp.Enabled = any;
        btnTracksDown.Enabled = any;
        btnTracksSave.Enabled = _tracks.IsDirty;
    }

    private bool Exists(string track)
    {
        if (!_exists.TryGetValue(track, out bool exists))
            _exists[track] = exists = File.Exists(track);

        return exists;
    }

    private List<int> SelectedIndexes() =>
        [.. tableTracks.SelectedRows.Cast<DataGridViewRow>().Select(row => row.Index)];

    private string PathOf(string id) =>
        Path.Combine(_settings.SoundtracksFolder, id + CollectionNaming.Playlists.Extension);

    private string Signature() => PathStamp.Of(_settings.MovieLogPath, _settings.SoundtracksFolder);
}