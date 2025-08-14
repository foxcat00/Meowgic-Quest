using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gem : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        myCollider = GetComponent<BoxCollider>();
        if(GameObject.FindObjectOfType<LevelStats>().gemIds[id] == 1)
        {
            Destroy(this.gameObject);
        }
    }

    BoxCollider myCollider;
    public int id;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("We hit a thing");
        if (other.gameObject.tag == "Player")
        {
            other.gameObject.GetComponent<AudioSource>().Play();
            GameObject.FindObjectOfType<LevelStats>().gemIds[id] = 1;
            Destroy(this.gameObject);
        }
    }
}
