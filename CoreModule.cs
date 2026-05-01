using System;

namespace THE_CORE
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
                    throw new CriticalSystemException("--- CRITICAL ERROR: ACCESS DENIED! ---");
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
    }
}
