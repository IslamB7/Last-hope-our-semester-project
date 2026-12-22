using ResQFlow.Entities;
using ResQFlow.Logic;

namespace ResQFlow.UI;

public class AssignViews
{
    private readonly IncidentService _incidentService;
    private readonly UnitService _unitService;

    public AssignViews(IncidentService incidentService, UnitService unitService)
    {
        _incidentService = incidentService;
        _unitService = unitService;

    }

    public void AssignUnit()
    {
        Console.Write("\nEnter the incident ID: ");
        int.TryParse(Console.ReadLine(), out int incidentId);
            Incident? incident = _incidentService.GetAllIncidents().FirstOrDefault(i => i.Id == incidentId && i.Status == IncidentStatus.Incoming);

        if (incident == null)
        {
            Console.WriteLine("No incoming incident with that ID");
            return;
        }

        List<EmergencyUnit> available = _unitService.GetAvailableUnits();
        foreach (EmergencyUnit u in available)
            Console.WriteLine($"{u.Id} - {u.Name} - {u.Type}");

        Console.Write("\nEnter the unit ID: ");
        int.TryParse(Console.ReadLine(), out int unitId);
        EmergencyUnit? unit = available.FirstOrDefault(u => u.Id == unitId);

        if (unit == null)
        {
            Console.WriteLine("No available unit with that ID");
            return;
        }

        incident.AssignedUnit = unit;
        incident.Status = IncidentStatus.Active;
        unit.Status = UnitStatus.Busy;
        Console.WriteLine($"\n{unit.Id} was assigned to incident {incident.Id}");
    }

}
