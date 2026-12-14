namespace RouteBuilderApp.Builder
{
    public class FastRouteBuilder : IRouteBuilder
    {
        private Route route = new Route();

        public void Reset()
        {
            route = new Route();
            route.priority = "Швидше";
        }

        public void SetPoints(string from, string to)
        {
            route.from = from;
            route.to = to;
        }

        public void ChooseRoads()
        {
            route.roads.Add("автомагістраль");
            route.roads.Add("об'їзні дороги навколо міст");
        }

        public void AddStops()
        {
            route.stops.Add("заправка");
        }

        public void CalculateDistance()
        {
            route.distance = Cities.GetDistance(route.from, route.to) * 1.15;
        }

        public void CalculateTime()
        {
            route.time = route.distance / 100 + route.stops.Count * 0.5;
        }

        public Route GetResult()
        {
            return route;
        }
    }
}
