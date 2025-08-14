using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class chest : MonoBehaviour
{

    public void Open()
    {
        Destroy(this.gameObject);
    }
}
