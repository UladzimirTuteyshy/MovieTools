using MovieTools.App.Helpers;
using MovieTools.Core.Playlists;
using MovieTools.Core.Settings;
using System.ComponentModel;

namespace MovieTools.App;

public partial class SettingsPage : UserControl
{
    private const int MaxListed = 10;

    private readonly AppSettings _settings;
    private bool _busy;

    public SettingsPage(AppSettings settings)
    {
        InitializeComponent();
        _settings = settings;
        ShowPaths();
    }

    public event CancelEventHandler? RelinkStarting;

    public bool IsBusy => _busy;

    private void BtnExcel_Click(object sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Select the movie log",
            Filter = "Excel workbooks (*.xlsx)|*.xlsx",
            CheckFileExists = true,
            InitialDirectory = Path.GetDirectoryName(_settings.MovieLogPath) ?? ""
        };

        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        _settings.MovieLogPath = dialog.FileName;
        ShowPaths();
    }

    private void BtnPostersFolder_Click(object sender, EventArgs e) =>
        ChooseFolder("Select the posters folder", _settings.PostersFolder, path => _settings.PostersFolder = path);

    private void BtnPlaylistsFolder_Click(object sender, EventArgs e) =>
        ChooseFolder("Select the playlists folder", _settings.PlaylistsFolder, path => _settings.PlaylistsFolder = path);

    private void BtnQuotesFolder_Click(object sender, EventArgs e) =>
        ChooseFolder("Select the quotes folder", _settings.QuotesFolder, path => _settings.QuotesFolder = path);

    private async void BtnMusicFolder_Click(object sender, EventArgs e)
    {
        if (FolderDialog.Choose("Select the music folder", _settings.MusicFolder) is not { } folder) return;

        await ChangeMusicFolderAsync(folder);
        ShowPaths();
    }

    private void ChooseFolder(string description, string current, Action<string> store)
    {
        if (FolderDialog.Choose(description, current) is not { } folder) return;

        store(folder);
        ShowPaths();
    }

    private async Task ChangeMusicFolderAsync(string newFolder)
    {
        string oldFolder = _settings.MusicFolder;
        if (oldFolder.Length == 0 || SameFolder(oldFolder, newFolder))
        {
            _settings.MusicFolder = newFolder;
            return;
        }

        string playlists = _settings.PlaylistsFolder;
        RelinkScan? scan = null;

        SetBusy(true);
        try
        {
            if (Directory.Exists(playlists))
                scan = await Task.Run(() => PlaylistRelinker.Scan(playlists, oldFolder));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        finally
        {
            SetBusy(false);
        }

        if (scan is null || (scan.Playlists.Count == 0 && scan.Errors.Count == 0))
        {
            _settings.MusicFolder = newFolder;
            return;
        }

        if (scan.Playlists.Count == 0)
        {
            ShowNotChanged("Some playlists could not be read.", scan.Errors);
            return;
        }

        string question = $"{scan.Playlists.Count} playlists contain {scan.Tracks} tracks in {oldFolder}."
            + Environment.NewLine + Environment.NewLine + $"Point them to {newFolder}?";
        if (scan.Errors.Count > 0)
            question += Environment.NewLine + Environment.NewLine + $"Could not read {scan.Errors.Count} playlists.";

        var answer = MessageBox.Show(question, "Music folder", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
        if (answer == DialogResult.Cancel) return;

        if (answer == DialogResult.No)
        {
            _settings.MusicFolder = newFolder;
            return;
        }

        var starting = new CancelEventArgs();
        RelinkStarting?.Invoke(this, starting);
        if (starting.Cancel) return;

        RelinkResult result;
        SetBusy(true);
        try
        {
            result = await Task.Run(() => PlaylistRelinker.Apply(scan, oldFolder, newFolder));
        }
        finally
        {
            SetBusy(false);
        }

        if (result.Errors.Count == 0)
        {
            _settings.MusicFolder = newFolder;
            MessageBox.Show($"Updated {result.Playlists} playlists, {result.Tracks} tracks.", "Music folder",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        ShowNotChanged($"Updated {result.Playlists} of {scan.Playlists.Count} playlists.", result.Errors);
    }

    private static void ShowNotChanged(string summary, List<string> errors)
    {
        string failed = string.Join(Environment.NewLine, errors.Take(MaxListed));
        MessageBox.Show(
            $"{summary} The music folder was not changed, so the update can be repeated."
            + $"{Environment.NewLine}{Environment.NewLine}{failed}",
            "Music folder", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private static bool SameFolder(string first, string second) =>
        string.Equals(
            Path.TrimEndingDirectorySeparator(Path.GetFullPath(first)),
            Path.TrimEndingDirectorySeparator(Path.GetFullPath(second)),
            StringComparison.OrdinalIgnoreCase);

    private void SetBusy(bool busy)
    {
        _busy = busy;
        Enabled = !busy;
        UseWaitCursor = busy;
    }

    private void ShowPaths()
    {
        PathLabels.Show(fieldExcel, _settings.MovieLogPath, "Select the movie log (xlsx)",
            File.Exists(_settings.MovieLogPath));
        ShowFolder(fieldPostersFolder, _settings.PostersFolder, "Select the posters folder");
        ShowFolder(fieldPlaylistsFolder, _settings.PlaylistsFolder, "Select the playlists folder");
        ShowFolder(fieldMusicFolder, _settings.MusicFolder, "Select the music folder");
        ShowFolder(fieldQuotesFolder, _settings.QuotesFolder, "Select the quotes folder");
    }

    private static void ShowFolder(Label label, string path, string hint) =>
        PathLabels.Show(label, path, hint, Directory.Exists(path));
}