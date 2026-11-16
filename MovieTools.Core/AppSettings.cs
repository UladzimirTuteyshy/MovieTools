namespace MovieTools.Core;

public class AppSettings
{
    public string PostersFolder { get; set; } = @"D:\Collections\Movies\Posters";
    public string ToolsFolder { get; set; } = @"D:\Collections\Movies\Tools";
    public int PosterWidth { get; set; } = 1000;
    public int PosterHeight { get; set; } = 1500;
    public bool KeepProportion { get; set; } = true;
    public string Proportion { get; set; } = "2:3";
}