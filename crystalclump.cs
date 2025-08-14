using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class crystalclump : MonoBehaviour
{
    private void Start()
    {
        myCol = GetComponent<Collider>();
        myLight = GetComponentInChildren<Light>();
    }
    public Collider myCol;
    public Light myLight;
    public string color;
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("We hit a thing");
        if (other.gameObject.tag == "Player")
        {
            //log that we now have this crystal
            myLight.enabled = false;
            PlayerPrefs.SetInt(new string(color + "Crystal"), 1);
        }
    }
}
