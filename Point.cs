using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;
using Softbody;

namespace Softbody;

public struct Point
{
    public Vector2 position { get; set; }
    public Vector2 velocity { get; set; }
    public Vector2 acceleration { get; set; }
    public Vector2 prevPos;

    public Point(Vector2 pos, Vector2 vel, Vector2 acc)
    {
        position = pos;
        velocity = vel;
        acceleration = acc;
        prevPos = position - velocity;
    }

    public void Step()
    {
        //position += velocity;
        //velocity *= Physics.DAMPING;
        //velocity += acceleration;
        Vector2 temp = position;

        position += (position - prevPos) * Physics.DAMPING + acceleration;

        prevPos = temp;
    }

    public void CheckCollisionBoundingBox(Vector2 min, Vector2 max)
    {
        //if (position.Y <= min.Y || position.Y >= max.Y)
        // {
        //    velocity = new Vector2(velocity.X, -1 * velocity.Y);
        // }
        // if (position.X <= min.X || position.X >= max.X)
        //{
        //    velocity = new Vector2(-1 * velocity.X, velocity.Y);
        // }

        if (position.Y <= min.Y)
        {
            // Clamp position
            position = new Vector2(position.X, min.Y);
            Vector2 newVel = prevPos - position; // Reflect motion
            prevPos = position + new Vector2(newVel.X, -newVel.Y);


        }
        else if (position.Y >= max.Y)
        {
            position = new Vector2(position.X, max.Y);

            Vector2 newVel = prevPos - position; // Reflect motion
            prevPos = position + new Vector2(newVel.X, -newVel.Y);

        }
        if (position.X <= min.X)
        {
            position = new Vector2(min.X, position.Y);

            Vector2 newVel = prevPos - position; // Reflect motion
            prevPos = position + new Vector2(-newVel.X, newVel.Y);


        }
        else if (position.X >= max.X)
        {
            position = new Vector2(max.X, position.Y);


            Vector2 newVel = prevPos - position; // Reflect motion
            prevPos = position + new Vector2(-newVel.X, newVel.Y);
        }

    }
}