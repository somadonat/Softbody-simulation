using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

namespace Softbody;

public static class Physics
{
    public static float GRAVITY = 0.098f;
    public static float DAMPING = 0.985f; //should be between 0 and 1 (both inclusive)

    public static void ConstrainPoints(ref Point p1, ref Point p2, float dist) //dist is the desired distance between the 2 points.
    {
        Vector2 midpoint = (p1.position + p2.position) / 2;
        Vector2 unitVector = Vector2.Normalize(p2.position - p1.position); //The unit vector that points from one of the points to the other.
        Vector2 centerToEnd = unitVector * dist / 2; //The distance between the midpoint and the desired position.

        p2.position = midpoint + centerToEnd;
        p1.position = midpoint - centerToEnd;

    }
}
