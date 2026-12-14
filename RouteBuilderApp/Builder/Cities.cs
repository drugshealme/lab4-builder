namespace RouteBuilderApp.Builder
{
    public static class Cities
    {
        public static string[] Names = { "Київ", "Львів", "Одеса", "Харків", "Дніпро" };

        private static int[,] km =
        {
            {   0,   540,   475,   480,   480 },
            { 540,     0,   790,  1020,  1000 },
            { 475,   790,     0,   700,   450 },
            { 480,  1020,   700,     0,   215 },
            { 480,  1000,   450,   215,     0 }
        };

        public static int GetDistance(string from, string to)
        {
            int i = Array.IndexOf(Names, from);
            int j = Array.IndexOf(Names, to);
            return km[i, j];
        }
    }
}
