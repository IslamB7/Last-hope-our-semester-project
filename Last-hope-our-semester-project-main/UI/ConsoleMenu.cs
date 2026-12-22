using System;
using System.Collections.Generic;
using ResQFlow.Logic;
using ResQFlow.Entities;

namespace ResQFlow.UI;

class ConsoleMenu
{
		//Creates a shared IncidentService for the whole dispatcher's shift, to be able to use the same incidents list
    	private static readonly IncidentService incidentService = new IncidentService();
	
		private readonly UnitService _unitService;
		private readonly UnitViews _unitViews;
		private readonly IncidentViews _incidentViews;
		private readonly AssignViews _assignViews;
		private readonly CompleteViews _completeViews;
 	    private readonly ConsoleUI _consoleUI;

		public ConsoleMenu(UnitService unitService, UnitViews unitViews)
		{
				_unitService = unitService;
				_unitViews = unitViews;
			   _incidentViews = new IncidentViews(incidentService);
			   _assignViews = new AssignViews(incidentService, unitService);
       		   _completeViews = new CompleteViews(incidentService);
			   _consoleUI = new ConsoleUI();

			   SampleData.LoadSampleIncidents(incidentService);
		}
		public void Run()
		{
				bool running = true;

				while (running)
				{
						Console.WriteLine("""
        Menu:

        [1] Register New Incident
        [2] View Incidents
        [3] View Emergency Units
        [4] View Completed Incidents
        [5] Assign Units
        [6] Complete Incident
        [7] Help
        [8] End Shift

        """);

						switch (MenuSelection())
						{
								case 1:
										Console.WriteLine("'Register New Incident' selected\n");
										//Creates the user interface to collect information from the user, for each new selection of this case
										ConsoleUI consoleUI = new ConsoleUI();
										//Creates a new incident with the information given by the dispatcher
										Incident incident = consoleUI.RegisterNewIncident();
										//Stores the returned incident in incident list and gives it an id
										incidentService.AddIncident(incident);
										Console.WriteLine("Incident ID: " + incident.Id);
										break;

								case 2:
										Console.WriteLine("'View Incidents' selected\n");
										_incidentViews.DisplayAllIncidents();
										break;

								case 3:
										Console.WriteLine("'View Emergency Units' selected\n");
										List<EmergencyUnit> availableUnits = _unitService.GetAvailableUnits();
										List<EmergencyUnit> busyUnits = _unitService.GetBusyUnits();
										_unitViews.ShowUnits(availableUnits, busyUnits);
										break;
								case 4:
										Console.WriteLine("'View Completed Incidents' selected\n");
										_incidentViews.DisplayIncidentsByStatus(IncidentStatus.Completed);
										break;

								case 5:
										Console.WriteLine("'Assign Units' selected\n");
										_incidentViews.DisplayIncidentsByStatus(IncidentStatus.Incoming);
										_assignViews.AssignUnit();
										break;

								case 6:
										Console.WriteLine("'Complete Incident' selected\n");
										_incidentViews.DisplayIncidentsByStatus(IncidentStatus.Active);
										_completeViews.CompleteIncident();
										break;

								case 7:
										Console.WriteLine("'Help' selected\n");
										ShiftViews.ShowHelp();
										break;

								case 8:
										Console.WriteLine("'End Shift' selected\n");
										ShiftViews.ShowShiftSummary(incidentService);
										running = false;
										break;
						}
				}
		}

		private static int MenuSelection()
		{
			while(true)
			{
				Console.Write("Enter a number from the menu: ");
				
				if (int.TryParse(Console.ReadLine(), out int choice) && choice >= 1 && choice <= 8)
					return choice;
				
				Console.WriteLine("Invalid input. Please, try again");
				}

		}
}
