using ResQFlow.Entities;
using System.Linq;

namespace ResQFlow.Logic;

public class UnitService
{
		public List<EmergencyUnit> Units { get; } = new()
	{
		new EmergencyUnit { Id = 1, Name = "Test1", Type = UnitType.Ambulance, Status = UnitStatus.Available },
		new EmergencyUnit { Id = 2, Name = "Test2", Type = UnitType.FireTruck, Status = UnitStatus.Busy },
		new EmergencyUnit { Id = 3, Name = "Test3", Type = UnitType.PoliceCar, Status = UnitStatus.Available }
	};

		public List<EmergencyUnit> GetAvailableUnits() =>
			Units.Where(u => u.Status == UnitStatus.Available).ToList();

		public List<EmergencyUnit> GetBusyUnits() =>
			Units.Where(u => u.Status == UnitStatus.Busy).ToList();
}
