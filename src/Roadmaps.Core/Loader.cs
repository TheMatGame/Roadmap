using System.Text.Json;

namespace Roadmaps.Core;

public class Loader
{
    public T LoadJson<T>(string path)
    {
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
        
        using (StreamReader r = new StreamReader(path))
        {
            string json = r.ReadToEnd();
            return JsonSerializer.Deserialize<T>(json, options);
        }
        
        
    }
}