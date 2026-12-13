using MovieTools.App.Helpers;
using MovieTools.Core.Settings;

namespace MovieTools.App;

public partial class SettingsPage : UserControl
{
    private readonly AppSettings _settings;

    public SettingsPage(AppSettings settings)
    {
        InitializeComponent();
        _settings = settings;
        ShowPaths();
    }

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

    private void BtnSoundtracksFolder_Click(object sender, EventArgs e) =>
        ChooseFolder("Select the soundtracks folder", _settings.SoundtracksFolder, path => _settings.SoundtracksFolder = path);

    private void BtnQuotesFolder_Click(object sender, EventArgs e) =>
        ChooseFolder("Select the quotes folder", _settings.QuotesFolder, path => _settings.QuotesFolder = path);

    private void ChooseFolder(string description, string current, Action<string> store)
    {
        if (FolderDialog.Choose(description, current) is not { } folder) return;

        store(folder);
        ShowPaths();
    }

    private void ShowPaths()
    {
        PathLabels.Show(fieldExcel, _settings.MovieLogPath, "Select the movie log (xlsx)",
            File.Exists(_settings.MovieLogPath));
        ShowFolder(fieldPostersFolder, _settings.PostersFolder, "Select the posters folder");
        ShowFolder(fieldSoundtracksFolder, _settings.SoundtracksFolder, "Select the soundtracks folder");
        ShowFolder(fieldQuotesFolder, _settings.QuotesFolder, "Select the quotes folder");
    }

    private static void ShowFolder(Label label, string path, string hint) =>
        PathLabels.Show(label, path, hint, Directory.Exists(path));
}