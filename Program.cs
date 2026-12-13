using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;
namespace Softbody;

public static class Program
{
    public static Vector2 ZERO = new Vector2(0, 0);
    //Create a display
    public static Screen screen = new Screen(22, 40);
    public static Vector2 CENTER = new Vector2(screen.WIDTH / 2, screen.HEIGHT / 2);
    public static Point point = new Point(CENTER, new Vector2(5, -2), new Vector2(0, Physics.GRAVITY));
    public static Point point2 = new Point(CENTER, new Vector2(-2, 2), new Vector2(0, Physics.GRAVITY));
    public static bool isRunning = true;


    public static SoftBall ball = new SoftBall(CENTER,1,6);
    public static void Main(string[] args)
    {
        //Simulation loop
        while (isRunning)
        {
            Update();
        }

    }

    public static void Update()
    {
        // point.Step();
        // point.CheckCollisionBoundingBox(new Vector2(0, 0), new Vector2(screen.WIDTH, screen.HEIGHT));
        // point2.Step();
        // point2.CheckCollisionBoundingBox(new Vector2(0, 0), new Vector2(screen.WIDTH, screen.HEIGHT));
        // Physics.ConstrainPoints(ref point, ref point2, 8);
        List<Vector2> positions = new List<Vector2>();

        // for (int i = 0; i < screen.WIDTH; i++)
        // {
        //     for (int j = 0; j < screen.HEIGHT; j++)
        //     {
        //         if (Vector2.Distance(point.position, new Vector2(i, j)) < 1.1 || Vector2.Distance(point2.position, new Vector2(i, j)) < 1.1)
        //         {
        //             positions.Add(new Vector2(i, j));
        //         }

        //     }
        // }

        ball.Step(screen.WIDTH, screen.HEIGHT);

        for (int i = 0; i < screen.WIDTH; i++)
        {
            for (int j = 0; j < screen.HEIGHT; j++)
            {
                foreach (Point p in ball.GetPoints()){

                    if (Vector2.Distance(p.position, new Vector2(i, j)) < 1.1)
                    {
                        positions.Add(new Vector2(i, j));
                    }
                }

            }
        }

        screen.Display(positions);
    }

}