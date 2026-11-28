using MovieTools.Core;

namespace MovieTools.App;

public partial class SoundtracksPage : UserControl
{
    private readonly AppSettings _settings;

    public SoundtracksPage(AppSettings settings)
    {
        InitializeComponent();
        _settings = settings;
        ShowFolder();
    }

    private void BtnSoundtracksFolder_Click(object sender, EventArgs e)
    {
        if (FolderDialog.Choose("Select the soundtracks folder", _settings.SoundtracksFolder) is not { } folder) return;

        _settings.SoundtracksFolder = folder;
        ShowFolder();
    }

    private void ShowFolder() =>
        PathLabels.Show(fieldSoundtracksFolder, _settings.SoundtracksFolder, "Select the soundtracks folder",
            Directory.Exists(_settings.SoundtracksFolder));
}