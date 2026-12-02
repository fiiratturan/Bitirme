using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

[System.Serializable]
public class ButtonPackage
{
    public Button button;
    public TMP_Text textName;
    public TMP_Text textValue;
}
public class CharacterScreen : MonoBehaviour
{
    public TMP_Text SkillPoint;
    public List<ButtonPackage> packages;
    public Button skipButton;

    public PlayerStats stats;
    int skillPoint = 10;
    private Dictionary<Button, UnityEngine.Events.UnityAction> buttonActions;

    // Start is called before the first frame update
    void Start()
    {
        UpdateTexts();
        ButtonEnable(skipButton, false);
    }

    // Update is called once per frame
    void Awake()
    {
        InitializeButtonActions();
        skipButton.onClick.AddListener(skipButton_OnClick);
    }
    void UpdateTexts()
    {
        
        SkillPoint.text = skillPoint.ToString();
        packages[0].textValue.text = stats.fireDamage.Value.ToString();
        packages[1].textValue.text = stats.natureDamage.Value.ToString();
        packages[2].textValue.text = stats.waterDamage.Value.ToString();
        //packages[3].textValue.text = stats.basicDamage.Value.ToString();
        //Debug.Log("Text güncellendi");
    }

    private void InitializeButtonActions()
    {
        
        buttonActions = new Dictionary<Button, UnityEngine.Events.UnityAction>
        {
            { packages[0].button, () => Button_OnClick(stats.fireDamage,packages[0].button) },
            { packages[1].button, () => Button_OnClick(stats.natureDamage,packages[1].button) },
            { packages[2].button, () => Button_OnClick(stats.waterDamage,packages[2].button) }
            //,{ packages[3].button, () => Button_OnClick(stats.basicDamage,packages[3].button) }
        };
    }

    private void OnEnable()
    {
        foreach (var entry in buttonActions)
        {
            entry.Key.onClick.AddListener(entry.Value);
        }
        
    }

    private void OnDisable()
    {
        foreach (var entry in buttonActions)
        {
            entry.Key.onClick.RemoveListener(entry.Value);
        }

    }

    void ButtonEnable(Button button,bool enabled)
    {
        button.interactable = enabled; 
    }
    void Button_OnClick(Stat stat,Button button)
    {
        
        if (skillPoint != 0)
        {
            stat.Value++;
            skillPoint--;
        }
        
        if (skillPoint == 0)
        {
            foreach(var buttons in packages)
            {
                ButtonEnable(buttons.button, false);
            }
                ButtonEnable(skipButton,true);
        }

        UpdateTexts();
    }
    public void skipButton_OnClick()
    {
        SceneManager.LoadScene("mainScene");
    }





}
