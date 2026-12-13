namespace MovieTools.Core.Files;

public static class FolderStamp
{
    public static string Of(string folder)
    {
        if (!Directory.Exists(folder)) return "";

        try
        {
            var directory = new DirectoryInfo(folder);
            int count = 0;
            long length = 0;
            long newest = 0;

            foreach (var file in directory.EnumerateFiles())
            {
                count++;
                length += file.Length;
                newest = Math.Max(newest, file.LastWriteTimeUtc.Ticks);
            }

            return $"{directory.LastWriteTimeUtc.Ticks}:{count}:{length}:{newest}";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return "";
        }
    }
}