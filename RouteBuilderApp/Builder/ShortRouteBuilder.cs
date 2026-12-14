namespace RouteBuilderApp.Builder
{
    public class ShortRouteBuilder : IRouteBuilder
    {
        private Route route = new Route();

        public void Reset()
        {
            route = new Route();
            route.priority = "Коротше";
        }

        public void SetPoints(string from, string to)
        {
            route.from = from;
            route.to = to;
        }

        public void ChooseRoads()
        {
            route.roads.Add("пряма дорога через села");
            route.roads.Add("ґрунтові ділянки");
        }

        public void AddStops()
        {
        }

        public void CalculateDistance()
        {
            route.distance = Cities.GetDistance(route.from, route.to);
        }

        public void CalculateTime()
        {
            route.time = route.distance / 60 + route.stops.Count * 0.5;
        }

        public Route GetResult()
        {
            return route;
        }
    }
}
