using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class GameData
{
    public static int soundEnabledCheck
    {
        get => PlayerPrefs.GetInt("soundEnable", 0);
        set => PlayerPrefs.SetInt("soundEnable", value);
    }
}
