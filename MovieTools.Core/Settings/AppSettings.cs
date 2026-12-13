namespace MovieTools.Core.Settings;

public class AppSettings
{
    public string MovieLogPath { get; set; } = "";
    public string PostersFolder { get; set; } = "";
    public string QuotesFolder { get; set; } = "";
    public string SoundtracksFolder { get; set; } = "";
    public string LastTracksFolder { get; set; } = "";
    public int PosterWidth { get; set; } = 1000;
    public int PosterHeight { get; set; } = 1500;
    public bool KeepProportion { get; set; } = true;
    public string Proportion { get; set; } = "2:3";
}