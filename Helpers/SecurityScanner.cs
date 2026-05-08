using System;

namespace THE_CORE.Helpers
{
    public static class SecurityScanner
    {
        public static string[] CleanAccessCodes(string dirtyCode)
        {
            string[] codes = dirtyCode.Split(',');

            for (int i = 0; i < codes.Length; i++)
            {
                codes[i] = codes[i].Trim();
            }

            return codes;
        }
    }
}
