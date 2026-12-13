using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;
using System.Threading;

namespace Softbody;

public class Screen
{
    public int WIDTH, HEIGHT;

    public Screen(int w, int h)
    {
        WIDTH = w;
        HEIGHT = h;
    }
    public void Display(List<Vector2> positions)
    {
        List<Vector2> screen_poses = new List<Vector2>();
        foreach (Vector2 p in positions)
        {
            screen_poses.Add(new Vector2(Convert.ToInt32(p.X), Convert.ToInt32(p.Y))); //screen position
        }

        string output = string.Empty;

        for (int i = 0; i < HEIGHT; i++)
        {
            for (int j = 0; j < WIDTH; j++)
            {
                Vector2 wh = new Vector2(j, i);
                output += screen_poses.Contains(wh) ? " X" : " .";

            }
            output += "\n";
        }
        Console.Clear();
        Console.Write(output);
        Thread.Sleep(50);
    }
}
