using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class RopeManager : MonoBehaviour
{

    public int[] nodeCount;
    int curIndex = 0;
    public Transform[] head;
    LineManager[] lineManager;
    Rigidbody2D preRigidbody;
    [SerializeField] GameObject sweet;
    [SerializeField] Material LineMaterial;
    Line[] lines;
   
    void Start()
    {
        lineManager = new LineManager[head.Length];
      
        for (curIndex = 0; curIndex < head.Length; curIndex++)
        {
           
            preRigidbody = head[curIndex].GetComponent<Rigidbody2D>();

            lineManager[curIndex] = head[curIndex].AddComponent<LineManager>();
            lineManager[curIndex].AddMaterial(LineMaterial);
            lineManager[curIndex].AddPoints(head[curIndex].gameObject);
            for (int i = 0; i < nodeCount[curIndex]; i++)
            {
                lineManager[curIndex].AddPoints(GenerateRope(curIndex));
            }
            lineManager[curIndex].AddPoints(sweet);

            GameObject node = head[curIndex].GetChild(0).gameObject;
            node.GetComponent<HingeJoint2D>().connectedAnchor = new Vector2(0, 0);
            

            HingeJoint2D joint = sweet.AddComponent<HingeJoint2D>();
            joint.connectedBody = preRigidbody;
            joint.autoConfigureConnectedAnchor = false;
            joint.connectedAnchor = new Vector2(-0.3f, 0);

        }
    }
    private void Update()
    {
        for (curIndex = 0; curIndex < head.Length; curIndex++)
            //lineManager[curIndex].MySetPosition(head[curIndex],sweet.transform);
            lineManager[curIndex].DrawLine();
    }
    // Update is called once per frame
    GameObject GenerateRope(int index)
    {
        GameObject node = new GameObject("Node");
        node.transform.SetParent(head[index], false);
        CircleCollider2D collider =  node.AddComponent<CircleCollider2D>();
        collider.isTrigger = true;
        collider.radius = 0.3f;
        collider.gameObject.tag = "Joint";

        HingeJoint2D hingeJoint2D =  node.AddComponent<HingeJoint2D>();
        hingeJoint2D.connectedBody = preRigidbody;
        hingeJoint2D.autoConfigureConnectedAnchor = false;
        hingeJoint2D.connectedAnchor = new Vector2(-0.3f, 0);
        Rigidbody2D rigidbody2D = node.GetComponent<Rigidbody2D>();
        rigidbody2D.mass = 0.5f;
        rigidbody2D.angularDrag = 0.1f;
        rigidbody2D.drag = 0.1f;
        preRigidbody = rigidbody2D;
        return node;
    }
    public void CutLine(GameObject child)
    {
        FindLine(child);
    }
    void FindLine(GameObject child)
    {
        Transform parent = child.transform.parent;
        GameObject[] points = new GameObject[parent.childCount];
       // points.Add(parent.gameObject);
        for (int i = 0; i < parent.childCount; i++)
        {
            points[i] = (parent.GetChild(i).gameObject);
        }
        //points.Add(sweet); 
    }
}
