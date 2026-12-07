using System;
using ResQFlow.Logic;

class ConsoleMenu {

    static IncidentService incidentService = new IncidentService();

    static int MenuSelection() {

        bool correct = true;
        int menuChoice = 0;

        do {
            Console.Write("Enter a number from the menu: ");
            try {
                menuChoice = int.Parse(Console.ReadLine());
            }
            catch (FormatException) {
            }

            if (menuChoice < 1 || menuChoice > 8) {
                Console.WriteLine("Invalid input - try again");
                correct = false;
            } else {
                correct = true;
            }
        } while (correct == false);

        return menuChoice;
    }

    static void Main(string[] args)
    {
        Run(args);
    }

    static void Run(string[] args) {

    bool running = true;

    do {
        Console.WriteLine("""
            Menu:
    
            [1] Register New Incident
            [2] View Active Incidents
            [3] View Available Units
            [4] View Completed Incidents
            [5] Help
            [6] End Shift
            [7] Dispatch Unit
            [8] Complete Incident
    
            """);
    
    
            switch (MenuSelection()) {
                case 1:
                Console.WriteLine("'Register New Incident' selected");
                break;
    
                case 2:
                Console.WriteLine("'View Active Incidents' selected");
                break;
    
                case 3:
                Console.WriteLine("'View Available Units' selected");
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
    
                case 7:
                Console.WriteLine("'Dispatch Unit' selected");
                foreach (Incident incident in incidentService.GetActiveIncidents()) {
                                Console.WriteLine($"ID: {incident.Id}");
                
                            Console.Write("Enter incident ID: ");
                            int.TryParse(Console.ReadLine(), out int id7);
                }
                
                            incidentService.DispatchUnit(id);
                            // Console.WriteLine(success ? "Success!" : "Failed.");
                break;
    
                case 8:
                Console.WriteLine("'Complete Incident' selected");
                foreach (Incident incident in incidentService.GetActiveIncidents()) {
                                Console.WriteLine($"ID: {incident.Id}");
                
                            Console.Write("Enter incident ID: ");
                            int.TryParse(Console.ReadLine(), out int id8);
                }
                
                            incidentService.CompleteIncident(id);
                            // Console.WriteLine(success ? "Success!" : "Failed.");
                break;
                
        } while(running == true);
    }
}
