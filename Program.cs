using THE_CORE.Controllers;
using THE_CORE.Exceptions;
using THE_CORE.Helpers;
using THE_CORE.Models;
using THE_CORE.Models.StorageTypes;
using THE_CORE.Models.Drones;
using THE_CORE.Events;
using System.Collections;
using static System.Console;
using System.IO;
using System.Text;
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
                Console.WriteLine("Step 5: Storage initialization...");
                Storage();
            }
            catch (CriticalSystemException e)
            {
                ShowSystemAlarm(e.Message);
                string logPath = "system_logs.txt";
                string logMessage =
                    $"[{DateTime.Now}] " +
                    $"TYPE: {e.GetType().Name} | " +
                    $"MESSAGE: {e.Message}\n";
                byte[] logBytes = Encoding.UTF8.GetBytes(logMessage);
                using (FileStream fs = new FileStream(logPath, FileMode.Append, FileAccess.Write))
                {
                    fs.Write(logBytes, 0, logBytes.Length);
                }
                WriteLine("Error detected. System logs updated.");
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

        private static void Storage()
        {
            Storage<Fuel> fuelTank = new("Fuel Tank");
            Storage<Part> storageParts = new("Parts Storage");
            Storage<Drone> storageDrones = new("Drones Storage");

            fuelTank.AddItem(new());
            storageParts.AddItem(new());
            storageDrones.AddItem(new FixerDrone());
            storageDrones.AddItem(new ScoutDrone());

            Console.WriteLine("\nSTORAGE STATUS");
            fuelTank.ShowInventory();
            storageParts.ShowInventory();
            storageDrones.ShowInventory();

            Console.WriteLine("\nGC MEMORY CLEANUP");
            WriteLine("Clearing storage references...");
            fuelTank = null;
            storageParts = null;
            storageDrones = null;

            Console.WriteLine("GC COLLECT");
            GC.Collect();
            GC.WaitForPendingFinalizers();
            Console.WriteLine("MEMORY CLEANED SUCCESSFULLY");
        }
    }
}
