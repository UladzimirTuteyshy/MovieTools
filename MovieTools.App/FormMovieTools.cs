using MovieTools.Core.Collections;
using MovieTools.Core.Movies;
using MovieTools.Core.Settings;

namespace MovieTools.App;

public partial class FormMovieTools : Form
{
    private readonly SettingsService _settingsService = new();
    private readonly AppSettings _settings;
    private readonly MovieCatalog _catalog = new();
    private readonly PostersPage _postersPage;
    private readonly FixIdsPage _fixIdsPage;
    private readonly UnsortedPage _unsortedPage;
    private readonly QuotesPage _quotesPage;
    private readonly PlaylistsPage _playlistsPage;
    private readonly SettingsPage _settingsPage;
    private readonly UserControl[] _toolPages;
    private readonly Dictionary<Button, UserControl> _pages;
    private bool _refreshingCatalog;

    public FormMovieTools()
    {
        InitializeComponent();
        _settings = _settingsService.Load();
        _postersPage = new PostersPage(_settings);
        _fixIdsPage = new FixIdsPage(_settings, _catalog);
        _unsortedPage = new UnsortedPage(_settings, _catalog);
        _quotesPage = new QuotesPage(_settings, _catalog);
        _playlistsPage = new PlaylistsPage(_settings, _catalog);
        _toolPages = [_fixIdsPage, _unsortedPage];

        _fixIdsPage.FilesChanged += (_, _) => _postersPage.MarkStale();
        _unsortedPage.FilesChanged += (_, _) => _postersPage.MarkStale();

        _settingsPage = new SettingsPage(_settings);
        _settingsPage.RelinkStarting += (_, e) => e.Cancel = !_playlistsPage.PrepareForRewrite();

        _pages = new()
        {
            [btnNavPosters] = _postersPage,
            [btnNavPlaylists] = _playlistsPage,
            [btnNavQuotes] = _quotesPage,
            [btnNavSettings] = _settingsPage,
        };

        foreach (var page in _pages.Values.Concat(_toolPages))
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

    private void BtnNavPlaylists_Click(object sender, EventArgs e) => ShowPage(btnNavPlaylists);

    private void BtnNavQuotes_Click(object sender, EventArgs e) => ShowPage(btnNavQuotes);

    private void BtnNavSettings_Click(object sender, EventArgs e) => ShowPage(btnNavSettings);

    private void BtnFixIds_Click(object sender, EventArgs e)
    {
        ShowToolPage(_fixIdsPage);
        _ = _fixIdsPage.LoadAsync();
    }

    private void BtnUnsorted_Click(object sender, EventArgs e)
    {
        ShowToolPage(_unsortedPage);
        _ = _unsortedPage.LoadAsync();
    }

    private void FormMovieTools_Activated(object sender, EventArgs e)
    {
        _postersPage.ReloadFolder();
        _ = _unsortedPage.RefreshIfChangedAsync();
        _ = _fixIdsPage.RefreshIfChangedAsync();
        _ = _quotesPage.RefreshIfChangedAsync();
        _ = _playlistsPage.RefreshIfChangedAsync();
        _ = RefreshCatalogAsync();
    }

    private void FormMovieTools_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (_postersPage.IsBusy || _fixIdsPage.IsBusy || _unsortedPage.IsBusy || _quotesPage.IsBusy || _playlistsPage.IsBusy || _settingsPage.IsBusy)
        {
            e.Cancel = true;
            MessageBox.Show("Wait until the operation finishes.", "MovieTools",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (!_playlistsPage.ConfirmDiscard())
        {
            e.Cancel = true;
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

    private void ShowToolPage(UserControl toolPage)
    {
        foreach (var (button, page) in _pages)
        {
            page.Visible = false;
            button.Enabled = true;
        }

        foreach (var tool in _toolPages)
            tool.Visible = tool == toolPage;

        btnUnsorted.Enabled = toolPage != _unsortedPage;
        btnFixIds.Enabled = toolPage != _fixIdsPage;

        ActiveControl = null;
    }

    private void ShowPage(Button active)
    {
        foreach (var tool in _toolPages)
            tool.Visible = false;

        foreach (var (button, page) in _pages)
        {
            bool isActive = button == active;
            page.Visible = isActive;
            button.Enabled = !isActive;
        }

        btnUnsorted.Enabled = true;
        btnFixIds.Enabled = true;

        ActiveControl = null;

        if (active == btnNavPosters)
            _postersPage.OnShown();

        if (active == btnNavQuotes)
            _ = _quotesPage.RefreshIfChangedAsync();

        if (active == btnNavPlaylists)
            _ = _playlistsPage.RefreshIfChangedAsync();
    }
}