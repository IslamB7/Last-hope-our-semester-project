using System;
using ResQFlow.Entities;

namespace ResQFlow.UI;

public class UnitViews
{
		public void ShowUnits(List<EmergencyUnit> available, List<EmergencyUnit> busy)
		{
				Console.WriteLine("Available Units:");
				if (available.Count == 0)
						Console.WriteLine("\nNo available units\n");
				else
						foreach (var u in available)
								Console.WriteLine($"{u.Id} - {u.Name} - {u.Type} - {u.Status}");

				Console.WriteLine("Busy Units:");
				if (busy.Count == 0)
						Console.WriteLine("\nNo busy units.\n");
				else
						foreach (var u in busy)
								Console.WriteLine($"{u.Id} - {u.Name} - {u.Type} - {u.Status}");
		}
}
