namespace MovieTools.App.Helpers;

internal static class Dialogs
{
    public static void Error(string message) => Show(message, "Error", MessageBoxIcon.Error);

    public static void Info(string message, string title) => Show(message, title, MessageBoxIcon.Information);

    public static void Warning(string message, string title) => Show(message, title, MessageBoxIcon.Warning);

    public static void Outcome(string summary, IReadOnlyCollection<string> errors, string title)
    {
        if (errors.Count == 0)
            Info(summary, title);
        else
            Warning(string.Join(Environment.NewLine, errors.Prepend("").Prepend(summary)), title);
    }

    private static void Show(string message, string title, MessageBoxIcon icon) =>
        MessageBox.Show(message, title, MessageBoxButtons.OK, icon);
}