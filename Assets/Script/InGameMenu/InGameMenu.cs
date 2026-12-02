using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InGameMenu : MonoBehaviour
{
    public Button pauseButton;
    public Button resumeButton;
    public Button soundButton;
    private bool soundOn = true;
    public GameObject gamePausedScreen;
    public Sprite[] soundButtonSprites = null;

    private void Start()
    {
        gamePausedScreen.SetActive(false);
        //soundButton.image.sprite = soundButtonSprites[0];
    }
    public void OnResumeGameClick()
    {
        Time.timeScale = 1f;
        gamePausedScreen.SetActive(false);
    }

    public void OnPauseButtonOnClick()
    {
        Time.timeScale = 0f;
        gamePausedScreen.SetActive(true);
    }
    public void OnSoundButtonOnClick()
    {
        if(soundOn)
        {
            ThemeSong.ThemeSongMute(true);
            soundOn = false;
            soundButton.image.sprite = soundButtonSprites[1];
        }
        else
        {
            ThemeSong.ThemeSongMute(false);
            soundOn = true;
            soundButton.image.sprite = soundButtonSprites[0];
        }
    }

    private void Awake()
    {
        pauseButton.onClick.AddListener(() => OnPauseButtonOnClick());
        resumeButton.onClick.AddListener(() => OnResumeGameClick());
        soundButton.onClick.AddListener(() => OnSoundButtonOnClick());
    }
}
