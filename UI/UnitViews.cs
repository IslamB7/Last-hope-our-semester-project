using System;
using ResQFlow.Entities;

namespace ResQFlow.UI;

public class UnitViews
{
		public void ShowUnits(List<EmergencyUnit> available, List<EmergencyUnit> busy, List<EmergencyUnit> ambulances, List<EmergencyUnit> fireTrucks, List<EmergencyUnit> policeCars)
		{
				Console.WriteLine("Available Units:");
				if (available.Count == 0)
						Console.WriteLine("No available units");
				else
						foreach (var u in available)
								Console.WriteLine($"{u.StationId} - {u.Id} - {u.Name} - {u.Type} - {u.Status}");

				Console.WriteLine("Busy Units:");
				if (busy.Count == 0)
						Console.WriteLine("No busy units.");
				else
						foreach (var u in busy)
								Console.WriteLine($"{u.StationId} - {u.Id} - {u.Name} - {u.Type} - {u.Status}");
				
				Console.WriteLine("Available Ambulances:");
				if (ambulances.Count == 0)
					Console.WriteLine("No available ambulances.");
				else
					foreach (var u in ambulances)
						Console.WriteLine($"{u.StationId} - {u.Id} - {u.Name} - {u.Type} - {u.Status}");
				
				Console.WriteLine("Available Fire Trucks:");
				if (fireTrucks.Count == 0)
					Console.WriteLine("No available fire trucks.");
				else
					foreach (var u in fireTrucks)
						Console.WriteLine($"{u.StationId} - {u.Id} - {u.Name} - {u.Type} - {u.Status}");
				
				Console.WriteLine("Available Police Cars:");
				if (policeCars.Count == 0)
					Console.WriteLine("No available police cars.");
				else
					foreach (var u in policeCars)
						Console.WriteLine($"{u.StationId} - {u.Id} - {u.Name} - {u.Type} - {u.Status}");
		}
}
