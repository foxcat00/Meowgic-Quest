using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleUI : MonoBehaviour
{
    public void QuitGame()
    {
        Application.Quit();
    }
    public void StartGame()
    {
        SceneManager.LoadScene(1);
    }

    private void Start()
    {
        PlayerPrefs.SetInt("redCrystal", 0);
        PlayerPrefs.SetInt("blueCrystal", 0);
        PlayerPrefs.SetInt("yellowCrystal", 0);
        PlayerPrefs.SetInt("purpleCrystal", 0);
        PlayerPrefs.SetInt("whiteCrystal", 0);
        PlayerPrefs.SetInt("medal1", 0);
        PlayerPrefs.SetInt("medal2", 0);
        PlayerPrefs.SetInt("medal3", 0);
        PlayerPrefs.SetInt("HubGemMax", 0);
        PlayerPrefs.SetInt("EnchantedGemMax", 0);
        PlayerPrefs.SetInt("ForgottenGemMax", 0);
        PlayerPrefs.SetInt("TangledGemMax", 0);
        PlayerPrefs.SetInt("HubGemIds", 0);
        PlayerPrefs.SetInt("EnchantedGemIds", 0);
        PlayerPrefs.SetInt("ForgottenGemIds", 0);
        PlayerPrefs.SetInt("TangledGemIds", 0);
        PlayerPrefs.SetInt("firespell", 0);
    }

}
