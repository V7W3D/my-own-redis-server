using System.Text;
using System.Diagnostics.CodeAnalysis;

namespace RedisServer.App;

public static class DebugText
{
    [return: NotNullIfNotNull(nameof(data))]
    public static string? EscapeCrLf(string? data)
    {
        if (data is null) return null;

        StringBuilder escapedData = new StringBuilder(data.Length);
        foreach (char c in data)
        {
            if(c == '\n') escapedData.Append("\\n");
            else if(c == '\r') escapedData.Append("\\r");
            else escapedData.Append(c);
        }
        return escapedData.ToString();
    }
}