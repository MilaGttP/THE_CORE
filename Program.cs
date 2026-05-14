using THE_CORE.Controllers;
using THE_CORE.Exceptions;
using THE_CORE.Helpers;
using THE_CORE.Models;
using THE_CORE.Events;

namespace THE_CORE
{
    class Program
    {
        static void Main()
        {
            RunSystem();
           
            Console.WriteLine("\n--- SYSTEM CLOSING ---");
            Console.ReadKey();
        }

        private static void RunSystem()
        {
            CoreModule module = new CoreModule();

            Console.WriteLine("--- ENTER ACCESS CODES BELOW ---");
            string inputData = Console.ReadLine();

            try
            {
                string[] cleanCodes = PerformSecurityScan(inputData);
                module.Position = AssembleEnergyBlock();
                Console.WriteLine("Step 3: Core activation...");
                module.BootUp(cleanCodes);
                Console.WriteLine("Step 4: Drones initializing...");
                module.InitializeDrones();
                Console.WriteLine("\n --- SECURITY SYSTEM TEST ---");
                AlarmSystem.TriggerAlert("Test alert");
            }
            catch(CriticalSystemException e)
            {
                ShowSystemAlarm(e.Message);
            }
        }

        private static string[] PerformSecurityScan(string data)
        {
            Console.WriteLine("Step 1: Cleaning codes...");
            return SecurityScanner.CleanAccessCodes(data);
        }

        private static SectionCoords AssembleEnergyBlock()
        {
            Console.WriteLine("Step 2: Connecting station sections...");
            SectionCoords aSection = new SectionCoords(10, 20, 0);
            SectionCoords bSection = new SectionCoords(4, 67, 52);
            return aSection + bSection;
        }

        private static void ShowSystemAlarm(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"--- ATTENTION! {message}");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("--- SYSTEM IS IN A SAFE MODE --- ");
            Console.ResetColor();
        }
    }
}
