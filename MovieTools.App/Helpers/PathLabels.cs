namespace MovieTools.App.Helpers;

internal static class PathLabels
{
    public static void Show(Label label, string path, string hint, bool exists)
    {
        bool empty = string.IsNullOrEmpty(path);
        label.Text = empty ? hint : path;
        label.ForeColor = empty ? SystemColors.GrayText : exists ? SystemColors.ControlText : Color.Firebrick;
    }
}