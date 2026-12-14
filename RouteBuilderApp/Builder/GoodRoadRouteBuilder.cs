namespace RouteBuilderApp.Builder
{
    public class GoodRoadRouteBuilder : IRouteBuilder
    {
        private Route route = new Route();

        public void Reset()
        {
            route = new Route();
            route.priority = "Краща дорога";
        }

        public void SetPoints(string from, string to)
        {
            route.from = from;
            route.to = to;
        }

        public void ChooseRoads()
        {
            route.roads.Add("траси з новим асфальтом");
            route.roads.Add("обласні дороги після ремонту");
        }

        public void AddStops()
        {
            route.stops.Add("заправка");
            route.stops.Add("кафе для відпочинку");
        }

        public void CalculateDistance()
        {
            route.distance = Cities.GetDistance(route.from, route.to) * 1.08;
        }

        public void CalculateTime()
        {
            route.time = route.distance / 85 + route.stops.Count * 0.5;
        }

        public Route GetResult()
        {
            return route;
        }
    }
}
