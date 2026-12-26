using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    public AudioSource[] backAudioArray = new AudioSource[2];
    private AudioSource backAudio;
    public static MusicManager instance;


    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(this.gameObject);
        }
        checkAudioToPlayInScene();
    }


    private void Start()
    {
        //DontDestroyOnLoad(this.gameObject);
        checkManipulation();
    }

    public void checkManipulation()
    {
        if (GameData.soundEnabledCheck == 0)
        {
            backAudio.Play();
        }
        else
        {
            backAudio.Pause();
        }
    }
    public void MusicOn()
    {
        if (SceneManager.GetActiveScene().buildIndex == 1)
        {

            backAudio = backAudioArray[0];

            if (GameData.soundEnabledCheck == 0)
            {
                backAudio.Play();
            }
            if (GameData.soundEnabledCheck == 1)
            {
                backAudio.Pause();
            }
        }
        if (SceneManager.GetActiveScene().buildIndex == 2)
        {
            backAudio = backAudioArray[1];

            if (GameData.soundEnabledCheck == 0)
            {
                backAudio.Play();
            }
            if (GameData.soundEnabledCheck == 1)
            {
                backAudio.Pause();
            }
        }


    }

    public void MusicOff()
    {
        if (SceneManager.GetActiveScene().buildIndex == 1)
        {
            backAudio = backAudioArray[0];
            if (GameData.soundEnabledCheck == 0)
            {
                backAudio.Play();
            }
            if (GameData.soundEnabledCheck == 1)
            {
                backAudio.Pause();
            }
        }
        if (SceneManager.GetActiveScene().buildIndex == 2)
        {
            backAudio = backAudioArray[1];
            if (GameData.soundEnabledCheck == 0)
            {
                backAudio.Play();
            }
            if (GameData.soundEnabledCheck == 1)
            {
                backAudio.Pause();
            }
        }        
    }


    public void volumeUp()
    {
        backAudio.volume = 0.1f;
    }

    public void volumeDown()
    {
        backAudio.volume = 1.0f;
    }

    void checkAudioToPlayInScene()
    {
        if (SceneManager.GetActiveScene().buildIndex == 1)
        {
            backAudio = backAudioArray[0];
        }
        if (SceneManager.GetActiveScene().buildIndex == 2)
        {
            backAudio = backAudioArray[1];
        }


        if(GameData.soundEnabledCheck==0)
        {
            backAudio.Play();
        }
        if(GameData.soundEnabledCheck==1)
        {
            backAudio.Pause();
        }
        
    }

}