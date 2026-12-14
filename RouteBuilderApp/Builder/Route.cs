namespace RouteBuilderApp.Builder
{
    public class Route
    {
        public string from;
        public string to;
        public string priority;
        public List<string> roads = new List<string>();
        public List<string> stops = new List<string>();
        public double distance;
        public double time;

        public string Show()
        {
            string nl = Environment.NewLine;
            string s = "";
            s += "Пріоритет: " + (priority ?? "—") + nl;
            s += "Звідки: " + (from ?? "—") + nl;
            s += "Куди: " + (to ?? "—") + nl;
            s += "Дороги: " + (roads.Count == 0 ? "—" : string.Join(", ", roads)) + nl;
            s += "Зупинки: " + (stops.Count == 0 ? "—" : string.Join(", ", stops)) + nl;
            s += "Відстань: " + (distance == 0 ? "—" : distance.ToString("0") + " км") + nl;

            if (time == 0)
            {
                s += "Час у дорозі: —";
            }
            else
            {
                int hours = (int)time;
                int minutes = (int)Math.Round((time - hours) * 60);
                s += "Час у дорозі: " + hours + " год " + minutes + " хв";
            }
            return s;
        }
    }
}
