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
    private readonly RepairPage _repairPage;
    private readonly UnknownPage _unknownPage;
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
        _repairPage = new RepairPage(_settings, _catalog);
        _unknownPage = new UnknownPage(_settings, _catalog);
        _quotesPage = new QuotesPage(_settings, _catalog);
        _playlistsPage = new PlaylistsPage(_settings, _catalog);
        _toolPages = [_repairPage, _unknownPage];

        _repairPage.FilesChanged += (_, _) => _postersPage.MarkStale();
        _unknownPage.FilesChanged += (_, _) => _postersPage.MarkStale();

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

        _ = ShowPageAsync(btnNavPosters);
    }

    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);
        ActiveControl = null;
        await RefreshCatalogAsync();
    }

    private async void BtnNavPosters_Click(object sender, EventArgs e) => await ShowPageAsync(btnNavPosters);
    private async void BtnNavPlaylists_Click(object sender, EventArgs e) => await ShowPageAsync(btnNavPlaylists);
    private async void BtnNavQuotes_Click(object sender, EventArgs e) => await ShowPageAsync(btnNavQuotes);
    private async void BtnNavSettings_Click(object sender, EventArgs e) => await ShowPageAsync(btnNavSettings);

    private async void BtnNavRepair_Click(object sender, EventArgs e)
    {
        ShowToolPage(_repairPage);
        await _repairPage.LoadAsync();
    }

    private async void BtnNavUnknown_Click(object sender, EventArgs e)
    {
        ShowToolPage(_unknownPage);
        await _unknownPage.LoadAsync();
    }

    private async void FormMovieTools_Activated(object sender, EventArgs e)
    {
        _postersPage.ReloadFolder();
        await Task.WhenAll(
            _unknownPage.RefreshIfChangedAsync(),
            _repairPage.RefreshIfChangedAsync(),
            _quotesPage.RefreshIfChangedAsync(),
            _playlistsPage.RefreshIfChangedAsync(),
            RefreshCatalogAsync());
    }

    private void FormMovieTools_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (_postersPage.IsBusy || _repairPage.IsBusy || _unknownPage.IsBusy || _quotesPage.IsBusy || _playlistsPage.IsBusy || _settingsPage.IsBusy)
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
        _repairPage.ClearHistory();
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

        btnNavUnknown.Enabled = toolPage != _unknownPage;
        btnNavRepair.Enabled = toolPage != _repairPage;

        ActiveControl = null;
    }

    private Task ShowPageAsync(Button active)
    {
        foreach (var tool in _toolPages)
            tool.Visible = false;

        foreach (var (button, page) in _pages)
        {
            bool isActive = button == active;
            page.Visible = isActive;
            button.Enabled = !isActive;
        }

        btnNavUnknown.Enabled = true;
        btnNavRepair.Enabled = true;

        ActiveControl = null;

        if (active == btnNavPosters) _postersPage.OnShown();
        if (active == btnNavQuotes) return _quotesPage.RefreshIfChangedAsync();
        if (active == btnNavPlaylists) return _playlistsPage.RefreshIfChangedAsync();
        return Task.CompletedTask;
    }
}