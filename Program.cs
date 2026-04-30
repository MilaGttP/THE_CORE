namespace THE_CORE
{
    class Program
    {
        static void Main()
        {
            CoreModule module = new CoreModule();

            Console.WriteLine("--- ENTER ACCESS CODES BELOW ---");
            string inputData = Console.ReadLine();

            try
            {
                Console.WriteLine("Step 1: Cleaning codes...");
                string[] cleanCodes = SecurityScanner.CleanAccessCodes(inputData);

                Console.WriteLine("Step 2: Core activation...");
                module.BootUp(cleanCodes);
            }
            catch (CriticalSystemException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"--- ATTENTION! {ex.Message}");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("--- SYSTEM IS IN A SAFE MODE --- ");
                Console.ResetColor();
            }

            Console.WriteLine("\n--- SYSTEM CLOSING ---");
            Console.ReadKey();
        }
    }
}
