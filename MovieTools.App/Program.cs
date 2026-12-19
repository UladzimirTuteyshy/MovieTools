using MovieTools.App.Helpers;

namespace MovieTools.App
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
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

            Application.Run(new FormMovieTools());
        }
    }
}