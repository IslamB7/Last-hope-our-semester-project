using ResQFlow.Entities;

namespace ResQFlow.Logic
{
    // holds ready-made incidents so the lists are not empty during a demo
    public static class SampleData
    {

        public static void LoadSampleIncidents(IncidentService incidentService)
        {
            incidentService.AddIncident(new Incident
            {
                Type = IncidentType.Medical,
                Location = "Alsion 2",
                Description = "Person collapsed and is not breathing",
                Priority = IncidentPriority.Critical
            });

            incidentService.AddIncident(new Incident
            {
                Type = IncidentType.Fire,
                Location = "Rådhustorvet 3",
                Description = "Kitchen fire in an apartment building",
                Priority = IncidentPriority.High
            });

            incidentService.AddIncident(new Incident
            {
                Type = IncidentType.Police,
                Location = "Brogade 8",
                Description = "Break-in reported at a shop",
                Priority = IncidentPriority.Medium
            });

            incidentService.AddIncident(new Incident
            {
                Type = IncidentType.Medical,
                Location = "Kongevej 7",
                Description = "Minor fall, possible sprained ankle",
                Priority = IncidentPriority.Low
            });

            incidentService.AddIncident(new Incident
            {
                Type = IncidentType.Fire,
                Location = "Storegade 21",
                Description = "Smoke coming from a car engine",
                Priority = IncidentPriority.Medium
            });

            incidentService.AddIncident(new Incident
            {
                Type = IncidentType.Police,
                Location = "Vestergade 14",
                Description = "Fight between several people outside a bar",
                Priority = IncidentPriority.High
            });

            incidentService.AddIncident(new Incident
            {
                Type = IncidentType.Medical,
                Location = "Ringgade 30",
                Description = "Person with a deep cut on the hand",
                Priority = IncidentPriority.Medium
            });

            incidentService.AddIncident(new Incident
            {
                Type = IncidentType.Fire,
                Location = "Sønderbrogade 5",
                Description = "Fire in a warehouse, people may be inside",
                Priority = IncidentPriority.Critical
            });

            incidentService.AddIncident(new Incident
            {
                Type = IncidentType.Police,
                Location = "Nørrebro 9",
                Description = "Noise complaint from a neighbour",
                Priority = IncidentPriority.Low
            });

            incidentService.AddIncident(new Incident
            {
                Type = IncidentType.Medical,
                Location = "Perlegade 12",
                Description = "Traffic accident with an injured cyclist",
                Priority = IncidentPriority.High
            });

            incidentService.AddIncident(new Incident
            {
                Type = IncidentType.Fire,
                Location = "Jernbanegade 45",
                Description = "Fire alarm going off, no flames visible",
                Priority = IncidentPriority.Low
            });

            incidentService.AddIncident(new Incident
            {
                Type = IncidentType.Police,
                Location = "Kongevej 40",
                Description = "Suspicious person seen near parked cars",
                Priority = IncidentPriority.Medium
            });

            incidentService.AddIncident(new Incident
            {
                Type = IncidentType.Medical,
                Location = "Jernbanegade 9",
                Description = "Person unconscious after a fall from a ladder",
                Priority = IncidentPriority.Critical
            });
        }
    }
}
