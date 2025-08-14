using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PawMedal : MonoBehaviour
{
    void Start()
    {
        myCollider = GetComponent<BoxCollider>();
        if (PlayerPrefs.GetInt("medal" + numMedal.ToString()) == 1)
        {
            Destroy(this.gameObject);
        }
    }

    BoxCollider myCollider;
    public int numMedal;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("We hit a thing");
        if (other.gameObject.tag == "Player")
        {
            PlayerPrefs.SetInt("medal" + numMedal.ToString(), 1);
            Destroy(this.gameObject);
        }
    }
}
