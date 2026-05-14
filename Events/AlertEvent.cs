using System;

namespace THE_CORE.Events
{
    public delegate void AlertEventHandler(string message);

    public static class AlarmSystem
    {
        public static event AlertEventHandler OnAlert;

        public static void TriggerAlert(string reason)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n[ALARM]: SYSTEM ALARM! Reason: {reason}");
            Console.ResetColor();

            OnAlert?.Invoke(reason);
        }
    }
}
