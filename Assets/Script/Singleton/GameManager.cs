using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : Singleton<GameManager>
{
    private void Start()
    {
        tag = "DontDestroyOnLoad";
    }

    //Fire
    public float fireCircleSize = 0.5f;
    public int fireImageCount = 0;
    public bool fireButtonEnabled = true; 
    public bool fireEvolveButtonEnabled = false;
    public bool fireEvolve = false;
    //Nature

    public float natureCircleSize = 0.5f;
    public int natureImageCount = 0; 
    public bool natureButtonEnabled = true;
    public bool natureEvolveButtonEnabled = false;
    public bool natureEvolve = false;
  
    //Water
    public float waterCircleSize = 0.5f;
    public int waterImageCount = 0;
    public bool waterButtonEnabled = true;
    public bool waterEvolveButtonEnabled = false;
    public bool waterEvolve = false;

    //orbArea
    public Sprite[] orbAreaSprites;
    public float orbAreaValue = 0.01f;
    public float orbArea = 0.2f;
    public int orbAreaImageCount = 0;
    public bool orbAreaButtonEnabled = true;

    //orbSpeed
    public Sprite[] orbSpeedSprites;
    public float orbSpeed = 0f;
    public int orbSpeedImageCount = 0;
    public bool orbSpeedButtonEnabled = true;
    public UnityEngine.UI.Image orbSpeedProgressImage;

    //Player Speed
    public Sprite[] playerSpeedSprites;
    public float playerSpeed = 0f;
    public int playerSpeedImageCount = 0;
    public bool playerSpeedButtonEnabled = true;
    public UnityEngine.UI.Image playerSpeedProgressImage;

    //Player Speed
    public Sprite[] dropChanceSprites;
    public float dropChanceSpeed = 0f;
    public int dropChanceImageCount = 0;
    public bool dropChanceButtonEnabled = true;
    public UnityEngine.UI.Image dropChanceProgressImage;

    //Continue
    public bool continueButtonEnabled = true;

}
