using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LineManager : MonoBehaviour
{
    private LineRenderer line;
    public Material lineMaterial;
    List<GameObject> points;
    private void Awake()
    {
        points = new List<GameObject>();
        line = gameObject.AddComponent<LineRenderer>();
        line.startWidth = 0.25f;
        line.endWidth = 0.25f;
      //  line.material = lineMaterial;
    }
    public void AddMaterial(Material material)
    {
        line.material = material;
    }
    public void AddPoints(GameObject point)
    {
        points.Add(point);
    }
    public void MySetPosition(Transform parents, Transform sweet)
    {
        // 获取子物体数量
        int num = parents.childCount+1+1;
        // 设置线条点数量
        line.positionCount = num ;

        Debug.Log("LineNum: " + num);

        // 遍历赋值（关键：从 0 开始，不能 +1）
        line.SetPosition(0, parents.position);
        for (int i = 1; i < num-1; i++)
        {
            Vector2 pos = parents.GetChild(i-1).position;
            Debug.Log(pos);
            line.SetPosition(i, pos);  // 这里修复了！
        }
        line.SetPosition(num-1,sweet.position);
    }
    public void DrawLine()
    {
        if (points[points.Count - 1] == null)
            points.Remove(points[points.Count - 1]);
        line.positionCount = points.Count;
        for (int i = 0; i < points.Count; i++) 
        {
            if (points[i].CompareTag("Joint"))
            {
                Vector2 pos = points[i].transform.position;
                line.SetPosition(i, pos);
            }
            else
            {
                line.positionCount = i;

                break;
            }
        }
    }
}
