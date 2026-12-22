using ResQFlow.Entities;
using ResQFlow.Logic;

namespace ResQFlow.UI
{
    // Screens for the Help and End Shift menu options
    public static class ShiftViews
    {
        // Explains what each menu option does
        public static void ShowHelp()
        {
            Console.WriteLine();
            Console.WriteLine("\nHelp  -what each menu option does");
            Console.WriteLine("---------------------------------");
            Console.WriteLine("[1] Register New Incident     Enter the type, location, description and priority of a new emergency.");
            Console.WriteLine("[2] View Active Incidents     Show the incidents that are being handled.");
            Console.WriteLine("[3] View Emergency Units      Show which units are available and which are busy.");
            Console.WriteLine("[4] View Completed Incidents  Show the incidents that are finished.");
            Console.WriteLine("[5] Assign Units            Enter the ID of an incident and then select the ID of an emergency unit.");
            Console.WriteLine("[6] Complete Incident            Enter the ID of an incident that is completed.");
            Console.WriteLine("[7] Help                    Show this help text.");
            Console.WriteLine("[8] End Shift               Show a summary of the shift and close the program.");
            Console.WriteLine();
        }

        // summary
        public static void ShowShiftSummary(IncidentService incidentService)
        {
            List<Incident> all = incidentService.GetAllIncidents(); //remember to add method in logic

            int registered = all.Count;
            int completed = all.Count(i => i.Status == IncidentStatus.Completed);
            int stillOpen = all.Count(i => i.Status == IncidentStatus.Incoming || i.Status == IncidentStatus.Active);

            Console.WriteLine();
            Console.WriteLine("====================================");
            Console.WriteLine("            Shift summary");
            Console.WriteLine("====================================");
            Console.WriteLine("Incidents registered: " + registered);
            Console.WriteLine("Incidents completed:  " + completed);
            Console.WriteLine("Incidents still open: " + stillOpen);
            Console.WriteLine("====================================");
            Console.WriteLine("Shift ended!");
        }
    }
}