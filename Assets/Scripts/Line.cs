using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Line
{
    float startWidth;
    float endWidth;
    List<GameObject> points = new List<GameObject>();
    public float StartWidth => startWidth;
    public float EndWidth => endWidth;
    public Line(float startWidth, float endWidth)
    {
        this.startWidth = startWidth;
        this.endWidth = endWidth;
    }
    public void AddPoints(GameObject point)
    {
        points.Add(point);
    }
}
