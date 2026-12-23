using ResQFlow.Entities;
using ResQFlow.Logic;

namespace ResQFlow.UI;

public class CompleteViews
{
    private readonly IncidentService _incidentService;

    public CompleteViews(IncidentService incidentService)
    {
        _incidentService = incidentService;
    }

    public void CompleteIncident()
    {
        Console.Write("\nEnter the incident ID: ");
        int.TryParse(Console.ReadLine(), out int incidentId);
        Incident? incident = _incidentService.GetAllIncidents().FirstOrDefault(i => i.Id == incidentId && i.Status == IncidentStatus.Active);
        
        if (incident == null)
        {
            Console.WriteLine("No active incident found");
            return;
        }

        if (incident.AssignedUnit != null)
        {
            incident.AssignedUnit.Status = UnitStatus.Available;
        }

        incident.Status = IncidentStatus.Completed;
        IncidentStorage.SaveCompleted(incident);
        Console.WriteLine($"\nIncident {incident.Id} was completed\n");

    }
}
