namespace RouteBuilderApp.Builder
{
    public interface IRouteBuilder
    {
        void Reset();
        void SetPoints(string from, string to);
        void ChooseRoads();
        void AddStops();
        void CalculateDistance();
        void CalculateTime();
        Route GetResult();
    }
}
