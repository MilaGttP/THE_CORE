using System;
using THE_CORE.Interfaces.Drones;
using THE_CORE.Models;
using THE_CORE.Models.Drones;

namespace THE_CORE.Controllers
{
    public class CoreModule
    {
        public const string ModuleName = "The CORE v1.0";
        public SectionCoords Position { get; set; }

        public void BootUp(string[] codes)
        {
            Console.WriteLine($"--- STARTING {ModuleName} --- ");

            foreach (string code in codes)
            {
                if (code == "ERROR" || string.IsNullOrEmpty(code))
                {
                    throw new Exceptions.CriticalSystemException("--- CRITICAL ERROR: ACCESS DENIED! ---");
                }
            }

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"--- CORE LOCATION: {Position.ToString()} ---");
            Console.ResetColor();

            foreach (string code in codes)
            {
                Console.WriteLine($"--- Code [{code}] - OK ---");
            }

            Console.WriteLine("--- CORE ACTIVATED SUCCESSFULLY! --- ");
        }
        public void InitializeDrones()
        {
            Drone[] droneSquad =
            {
                new ScoutDrone(),
                new FixerDrone()
            };

            Console.WriteLine("\n--- INITIALIZING DRONES ---");
            foreach (var drone in droneSquad)
            {
                drone.ShowStatus();
                drone.PerformTask();

                if (drone is IFlyable) Console.WriteLine("Drone can fly!");
                if (drone is IRepairable) Console.WriteLine("Drone can fix!");
            }
        }
    }
}
