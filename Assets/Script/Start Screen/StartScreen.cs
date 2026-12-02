using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartScreen : MonoBehaviour
{
    public Button startButton;

    // Start is called before the first frame update

    void Awake()
    {
        startButton.onClick.AddListener(StartButton_OnClick);
    }
    public void StartButton_OnClick()
    {
        SceneManager.LoadScene("CharacterScreen");
    }
}
