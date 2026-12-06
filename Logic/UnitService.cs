using ResQFlow.Entities;
using System.Linq;

namespace ResQFlow.Logic;

public class UnitService
{
		public List<Station> Stations {get; } = new()
	{
		new Station {Id = 1, Name = "Ambulance Syd Sønderborg", Location = "Ingolf Nielsens Vej 14, 6400 Sønderborg"},
		new Station {Id = 2, Name = "Sønderborg Brand og Redning", Location = "Vestermark 10, 6400 Sønderborg"},
		new Station {Id = 3, Name = "Sønderborg Politistation", Location = "Ringridervej 37, 6400 Sønderborg"}
	};

		public List<EmergencyUnit> Units { get; } = new()
	{

		new EmergencyUnit { StationId = 1, Id = 11, Name = "Ambulance1", Type = UnitType.Ambulance, Status = UnitStatus.Available },
		new EmergencyUnit { StationId = 1, Id = 12, Name = "Ambulance2", Type = UnitType.Ambulance, Status = UnitStatus.Available },
		new EmergencyUnit { StationId = 1, Id = 13, Name = "Ambulance3", Type = UnitType.Ambulance, Status = UnitStatus.Busy },
		
		new EmergencyUnit { StationId = 2, Id = 21, Name = "FireTruck1", Type = UnitType.FireTruck, Status = UnitStatus.Available },
		new EmergencyUnit { StationId = 2, Id = 22, Name = "FireTruck2", Type = UnitType.FireTruck, Status = UnitStatus.Busy },
		new EmergencyUnit { StationId = 2, Id = 23, Name = "FireTruck3", Type = UnitType.FireTruck, Status = UnitStatus.Available },
		
		new EmergencyUnit { StationId = 3, Id = 31, Name = "PoliceCar1", Type = UnitType.PoliceCar, Status = UnitStatus.Busy },
		new EmergencyUnit { StationId = 3, Id = 32, Name = "PoliceCar2", Type = UnitType.PoliceCar, Status = UnitStatus.Available },
		new EmergencyUnit { StationId = 3, Id = 33, Name = "PoliceCar3", Type = UnitType.PoliceCar, Status = UnitStatus.Available }

	};

		public List<EmergencyUnit> GetAvailableUnits() =>
			Units.Where(u => u.Status == UnitStatus.Available).ToList();

		public List<EmergencyUnit> GetBusyUnits() =>
			Units.Where(u => u.Status == UnitStatus.Busy).ToList();

		public List<EmergencyUnit> GetAvailableByType(UnitType type) =>
			Units.Where(u => (u.Type == type && u.Status == UnitStatus.Available)).ToList();

}
