using ResQFlow.Entities;

namespace ResQFlow.Logic;

public class UnitAssignment
{

  public List<(EmergencyUnit unit, Incident incident)> Assignments { get; } = new(); //A list to store and remember which unit was assigned to any incident
  
         public string AssignmentUnit(EmergencyUnit unit, Incident incident) //"unit" refers to the class EmergencyUnit and "incident" refers to the class Incident 
         {
           bool counter = false; //A bool variable which changes depending on the outcome of the method AssignmentUnit
           
              if( (unit.Type == UnitType.Ambulance && incident.Type == IncidentType.Medical && unit.Status == UnitStatus.Available) || (unit.Type == UnitType.FireTruck && incident.Type == IncidentType.Fire && unit.Status == UnitStatus.Available) || (unit.Type == UnitType.PoliceCar && incident.Type == IncidentType.Police && unit.Status == UnitStatus.Available) )
              {
                unit.Status = UnitStatus.Busy;
                incident.Status = IncidentStatus.Active;

                Assignments.Add((unit, incident));  //Storing the information inside the Assignments list

                counter = true;            
              }

          if(counter == false)
          {
             return "no units available";
           } //an if condition to check if any units available were found
           
          return "assignment completed";
         }         
}
