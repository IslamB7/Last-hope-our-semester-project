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
		private readonly ConsoleUI _consoleUI;

		public ConsoleMenu(UnitService unitService, UnitViews unitViews)
		{
				_unitService = unitService;
				_unitViews = unitViews;
				_incidentViews = new IncidentViews(incidentService);
				_consoleUI = new ConsoleUI();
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
        [5] Help
        [6] End Shift

        """);

						int menuChoice = MenuSelection();


						switch (menuChoice)
						{
								case 1:
										Console.WriteLine("'Register New Incident' selected");
										//Creates the user interface to collect information from the user, for each new selection of this case
										ConsoleUI consoleUI = new ConsoleUI();
										//Creates a new incident with the information given by the dispatcher
										Incident incident = consoleUI.RegisterNewIncident();
										//Stores the returned incident in incident list and gives it an id
										incidentService.AddIncident(incident);
										Console.WriteLine("Incident ID: " + incident.Id);
										break;

								case 2:
										Console.WriteLine("'View Incidents' selected");
										break;

								case 3:
										Console.WriteLine("'View Emergency Units' selected");
										List<EmergencyUnit> availableUnits = _unitService.GetAvailableUnits();
										List<EmergencyUnit> busyUnits = _unitService.GetBusyUnits();
										List<EmergencyUnit> ambulanceUnits = _unitService.GetAvailableByType(UnitType.Ambulance);
										List<EmergencyUnit> fireTrucksUnits = _unitService.GetAvailableByType(UnitType.FireTruck);
										List<EmergencyUnit> policeCarsUnits = _unitService.GetAvailableByType(UnitType.PoliceCar);
										_unitViews.ShowUnits(availableUnits, busyUnits, ambulanceUnits, fireTrucksUnits, policeCarsUnits);
										break;

								case 4:
										Console.WriteLine("'View Completed Incidents' selected");
										break;

								case 5:
										Console.WriteLine("'Help' selected");
										break;

								case 6:
										Console.WriteLine("'End Shift' selected");
										running = false;
										break;
						}
				}
		}
		// Reads and validates the user's menu selection
		private static int MenuSelection()
		{
				int menuChoice;

				while (true)
				{
						Console.Write("Enter a number from the menu: ");

						string? input = Console.ReadLine();

						if (int.TryParse(input, out menuChoice)
							&& menuChoice >= 1
							&& menuChoice <= 6)
						{
								return menuChoice;
						}

						Console.WriteLine("Invalid input - try again");
				}
		}
}
