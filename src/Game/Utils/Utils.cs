using System;
using System.Linq;
using Godot;

namespace Game
{
    public static class Utils
    {
        public static Vector2[] GetTransformedPoints(
            Vector2[] points, Vector2 transform)
        {
            Vector2[] transformedPoints = (Vector2[])points.Clone();
            Array.ForEach(transformedPoints, vector => vector *= transform);
            return transformedPoints;
        }
    }
}

