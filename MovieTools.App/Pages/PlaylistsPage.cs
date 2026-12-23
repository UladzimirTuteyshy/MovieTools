using MovieTools.Core;
using MovieTools.Core.Collections;
using MovieTools.Core.Movies;
using MovieTools.Core.Playlists;
using MovieTools.Core.Settings;

namespace MovieTools.App;

public partial class PlaylistsPage : UserControl
{
    private const int MaxListed = 10;

    private readonly AppSettings _settings;
    private readonly FileListPanel _playlists;
    private readonly CreationPanel _create;
    private readonly Dictionary<string, bool> _exists = new(StringComparer.OrdinalIgnoreCase);
    private TrackList _tracks = new([]);
    private string? _currentId;
    private string? _currentPath;
    private DateTime _fileStamp;

    public PlaylistsPage(AppSettings settings, MovieCatalog catalog)
    {
        InitializeComponent();
        columnTrackNumber.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
        _settings = settings;

        _playlists = new FileListPanel(settings, catalog, CollectionSources.Playlists, PlaylistFile.Read, "Tracks", countUnique: true)
        {
            Dock = DockStyle.Fill
        };
        _playlists.SelectedIdChanged += Playlists_SelectedIdChanged;
        _playlists.FileDeleted += Playlists_FileDeleted;
        splitTracks.Panel1.Controls.Add(_playlists);

        _create = new CreationPanel(settings, catalog, CollectionSources.Playlists, FileTemplates.Playlist([]))
        {
            Dock = DockStyle.Fill
        };
        tabPlaylistsCreate.Controls.Add(_create);

        ShowStatus();
    }

    public bool IsBusy => _create.IsBusy;

    public async Task RefreshIfChangedAsync()
    {
        if (tabPlaylists.SelectedTab != tabPlaylistsTracks)
        {
            await _create.RefreshIfChangedAsync();
            return;
        }

        await _playlists.RefreshIfChangedAsync();
        RefreshOpenPlaylist();
        ShowStatus();
    }

    public bool ConfirmDiscard()
    {
        if (_currentId is null || !_tracks.IsDirty) return true;

        var answer = MessageBox.Show($"Save changes to {_currentId}?", CollectionSources.Playlists,
            MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

        return answer switch
        {
            DialogResult.Yes => Save(),
            DialogResult.No => true,
            _ => false
        };
    }

    public bool PrepareForRewrite()
    {
        if (!ConfirmDiscard()) return false;

        CloseCurrent();
        return true;
    }

    private void TabPlaylists_SelectedIndexChanged(object sender, EventArgs e) =>
        _ = RefreshIfChangedAsync();

    private void Playlists_SelectedIdChanged(object? sender, EventArgs e)
    {
        if (_playlists.SelectedId is not { } id
            || string.Equals(id, _currentId, StringComparison.OrdinalIgnoreCase)) return;

        if (ConfirmDiscard())
            OpenPlaylist(id);
        else
            _playlists.SelectId(_currentId);
    }

    private void Playlists_FileDeleted(object? sender, string id)
    {
        if (string.Equals(id, _currentId, StringComparison.OrdinalIgnoreCase))
            CloseCurrent();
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
            InitialDirectory = _settings.LastPlaylistsFolder.Length > 0 ? _settings.LastPlaylistsFolder : _settings.MusicFolder,
            Filter = "Audio|*.mp3;*.flac;*.wav;*.m4a;*.aac;*.ogg;*.opus;*.wma|All files|*.*"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        _settings.LastPlaylistsFolder = Path.GetDirectoryName(dialog.FileNames[0]) ?? "";

        var result = _tracks.Add(dialog.FileNames);
        ShowTracks(Enumerable.Range(_tracks.Tracks.Count - result.Added, result.Added));

        if (result.Duplicates.Count > 0)
            ShowDuplicates(result.Duplicates);
    }

    private void BtnTracksRemove_Click(object sender, EventArgs e) => RemoveSelected();

    private void BtnTracksUp_Click(object sender, EventArgs e) => MoveSelected(_tracks.MoveUp);

    private void BtnTracksDown_Click(object sender, EventArgs e) => MoveSelected(_tracks.MoveDown);

    private void BtnTracksSave_Click(object sender, EventArgs e) => Save();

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
            CloseCurrent();
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        _exists.Clear();
        ShowTracks();
    }

    private void CloseCurrent()
    {
        _tracks = new TrackList([]);
        _currentId = null;
        _currentPath = null;
        _exists.Clear();
        _playlists.SelectId(null);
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
        _playlists.SetItems(_currentId, [.. _tracks.Tracks]);
        ShowStatus();
        return true;
    }

    private bool ChangedOutside(string path) =>
        File.Exists(path) && File.GetLastWriteTimeUtc(path) != _fileStamp;

    private static bool ConfirmOverwrite() =>
        MessageBox.Show("The playlist was changed outside the program. Overwrite it with your version?",
            CollectionSources.Playlists, MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2) == DialogResult.Yes;

    private static void ShowDuplicates(List<string> duplicates)
    {
        var names = duplicates.Take(MaxListed).Select(path => Path.GetFileName(path));
        string text = "Already in the playlist:" + Environment.NewLine + string.Join(Environment.NewLine, names);
        if (duplicates.Count > MaxListed)
            text += Environment.NewLine + $"…and {duplicates.Count - MaxListed} more";

        MessageBox.Show(text, CollectionSources.Playlists, MessageBoxButtons.OK, MessageBoxIcon.Information);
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

    private void RefreshOpenPlaylist()
    {
        if (!Visible || _currentId is null || _currentPath is null) return;

        if (!File.Exists(_currentPath))
        {
            if (!_tracks.IsDirty) CloseCurrent();
            return;
        }

        bool moved = !string.Equals(_currentPath, PathOf(_currentId), StringComparison.OrdinalIgnoreCase);
        if (!_tracks.IsDirty && moved)
        {
            CloseCurrent();
            return;
        }

        if (!_tracks.IsDirty && ChangedOutside(_currentPath))
        {
            OpenPlaylist(_currentId);
            return;
        }

        if (_tracks.Tracks.All(track => Exists(track) == File.Exists(track))) return;

        _exists.Clear();
        ShowTracks(SelectedIndexes());
    }

    private void ShowTracks(IEnumerable<int>? select = null)
    {
        tableTracks.SuspendLayout();
        tableTracks.Rows.Clear();
        for (int i = 0; i < _tracks.Tracks.Count; i++)
        {
            string track = _tracks.Tracks[i];
            string name = Path.GetFileName(track) ?? "";

            var row = tableTracks.Rows[tableTracks.Rows.Add(i + 1, name)];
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
        bool noMusic = _settings.MusicFolder.Length > 0 && !Directory.Exists(_settings.MusicFolder);

        var parts = new List<string>();
        if (noMusic) parts.Add("Music folder not found");
        if (missing > 0) parts.Add($"Missing: {missing}");
        if (_tracks.IsDirty) parts.Add("Unsaved");

        fieldTracksState.Text = string.Join(" · ", parts);
        fieldTracksState.ForeColor = noMusic || missing > 0 ? Color.Firebrick : SystemColors.ControlText;
        toolTipHints.SetToolTip(fieldTracksState, noMusic
            ? "The music folder was not found. Check the folder or choose it again in Settings: the playlists can be updated there."
            : fieldTracksState.Text);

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

    private CollectionSource SourceOf() =>
        CollectionSources.Find(_settings, CollectionSources.Playlists);

    private string PathOf(string id) => SourceOf().PathOf(id);
}