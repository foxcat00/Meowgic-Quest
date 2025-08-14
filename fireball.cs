using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class fireball : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        myCol = GetComponent<SphereCollider>();
    }

    SphereCollider myCol;
    float speed = 20f;

    // Update is called once per frame
    void Update()
    {
        transform.position += transform.forward * speed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.transform.root.gameObject.GetComponent<chest>() != null)
        {
            Debug.Log("we hit a chest");
            Destroy(other.transform.root.gameObject);
        }
        Destroy(this.gameObject);
    }
}
