namespace MovieTools.Core.Settings;

public class AppSettings
{
    private const string DefaultProportion = "2:3";

    public string MovieLogPath { get; set => field = value ?? ""; } = "";
    public string PostersFolder { get; set => field = value ?? ""; } = "";
    public string QuotesFolder { get; set => field = value ?? ""; } = "";
    public string PlaylistsFolder { get; set => field = value ?? ""; } = "";
    public string LastPlaylistsFolder { get; set => field = value ?? ""; } = "";
    public string MusicFolder { get; set => field = value ?? ""; } = "";
    public int PosterWidth { get; set; } = 1000;
    public int PosterHeight { get; set; } = 1500;
    public bool KeepProportion { get; set; } = true;
    public string Proportion { get; set => field = value ?? DefaultProportion; } = DefaultProportion;
}