using System;
using THE_CORE.Interfaces.Drones;

namespace THE_CORE.Models.Drones
{
    public class FixerDrone : Drone, IRepairable
    {
        public FixerDrone() : base("Fixer-x5") { }
        public void Repair()
        {
            Console.WriteLine($"{Model} is repairing the target");
        }
        public override void PerformTask()
        {
            Repair();
        }
    }
}
