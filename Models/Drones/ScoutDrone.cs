using System;
using THE_CORE.Interfaces.Drones;

namespace THE_CORE.Models.Drones
{
    public class ScoutDrone : Drone, IFlyable
    {
        public ScoutDrone() : base("Scout-X1") { }
        public void Fly()
        {
            Console.WriteLine($"{Model} is flying at high speed, scouting the area.");
        }
        public override void PerformTask()
        {
            Fly();
        }
    }
}
