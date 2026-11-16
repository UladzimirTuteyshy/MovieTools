using System.Text;

namespace MovieTools.Core;

public class OperationLog(string filePath)
{
    private readonly string _filePath = filePath;

    public void Append(string title, IEnumerable<string> lines)
    {
        var list = lines.ToList();
        if (list.Count == 0) return;

        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);

        var sb = new StringBuilder();
        sb.AppendLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {title}");
        foreach (var line in list)
            sb.AppendLine("  " + line);
        sb.AppendLine();

        File.AppendAllText(_filePath, sb.ToString(), new UTF8Encoding(false));
    }
}