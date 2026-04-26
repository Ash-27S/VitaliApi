using System.Text.Json;
using static System.Net.Mime.MediaTypeNames;


public static class JsonData
{
    public static List<T> Leer<T>(string file)
    {
        if (!File.Exists(file))
            return new List<T>();

        var json = File.ReadAllText(file);
        return JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
    }

    public static void Guardar<T>(string file, List<T> lista)
    {
        var json = JsonSerializer.Serialize(lista, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        File.WriteAllText(file, json);
    }
}