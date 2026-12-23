using System;
using System.Collections.Generic;
using ResQFlow.Logic;
using ResQFlow.Entities;

namespace ResQFlow.UI;

public class IncidentViews
{
    private IncidentService _incidentService; //creating a field
    
    public IncidentViews(IncidentService incidentService) //constructor
    {
        _incidentService = incidentService;
    }

    public List<Incident> GetIncidentsByStatus(IncidentStatus status) //the method to get the filtered incidents
    {
        List<Incident> allIncidents = _incidentService.GetActiveIncidents(); //gets the incidents from IncidentService, so all incidents that are registered
        
        List<Incident> filteringList = new List<Incident>(); //creates a new list, to store the filtered incidents
        
        foreach (Incident incident in allIncidents) // the foreach loop that checks each incident and filters them
        {
            if (incident.Status == status)
            {
                filteringList.Add(incident); //add Incident to list, if it is of the right status
            }    
        }
        return filteringList; //returns the filtered list
    }
    public void DisplayIncidentsByStatus(IncidentStatus status) //the method for displaying the incidents by status
    {
        List<Incident> chosenIncidents = GetIncidentsByStatus(status); //stores the returned List in a variable

        if (chosenIncidents.Count == 0) //in case the list is empty
        {
            Console.WriteLine($"\nNo {status} incidents.\n");
        }
        else 
        {
            foreach (Incident incident in chosenIncidents) //foreach loop that displays all incidents contained in the list
            {
                Console.WriteLine("ID: " + incident.Id + " || Priority: " + incident.Priority + " || Status: " + incident.Status + " || Type: " + incident.Type + " || Location: " + incident.Location + " || Description: " + incident.Description);
                //the Console.WriteLine combines all properties of an issue in one row
                if (incident.AssignedUnits.Count >0)
                {
                    string units = string.Join(", ", incident.AssignedUnits.Select(u => u.Name));
                    Console.WriteLine("\nAssigned units: " + units);
                }
            } 
        }
    }
    public void DisplayAllIncidents() //the method to display all three status sections at once
    {
        Console.WriteLine(" === Incoming Incidents === ");
        DisplayIncidentsByStatus(IncidentStatus.Incoming);

        Console.WriteLine();

        Console.WriteLine(" === Active Incidents === ");
        DisplayIncidentsByStatus(IncidentStatus.Active);

        Console.WriteLine();

        Console.WriteLine(" === Completed Incidents === ");
        DisplayIncidentsByStatus(IncidentStatus.Completed);
    }
}
