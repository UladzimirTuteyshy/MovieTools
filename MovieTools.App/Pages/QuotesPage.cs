using MovieTools.Core.Collections;
using MovieTools.Core.Movies;
using MovieTools.Core.Quotes;
using MovieTools.Core.Settings;
using MovieTools.App.Controls;

namespace MovieTools.App.Pages;

public partial class QuotesPage : UserControl
{
    private readonly FileListPanel _files;
    private readonly CreationPanel _create;

    public QuotesPage(AppSettings settings, MovieCatalog catalog)
    {
        InitializeComponent();

        _files = new FileListPanel(settings, catalog, CollectionSources.Quotes, QuoteFile.Rows, "Quotes")
        {
            Dock = DockStyle.Fill
        };
        _create = new CreationPanel(settings, catalog, CollectionSources.Quotes, FileTemplates.Quote)
        {
            Dock = DockStyle.Fill
        };

        tabQuotesFiles.Controls.Add(_files);
        tabQuotesCreate.Controls.Add(_create);
    }

    public bool IsBusy => _create.IsBusy;

    public Task RefreshIfChangedAsync() =>
        tabQuotes.SelectedTab == tabQuotesFiles
            ? _files.RefreshIfChangedAsync()
            : _create.RefreshIfChangedAsync();

    private async void TabQuotes_SelectedIndexChanged(object sender, EventArgs e) => await RefreshIfChangedAsync();
}