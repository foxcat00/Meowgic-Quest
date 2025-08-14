using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FloatingPlatform : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        startPos = this.transform.position;
        targetPos = topPos;
    }

    public bool on;
    public float speed;
    Vector3 startPos;
    public Vector3 topPos;
    public Vector3 bottomPos;
    Vector3 targetPos;

    // Update is called once per frame
    void Update()
    {
        if (on)
        {
            // Move our position a step closer to the target.
            var step = speed * Time.deltaTime; // calculate distance to move
            transform.position = Vector3.MoveTowards(transform.position, targetPos, step);

            // Check if the position of the cube and sphere are approximately equal.
            if (Vector3.Distance(transform.position, targetPos) < 0.001f)
            {
                if (Vector3.Distance(transform.position, bottomPos) < 0.001f)
                {
                    targetPos = topPos;
                }
                if (Vector3.Distance(transform.position, topPos) < 0.001f)
                {
                    targetPos = bottomPos;
                }                
            }
        }
    }
}
