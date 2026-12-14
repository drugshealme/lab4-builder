namespace RouteBuilderApp.Builder
{
    public class RouteDirector
    {
        private IRouteBuilder builder;

        public static string[] StepNames =
        {
            "Reset()",
            "SetPoints()",
            "ChooseRoads()",
            "AddStops()",
            "CalculateDistance()",
            "CalculateTime()"
        };

        public void SetBuilder(IRouteBuilder b)
        {
            builder = b;
        }

        public Route BuildRoute(string from, string to)
        {
            for (int i = 0; i < StepNames.Length; i++)
                DoStep(i, from, to);
            return builder.GetResult();
        }

        public void DoStep(int step, string from, string to)
        {
            switch (step)
            {
                case 0: builder.Reset(); break;
                case 1: builder.SetPoints(from, to); break;
                case 2: builder.ChooseRoads(); break;
                case 3: builder.AddStops(); break;
                case 4: builder.CalculateDistance(); break;
                case 5: builder.CalculateTime(); break;
            }
        }
    }
}
