using System;

namespace THE_CORE
{
    public class CoreModule
    {
        public const string ModuleName = "The CORE v1.0";

        public void BootUp(string[] codes)
        {
            Console.WriteLine($"--- STARTING {ModuleName} --- ");

            foreach (string code in codes)
            {
                if (code == "ERROR" || string.IsNullOrEmpty(code))
                {
                    throw new CriticalSystemException("--- CRITICAL ERROR: ACCESS DENIED! ---");
                }

                Console.WriteLine($"--- Code [{code}] - OK ---");
            }

            Console.WriteLine("--- CORE ACTIVATED SUCCESSFULLY! --- ");
        }
    }
}
