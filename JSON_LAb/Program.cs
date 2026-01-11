using JSON_LAb;
using System.Text.Json;

string jsonRead = File.ReadAllText("busnetz.json");

var options = new JsonSerializerOptions
{
    PropertyNameCaseInsensitive = true
};

Busnetz netzFromFile = JsonSerializer.Deserialize<Busnetz>(jsonRead, options);

if (netzFromFile != null && netzFromFile.Buslinien != null)
{
    Console.WriteLine(netzFromFile.ToString());

    var ersteLinie = netzFromFile.Buslinien[0];
    ersteLinie.Fahrer = "SusiNeu";

    string jsonToSave = JsonSerializer.Serialize(netzFromFile, new JsonSerializerOptions { WriteIndented = true });
    File.WriteAllText("busnetzNeu.json", jsonToSave);
}
else
{
    Console.WriteLine("Fehler: Das Busnetz konnte nicht geladen werden.");
}