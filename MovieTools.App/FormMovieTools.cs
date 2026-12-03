using MovieTools.Core;

namespace MovieTools.App;

public partial class FormMovieTools : Form
{
    private readonly SettingsService _settingsService = new();
    private readonly AppSettings _settings;
    private readonly MovieCatalog _catalog = new();
    private readonly PostersPage _postersPage;
    private readonly FixIdsPage _fixIdsPage;
    private readonly Dictionary<Button, UserControl> _pages;
    private Button _activeButton;
    private bool _refreshingCatalog;

    public FormMovieTools()
    {
        InitializeComponent();
        _activeButton = btnNavPosters;
        _settings = _settingsService.Load();
        _postersPage = new PostersPage(_settings);
        _fixIdsPage = new FixIdsPage(_settings, _catalog);
        _fixIdsPage.Back += (_, _) => ShowPage(_activeButton);
        _fixIdsPage.FilesChanged += (_, _) => _postersPage.MarkStale();

        _pages = new()
        {
            [btnNavPosters] = _postersPage,
            [btnNavSoundtracks] = new SoundtracksPage(),
            [btnNavQuotes] = new QuotesPage(),
            [btnNavSettings] = new SettingsPage(_settings),
        };

        foreach (var page in _pages.Values.Append(_fixIdsPage))
        {
            page.Dock = DockStyle.Fill;
            page.Visible = false;
            panelPages.Controls.Add(page);
        }

        ShowPage(btnNavPosters);
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        ActiveControl = null;
        _ = RefreshCatalogAsync();
    }

    private void BtnNavPosters_Click(object sender, EventArgs e) => ShowPage(btnNavPosters);

    private void BtnNavSoundtracks_Click(object sender, EventArgs e) => ShowPage(btnNavSoundtracks);

    private void BtnNavQuotes_Click(object sender, EventArgs e) => ShowPage(btnNavQuotes);

    private void BtnNavSettings_Click(object sender, EventArgs e) => ShowPage(btnNavSettings);

    private void FormMovieTools_Activated(object sender, EventArgs e)
    {
        _postersPage.ReloadFolder();
        _ = RefreshCatalogAsync();
    }

    private void FormMovieTools_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (_postersPage.IsBusy || _fixIdsPage.IsBusy)
        {
            e.Cancel = true;
            MessageBox.Show("Wait until the operation finishes.", "MovieTools",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        SaveSettings();
        _fixIdsPage.ClearHistory();
    }

    private async Task RefreshCatalogAsync()
    {
        string path = _settings.MovieLogPath;
        if (_refreshingCatalog || !File.Exists(path)) return;

        _refreshingCatalog = true;
        try
        {
            await Task.Run(() => _catalog.Refresh(path));
        }
        catch (Exception)
        {
            return;
        }
        finally
        {
            _refreshingCatalog = false;
        }
    }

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
        _activeButton = active;
        _fixIdsPage.Visible = false;

        foreach (var (button, page) in _pages)
        {
            bool isActive = button == active;
            page.Visible = isActive;
            button.Enabled = !isActive;
        }

        ActiveControl = null;

        if (active == btnNavPosters)
            _postersPage.OnShown();
    }

    private void BtnFixIds_Click(object sender, EventArgs e)
    {
        foreach (var (button, page) in _pages)
        {
            page.Visible = false;
            button.Enabled = true;
        }

        _fixIdsPage.Visible = true;
        ActiveControl = null;
        _ = _fixIdsPage.LoadAsync();
    }
}