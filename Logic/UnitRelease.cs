using ResQFlow.Entities;

namespace ResQFlow.Logic;

  public class UnitRelease
  {
    
    public string ReleaseUnit(EmergencyUnit unit, Incident incident)
    {
      
      unit.Status = UnitStatus.Available;  //makes it so that the unit is available for future incidents
      
      if(incident.Status == IncidentStatus.Completed)
      {
        return "The incident was already completed";  //in case the incident was already completed
      } 
       else{   
        incident.Status = IncidentStatus.Completed;  
      }

      return "release completed";
    }
  }
