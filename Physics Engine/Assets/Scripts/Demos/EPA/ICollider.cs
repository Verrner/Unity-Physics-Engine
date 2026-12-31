namespace PE.Demos.EPA
{
    internal interface ICollider
    {
        protected IConvexColliderPart[] ConvexParts { get; }

        internal EPAStep[] GetSteps(ICollider collider)
        {
            return ConvexParts[0].GetSteps(collider.ConvexParts[0]);
        }
    }
}