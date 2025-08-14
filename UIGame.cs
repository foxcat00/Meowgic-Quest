using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UIGame : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        stats = GameObject.FindObjectOfType<LevelStats>();
    }

    public TMP_Text gemText;
    LevelStats stats;
    public Image rCrystal;
    public Image bCrystal;
    public Image yCrystal;
    public Image pCrystal;
    public Image wCrystal;
    public Image medal1;
    public Image medal2;
    public Image medal3;
    public GameObject quitmenu;

    private void FixedUpdate()
    {
        gemText.text = stats.gemCounter().ToString() + " / " + stats.TotalGems.ToString();
        if(PlayerPrefs.GetInt("redCrystal") == 1)
        {
            rCrystal.color = new Color(1f, 1f, 1f, 1f);
        }
        if (PlayerPrefs.GetInt("blueCrystal") == 1)
        {
            bCrystal.color = new Color(1f, 1f, 1f, 1f);
        }
        if (PlayerPrefs.GetInt("yellowCrystal") == 1)
        {
            yCrystal.color = new Color(1f, 1f, 1f, 1f);
        }
        if (PlayerPrefs.GetInt("purpleCrystal") == 1)
        {
            pCrystal.color = new Color(1f, 1f, 1f, 1f);
        }
        if (PlayerPrefs.GetInt("whiteCrystal") == 1)
        {
            wCrystal.color = new Color(1f, 1f, 1f, 1f);
        }
        if (PlayerPrefs.GetInt("medal1") == 1)
        {
            medal1.color = new Color(1f, 1f, 1f, 1f);
        }
        if (PlayerPrefs.GetInt("medal2") == 1)
        {
            medal2.color = new Color(1f, 1f, 1f, 1f);
        }
        if (PlayerPrefs.GetInt("medal3") == 1)
        {
            medal3.color = new Color(1f, 1f, 1f, 1f);
        }
    }

    public void QuitMenu()
    {
        quitmenu.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
    }
    public void QuitToTitle()
    {
        SceneManager.LoadScene(0);
    }
    public void CloseMenu()
    {
        quitmenu.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
    }
}
