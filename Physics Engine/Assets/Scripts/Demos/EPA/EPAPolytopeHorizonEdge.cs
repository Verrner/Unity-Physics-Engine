namespace PE.Demos.EPA
{
    internal struct EPAPolytopeHorizonEdge
    {
        internal readonly int Point1;
        internal readonly int Point2;

        internal EPAPolytopeHorizonEdge(int point1, int point2)
        {
            Point1 = point1;
            Point2 = point2;
        }
    }
}