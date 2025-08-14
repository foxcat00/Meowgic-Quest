using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelStats : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        int myScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex;
        level = new string("");
        if (myScene == 1)
        {
            level = "HubGemIds";
        }
        if (myScene == 2)
        {
            level = "ForgottenGemIds";
        }
        if (myScene == 3)
        {
            level = "EnchantedGemIds";
        }
        if (myScene == 4)
        {
            level = "TangledGemIds";
        }
        Gem[] gems = GameObject.FindObjectsOfType<Gem>();
        TotalGems = gems.Length;
        if (PlayerPrefs.GetInt(level) == 1)
        {
            gemIds = new int[TotalGems];
            for (int i = 0; i < gemIds.Length; i++)
            {
                gemIds[i] = PlayerPrefs.GetInt(level + i.ToString());
            }
        }
        if (PlayerPrefs.GetInt(level) == 0)
        {
            gemIds = new int[TotalGems];
            for (int i = 0; i < gemIds.Length; i++)
            {
                gemIds[i] = 0;
            }
            PlayerPrefs.SetInt(level, 1);
        }
        
    }

    string level;
    public int[] gemIds;
    public int gemCounter()
    {
        int count = 0;
        for (int i = 0; i < gemIds.Length; i++)
        {
            if(gemIds[i] == 1)
            {
                count += 1;
            }
        }
        return count;
    }
    public int TotalGems;

    public void SaveGems()
    {
        for (int i = 0; i < gemIds.Length; i++)
        {
            PlayerPrefs.SetInt(level + i.ToString(), gemIds[i]);
        }
    }
}
