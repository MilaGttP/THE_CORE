using System;
using THE_CORE.Events;

namespace THE_CORE.Models.Drones
{
    public abstract class Drone
    {
        public string Model { get; }
        uint _batteryLevel = 100;
        public uint BatteryLevel
        {
            get => _batteryLevel;
            protected set
            {
                if (value > 100)
                {
                    throw new ArgumentOutOfRangeException(nameof(BatteryLevel), 
                        "Battery level cannot exceed 100%.");
                }
                _batteryLevel = value;
            }
        }

        protected Drone(string model)
        {
            Model = model;
            AlarmSystem.OnAlert += SecureDrone;
        }

        private void SecureDrone(string message)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"[DRONE {Model}] is blocked. Reason: {message}");
            Console.ResetColor();
        }

        public void ShowStatus()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"[DRONE]: {Model} | Battery Level: {BatteryLevel}%");
            Console.ResetColor();
        }

        public abstract void PerformTask();
    }
}
