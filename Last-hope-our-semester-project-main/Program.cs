using System;
using ResQFlow.UI;
using ResQFlow.Logic;

namespace ResQFlow
{
		internal class Program
		{
				static void Main(string[] args)
				{
						Console.WriteLine("====================================");
						Console.WriteLine("     ResQFlow Emergency Dispatcher");
						Console.WriteLine("====================================");

						Console.WriteLine();
						Console.WriteLine("Welcome to ResQFlow!");
						Console.WriteLine("System started successfully.");
						Console.WriteLine();

						ConsoleMenu menu = new ConsoleMenu(new UnitService(), new UnitViews());
						menu.Run();

						Console.WriteLine("Press any key to exit...");
						Console.ReadKey();
				}
		}
}

