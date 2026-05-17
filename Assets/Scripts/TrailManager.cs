using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrailManager : MonoBehaviour
{
    // Start is called before the first frame update
    TrailRenderer trailRenderer;
    RopeManager lineManager;
    void Start()
    {
        trailRenderer = GetComponentInChildren<TrailRenderer>();
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            trailRenderer.enabled = false;
        }
        if (Input.GetMouseButton(0)) 
        {
            trailRenderer.enabled = true;
            Vector2 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            trailRenderer.transform.position = worldPos;

            var hit = Physics2D.Raycast(worldPos, Vector2.zero);
            if (hit.collider != null)
            {
                if (hit.collider.CompareTag( "Joint"))
                {
                    hit.collider.gameObject.SetActive(false);
                    hit.collider.gameObject.tag = "0";
                   //Destroy(hit.collider.gameObject);
                  
                }
            }
        }
    }
}
