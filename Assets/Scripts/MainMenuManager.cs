using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    string privacyPolicyWebsite = "https://www.termsfeed.com/live/77f7d6a2-73c2-4381-8508-9d1e24690ebe";
    string shareWebsite = "https://play.google.com/store/apps/details?id=com.yourcompany.number.drop.puzzle.game";

    public GameObject soundOnbutton;
    public GameObject soundOffbutton;

    public adMobScript admobScriptInstance;
    public bool testCheck;

    public void Awake()
    {
        if (GameData.soundEnabledCheck == 0)
        {
            soundOffbutton.SetActive(false);
            soundOnbutton.SetActive(true);
        }
        if (GameData.soundEnabledCheck == 1)
        {
            soundOffbutton.SetActive(true);
            soundOnbutton.SetActive(false);
        }

        if(testCheck)
        admobScriptInstance.LoadBannerAd();
    }
    public void playButton()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
    public void RateUsButton()
    {

    }
    public void ShareButton()
    {
        Application.OpenURL(shareWebsite);
    }
    public void PPButton()
    {
        Application.OpenURL(privacyPolicyWebsite);
    }

    public void soundOn()
    {
        GameData.soundEnabledCheck = 0;
    }
    public void soundOff()
    {
        GameData.soundEnabledCheck = 1;
    }


    public void OnDestroy()
    {
        admobScriptInstance.destroyBannerAd();
    }
}
