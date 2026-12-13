using System;
using System.Collections.Generic;
using System.Drawing;
using System.Numerics;

namespace Softbody;

public class SoftBall{
    private List<Point> points = new List<Point>();
    private Vector2 position;
    private float radius;

    public SoftBall(Vector2 position, float radius,int size = 6){
        if(size < 6) throw new System.Exception();
        this.position = position;
        this.radius = radius;

        Point center = new Point(position, Vector2.Zero, new Vector2(0, Physics.GRAVITY));
        for (int i = 0; i < size; ++i){
            Point p = new Point(position + new Vector2(MathF.Sin(i*2*MathF.PI), MathF.Cos(i*2*MathF.PI)), Vector2.Zero, new Vector2(0, Physics.GRAVITY));
        }
    }

    public List<Point> GetPoints(){
        return points;
    }

    public void Step(int W, int H){
        float pointDist = 2*radius*MathF.Sin(MathF.PI/points.Count);
        points.ForEach(p=>{
            p.Step();
            p.CheckCollisionBoundingBox(Vector2.Zero, new Vector2(W, H));
            }
        );
        for (int i=0; i< points.Count; ++i){
            if(i == 0) continue;
            else if ( i == 1) {
                Point p1 = points[1];
                Point p2 = points[points.Count-1];
                Physics.ConstrainPoints(ref p1, ref p2, pointDist);
                Point p0 = points[0];
                Physics.ConstrainPoints(ref p1, ref p0, radius);
                points[1] = p1;
                points[points.Count-1] = p2;
                points[0] = p0;
            }
            else{
                Point p1 = points[i];
                Point p2 = points[i-1];
                Physics.ConstrainPoints(ref p1, ref p2, pointDist);
                Point p0 = points[0];
                Physics.ConstrainPoints(ref p1, ref p0, radius);
                points[i] = p1;
                points[i-1] = p2;
                points[0] = p0;
            }            
        }
    }
}