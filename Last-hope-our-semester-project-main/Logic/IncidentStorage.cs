using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using ResQFlow.Entities;

namespace ResQFlow.Logic;

public static class IncidentStorage
{
  private const string FileName = "completed_incidents.json";

  public static void SaveCompleted(Incident incident)
  {
    var options = new JsonSerializerOptions
    {
      WriteIndented = true,
      Converters = { new JsonStringEnumConverter() }
    };

  JsonArray list = File.Exists(FileName)? JsonNode.Parse(File.ReadAllText(FileName))!.AsArray(): new JsonArray();

  list.Add(JsonSerializer.SerializeToNode(incident, options));
  File.WriteAllText(FileName, list.ToJsonString(options));
  }
}
