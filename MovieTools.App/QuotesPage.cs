using MovieTools.Core;

namespace MovieTools.App;

public partial class QuotesPage : UserControl
{
    private readonly AppSettings _settings;

    public QuotesPage(AppSettings settings)
    {
        InitializeComponent();
        _settings = settings;
        ShowFolder();
    }

    private void BtnQuotesFolder_Click(object sender, EventArgs e)
    {
        if (FolderDialog.Choose("Select the quotes folder", _settings.QuotesFolder) is not { } folder) return;

        _settings.QuotesFolder = folder;
        ShowFolder();
    }

    private void ShowFolder() =>
        PathLabels.Show(fieldQuotesFolder, _settings.QuotesFolder, "Select the quotes folder",
            Directory.Exists(_settings.QuotesFolder));
}