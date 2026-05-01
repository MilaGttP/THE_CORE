using System;

namespace THE_CORE
{
    public struct SectionCoords
    {
        public int X { get; }
        public int Y { get; }
        public int Z { get; }

        public SectionCoords(int x, int y, int z)
        {
            this.X = x;
            this.Y = y;
            this.Z = z;
        }

        // TO DO: indexer

        public static SectionCoords operator +(SectionCoords a, SectionCoords b)
        {
            return new SectionCoords(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        }

        public override string ToString()
        {
            return $"[X:{X}, Y:{Y}, Z:{Z}]";
        }
    }
}
