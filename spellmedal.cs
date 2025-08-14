using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class spellmedal : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        mycol = GetComponent<Collider>();
    }

    private void Update()
    {
        this.transform.Rotate(this.transform.up, 1f);
    }

    Collider mycol;
    public enum spellType
    {
        fire, lightning, claws
    }
    public spellType type;

    private void OnTriggerEnter(Collider other)
    {
        PlayerPrefs.SetInt(type.ToString() + "spell", 1);
        Destroy(this.gameObject);
    }
}
