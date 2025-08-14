using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Portal : MonoBehaviour
{

    public int myScene;
    public int targetScene;
    public Collider myCollider;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("We hit a thing");
        if (other.gameObject.tag == "Player")
        {
            string level = new string("a");
            if(myScene == 1)
            {
                level = "HubGemMax";
            }
            if (myScene == 2)
            {
                level = "ForgottenGemMax";
            }
            if (myScene == 3)
            {
                level = "EnchantedGemMax";
            }
            if (myScene == 4)
            {
                level = "TangledGemMax";
            }
            if (GameObject.FindObjectOfType<LevelStats>().gemCounter() > PlayerPrefs.GetInt(level))
            {
                PlayerPrefs.SetInt(level, GameObject.FindObjectOfType<LevelStats>().gemCounter());
            }
            GameObject.FindObjectOfType<LevelStats>().SaveGems();
            SceneManager.LoadScene(targetScene);
        }
    }
}
