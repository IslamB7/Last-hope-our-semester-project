using ResQFlow.Entities;

namespace ResQFlow.Logic;

public class UnitService
{
		public List<EmergencyUnit> Units { get; } = new()
	{
		new EmergencyUnit(1, "Test1", "Ambulance", UnitStatus.Available),
		new EmergencyUnit(2, "Test2", "FireTruck", UnitStatus.Busy),
		new EmergencyUnit(3, "Test3", "PoliceCar", UnitStatus.Available)
	};

		public List<EmergencyUnit> GetAvailableUnits() =>
			Units.Where(u => u.Status == UnitStatus.Available).ToList();

		public List<EmergencyUnit> GetBusyUnits() =>
			Units.Where(u => u.Status == UnitStatus.Busy).ToList();
}
