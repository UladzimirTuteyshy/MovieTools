namespace MovieTools.App.Helpers;

internal static class FolderDialog
{
    public static string? Choose(string description, string currentFolder)
    {
        using var dialog = new FolderBrowserDialog
        {
            Description = description,
            UseDescriptionForTitle = true,
            ShowNewFolderButton = false,
            InitialDirectory = Directory.Exists(currentFolder) ? currentFolder : ""
        };

        return dialog.ShowDialog() == DialogResult.OK ? dialog.SelectedPath : null;
    }
}