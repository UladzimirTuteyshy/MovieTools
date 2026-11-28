using MovieTools.Core;

namespace MovieTools.App;

public partial class FormMovieTools : Form
{
    private readonly SettingsService _settingsService = new();
    private readonly AppSettings _settings;
    private readonly PostersPage _postersPage;
    private readonly Dictionary<Button, UserControl> _pages;

    public FormMovieTools()
    {
        InitializeComponent();
        _settings = _settingsService.Load();
        _postersPage = new PostersPage(_settings);

        _pages = new()
        {
            [btnNavPosters] = _postersPage,
            [btnNavSoundtracks] = new SoundtracksPage(_settings),
            [btnNavQuotes] = new QuotesPage(_settings),
        };

        foreach (var page in _pages.Values)
        {
            page.Dock = DockStyle.Fill;
            page.Visible = false;
            panelPages.Controls.Add(page);
        }

        ShowMovieLogPath();
        ShowPage(btnNavPosters);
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
        ShowMovieLogPath();
    }

    private void BtnNavPosters_Click(object sender, EventArgs e) => ShowPage(btnNavPosters);

    private void BtnNavSoundtracks_Click(object sender, EventArgs e) => ShowPage(btnNavSoundtracks);

    private void BtnNavQuotes_Click(object sender, EventArgs e) => ShowPage(btnNavQuotes);

    private void FormMovieTools_Activated(object sender, EventArgs e) => _postersPage.ReloadFolder();

    private void FormMovieTools_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (_postersPage.IsBusy)
        {
            e.Cancel = true;
            MessageBox.Show("Wait until the operation finishes.", "MovieTools",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        SaveSettings();
    }

    private void ShowMovieLogPath() =>
        PathLabels.Show(fieldExcel, _settings.MovieLogPath, "Select the movie log (xlsx)",
            File.Exists(_settings.MovieLogPath));

    private void SaveSettings()
    {
        try
        {
            _settingsService.Save(_settings);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Settings were not saved: {ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void ShowPage(Button active)
    {
        foreach (var (button, page) in _pages)
        {
            bool isActive = button == active;
            page.Visible = isActive;
            button.Enabled = !isActive;
        }
        ActiveControl = null;
    }
}