using System;
using UnityEngine;

namespace Collisions
{
    public enum CollisionContextType
    {
        Collided,
        NotCollided,
        Exception
    }
    
    public struct CollisionContext
    {
        public readonly CollisionContextType Type;
        
        public readonly (Vector3 point, float depth)[] Hits;
        public readonly Vector3 Normal;
        
        public readonly string ExceptionMessage;

        private CollisionContext(CollisionContextType type, (Vector3, float)[] hits, Vector3 normal, string exceptionMessage)
        {
            Type = type;
            Hits = hits;
            Normal = normal;
            ExceptionMessage = exceptionMessage;
        }

        internal static CollisionContext CreateNotCollidedContext() => 
            new CollisionContext(CollisionContextType.NotCollided, null, Vector3.zero, string.Empty);
        internal static CollisionContext CreateCollidedContext((Vector3 point, float depth)[] hits, Vector3 normal) =>
            new CollisionContext(CollisionContextType.Collided, hits, normal, string.Empty);
        internal static CollisionContext CreateExceptionContext(string message) =>
            new CollisionContext(CollisionContextType.Exception, null, Vector3.zero, message);
    }
}