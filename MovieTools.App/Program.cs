using MovieTools.App.Helpers;

namespace MovieTools.App;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        using var instance = new Mutex(true, @"Local\MovieTools.App", out bool isFirst);
        if (!isFirst)
        {
            MessageBox.Show("MovieTools is already running.", "MovieTools",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) =>
            MessageBox.Show($"Unexpected error: {e.Exception.Message}", "MovieTools",
                MessageBoxButtons.OK, MessageBoxIcon.Error);

        Application.AddMessageFilter(new ClickAwayFilter());

        FormMovieTools form;
        try
        {
            form = new FormMovieTools();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show($"MovieTools could not start: {ex.Message}", "MovieTools",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Application.Run(form);
    }
}