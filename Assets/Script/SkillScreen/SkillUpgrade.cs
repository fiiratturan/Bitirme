using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkillUpgrade : MonoBehaviour
{
    //Fire
    public Sprite[] fireSprites;
    public Button fireButton;
    public Button fireEvolveButton;
    public UnityEngine.UI.Image fireProgressImage;

    //Nature
    public Sprite[] natureSprites;
    public Button natureButton;
    public Button natureEvolveButton;
    public UnityEngine.UI.Image natureProgressImage;

    //Water
    public Sprite[] waterSprites;
    public Button waterButton;
    public Button waterEvolveButton;
    public UnityEngine.UI.Image waterProgressImage;

    //orbArea
    public Sprite[] orbAreaSprites;
    public float orbAreaValue = 0.01f;

    public Button orbAreaButton;
    public UnityEngine.UI.Image orbAreaProgressImage;

    //orbSpeed
    public Sprite[] orbSpeedSprites;
    public Button orbSpeedButton;
    public UnityEngine.UI.Image orbSpeedProgressImage;

    //Player Speed
    public Sprite[] playerSpeedSprites;
    public Button playerSpeedButton;
    public UnityEngine.UI.Image playerSpeedProgressImage;

    //Drop Chance
    public Sprite[] dropChanceSprites;
    public Button dropChanceButton;
    public UnityEngine.UI.Image dropChanceProgressImage;

    //Continue
    public Button continueButton;
    public static bool continueButtonEnabled = true;

    public TMP_Text statPointText;

    public Player player;
    public PlayerStats playerStats;
    public FireDamage fireOrb;
    public NatureDamage natureOrb;
    public WaterDamage waterOrb;

    private Transform elementTransform;
    public Transform rotationCenterTransform;
    public GameObject skillUpgradePanel;


    private void Start()
    {    
        rotationCenterTransform = player.transform.Find("RotationCenter");
        UpdateAll();
    }
    private void Awake()
    {    
        fireButton.onClick.AddListener(() => OnFireButtonClick());
        natureButton.onClick.AddListener(() => OnNatureButtonClick());
        waterButton.onClick.AddListener(() => OnWaterButtonClick());
        orbAreaButton.onClick.AddListener(() => OnOrbAreaButtonClick());
        orbSpeedButton.onClick.AddListener(() => OnOrbSpeedButtonClick());
        continueButton.onClick.AddListener(() => OnContinueButtonClick());
        fireEvolveButton.onClick.AddListener(() => OnFireEvolveClick());
        natureEvolveButton.onClick.AddListener(() => OnNatureEvolveClick());
        waterEvolveButton.onClick.AddListener(() => OnWaterEvolveClick());
        playerSpeedButton.onClick.AddListener(() => OnPlayerSpeedButtonClick());
        dropChanceButton.onClick.AddListener(() => OnDropChanceButtonClick());
    }
    private void Update()
    {
        statPointText.text = playerStats.statPoint.Value.ToString();
        //Debug.Log("Stat Point :" + PlayerLevel.statPoint);
        if (playerStats.statPoint.Value == 0)
        {
            fireButton.interactable = false;
            fireEvolveButton.interactable = false;
            natureButton.interactable = false;
            natureEvolveButton.interactable = false;
            waterButton.interactable = false;
            waterEvolveButton.interactable = false;
            orbAreaButton.interactable = false;
            orbSpeedButton.interactable = false;
            playerSpeedButton.interactable = false;
            dropChanceButton.interactable = false;
        }
        else
        {
            ButtonInteractable(fireButton, GameManager.Instance.fireButtonEnabled);
            ButtonInteractable(fireEvolveButton, GameManager.Instance.fireEvolveButtonEnabled);
            ButtonInteractable(natureButton, GameManager.Instance.natureButtonEnabled);
            ButtonInteractable(natureEvolveButton, GameManager.Instance.natureEvolveButtonEnabled);
            ButtonInteractable(waterButton, GameManager.Instance.waterButtonEnabled);
            ButtonInteractable(waterEvolveButton, GameManager.Instance.waterEvolveButtonEnabled);
            ButtonInteractable(orbAreaButton, GameManager.Instance.orbAreaButtonEnabled);
            ButtonInteractable(orbSpeedButton, GameManager.Instance.orbSpeedButtonEnabled);
            ButtonInteractable(playerSpeedButton, GameManager.Instance.playerSpeedButtonEnabled);
            ButtonInteractable(dropChanceButton, GameManager.Instance.dropChanceButtonEnabled);
        }
    }
    private void ButtonInteractable(Button button,bool interactable)
    {
        button.interactable = interactable;
    }
    private void OnFireButtonClick()
    {
        playerStats.statPoint.Value--;
        UpdateOrbSize("Fire");
        UpdateImage(fireProgressImage, fireSprites, "Fire");
    }
    private void OnFireEvolveClick()
    {
        playerStats.statPoint.Value--;
        GameManager.Instance.fireEvolve = true;
        fireOrb.animator.SetBool("FireEvolve", true);
        fireOrb.Evolve();
        GameManager.Instance.fireEvolveButtonEnabled = false;
    }
    private void OnNatureButtonClick()
    {
        playerStats.statPoint.Value--;
        UpdateOrbSize("Nature");
        UpdateImage(natureProgressImage, natureSprites, "Nature");
    }
    private void OnNatureEvolveClick()
    {
        playerStats.statPoint.Value--;
        GameManager.Instance.natureEvolve = true;
        natureOrb.animator.SetBool("NatureEvolve", true);
        natureOrb.Evolve();
        GameManager.Instance.natureEvolveButtonEnabled = false;
    }
    private void OnWaterButtonClick()
    {
        playerStats.statPoint.Value--; 
        UpdateOrbSize("Water");
        UpdateImage(waterProgressImage, waterSprites, "Water");
    }
    private void OnWaterEvolveClick()
    {
        playerStats.statPoint.Value--;
        GameManager.Instance.waterEvolve = true;
        waterOrb.animator.SetBool("WaterEvolve", true);
        waterOrb.Evolve();
        GameManager.Instance.waterEvolveButtonEnabled = false;
    }

    private void OnOrbAreaButtonClick()
    {
        playerStats.statPoint.Value--;
        UpdateOrbArea();
        UpdateImage(orbAreaProgressImage, orbAreaSprites, "OrbArea");
    }
    private void OnOrbSpeedButtonClick()
    {
        playerStats.statPoint.Value--;
        UpdateOrbSpeed();
        UpdateImage(orbSpeedProgressImage, orbSpeedSprites, "OrbSpeed");
    }
    private void OnPlayerSpeedButtonClick()
    {
        playerStats.statPoint.Value--;
        UpdatePlayerSpeed();
        UpdateImage(playerSpeedProgressImage, playerSpeedSprites, "PlayerSpeed");
    }
    private void OnDropChanceButtonClick()
    {
        playerStats.statPoint.Value--;
        UpdateDropChance();
        UpdateImage(dropChanceProgressImage, dropChanceSprites, "DropChance");
    }
    /*public IEnumerator deneme()
    {
        UpdatePlayerSpeed();
        UpdateDropChance();
        UpdateOrbSize("Fire");
        UpdateOrbSize("Nature");
        UpdateOrbSize("Water");
        UpdateOrbArea();
        UpdateOrbSpeed();
        yield return new WaitForSeconds(3f);
        UpdatePlayerSpeed();
        UpdateDropChance();
        UpdateOrbSize("Fire");
        UpdateOrbSize("Nature");
        UpdateOrbSize("Water");
        UpdateOrbArea();
        UpdateOrbSpeed();
        yield return new WaitForSeconds(3f);
        UpdatePlayerSpeed();
        UpdateDropChance();
        UpdateOrbSize("Fire");
        UpdateOrbSize("Nature");
        UpdateOrbSize("Water");
        UpdateOrbArea();
        UpdateOrbSpeed();
        yield return new WaitForSeconds(3f);
        UpdatePlayerSpeed();
        UpdateDropChance();
        UpdateOrbSize("Fire");
        UpdateOrbSize("Nature");
        UpdateOrbSize("Water");
        UpdateOrbArea();
        UpdateOrbSpeed();
        yield return new WaitForSeconds(3f);
        UpdatePlayerSpeed();
        UpdateDropChance();
        UpdateOrbSize("Fire");
        UpdateOrbSize("Nature");
        UpdateOrbSize("Water");
        UpdateOrbArea();
        UpdateOrbSpeed();
        yield return new WaitForSeconds(3f);
        UpdatePlayerSpeed();
        UpdateDropChance();
        UpdateOrbSize("Fire");
        UpdateOrbSize("Nature");
        UpdateOrbSize("Water");
        UpdateOrbArea();
        UpdateOrbSpeed();
        yield return new WaitForSeconds(3f);
        waterOrb.animator.SetBool("WaterEvolve", true);
        natureOrb.animator.SetBool("NatureEvolve", true);
        fireOrb.animator.SetBool("FireEvolve", true);
    }*/
    private void UpdatePlayerSpeed()
    {
        playerStats.speed.Value += 0.3f;
    }
    private void UpdateDropChance()
    {
        DropItem.dropChance += 1f; 
    }
    private void OnContinueButtonClick()
    {
        skillUpgradePanel.SetActive(false);
        Time.timeScale = 1f;
    }
    private void UpdateOrbSize(string element)
    {
        
        if(element=="Fire")
        {
            GameManager.Instance.fireCircleSize += 0.15f;
            CalculateOrbSize(element, GameManager.Instance.fireCircleSize);
        }
        else if(element =="Nature")
        {
            GameManager.Instance.natureCircleSize += 0.15f;
            CalculateOrbSize(element, GameManager.Instance.natureCircleSize);
        }
        else if(element =="Water")
        {
            GameManager.Instance.waterCircleSize += 0.15f;
            CalculateOrbSize(element, GameManager.Instance.waterCircleSize);
        }
        
    }
    private void CalculateOrbSize(string element,float circleSize)
    {
        elementTransform = player.transform.Find(element);
        
        if (elementTransform != null)
        {
            // Fire GameObject'inin boyutunu büyüt
            elementTransform.localScale = new Vector3(circleSize, circleSize, circleSize); // Ölçeði 2 katýna çýkar

            // Collider'ý bul ve boyutunu ayarla
            BoxCollider elementCollider = elementTransform.GetComponent<BoxCollider>();
            if (elementCollider != null)
            {
                elementCollider.size = new Vector3(circleSize, circleSize, circleSize); // Collider boyutunu ayarla
            }

            //Debug.Log("Fire Transform: " + elementTransform.position);
        }
    }
    private void UpdateOrbArea()
    {
        GameManager.Instance.orbArea += orbAreaValue;
        CalculateOrbArea("Fire", orbAreaValue);
        CalculateOrbArea("Nature", orbAreaValue);
        CalculateOrbArea("Water", orbAreaValue);
    }
    private void CalculateOrbArea(string element,float value)
    {
        elementTransform = player.transform.Find(element);
        Vector3 direction = (elementTransform.position - rotationCenterTransform.transform.position).normalized;
        elementTransform.transform.position += direction * value;

    }
    private void UpdateAll()
    {
        //Debug.Log("fire"+ fireCircleSize+"water"+waterCircleSize+"nature"+natureCircleSize);
        CalculateOrbSize("Fire", GameManager.Instance.fireCircleSize);
        CalculateOrbSize("Nature", GameManager.Instance.natureCircleSize);
        CalculateOrbSize("Water", GameManager.Instance.waterCircleSize);
        CalculateOrbArea("Fire", GameManager.Instance.orbArea);
        CalculateOrbArea("Nature", GameManager.Instance.orbArea);
        CalculateOrbArea("Water", GameManager.Instance.orbArea);
        ButtonInteractable(fireButton, GameManager.Instance.fireButtonEnabled);
        ButtonInteractable(natureButton, GameManager.Instance.natureButtonEnabled);
        ButtonInteractable(waterButton, GameManager.Instance.waterButtonEnabled);
        ButtonInteractable(orbAreaButton, GameManager.Instance.orbAreaButtonEnabled);
        ButtonInteractable(orbSpeedButton, GameManager.Instance.orbSpeedButtonEnabled);
        ButtonInteractable(fireEvolveButton, GameManager.Instance.fireEvolveButtonEnabled);
        ButtonInteractable(natureEvolveButton, GameManager.Instance.natureEvolveButtonEnabled);
        ButtonInteractable(waterEvolveButton, GameManager.Instance.waterEvolveButtonEnabled);
        UpdateImageUI(fireProgressImage, fireSprites, GameManager.Instance.fireImageCount);
        UpdateImageUI(natureProgressImage, natureSprites, GameManager.Instance.natureImageCount);
        UpdateImageUI(waterProgressImage, waterSprites, GameManager.Instance.waterImageCount);
        UpdateImageUI(orbAreaProgressImage, orbAreaSprites, GameManager.Instance.orbAreaImageCount);
        UpdateImageUI(orbSpeedProgressImage, orbSpeedSprites, GameManager.Instance.orbSpeedImageCount);
        UpdateImageUI(playerSpeedProgressImage, playerSpeedSprites, GameManager.Instance.playerSpeedImageCount);
        UpdateImageUI(dropChanceProgressImage, dropChanceSprites, GameManager.Instance.dropChanceImageCount);
        fireOrb.animator.SetBool("FireEvolve", GameManager.Instance.fireEvolve);
        natureOrb.animator.SetBool("NatureEvolve", GameManager.Instance.natureEvolve);
        waterOrb.animator.SetBool("WaterEvolve", GameManager.Instance.waterEvolve);

    }

    private void UpdateOrbSpeed()
    {
        RotateAroundCharacter.rotationSpeed += 50f;
    }
    private void UpdateImageUI(Image progressImage, Sprite[] progressSprite,int value)
    {
        progressImage.sprite = progressSprite[(value)];
    }

    private void UpdateImage(Image progressImage, Sprite[] progressSprite,string element)
    {
        if (element == "Fire")
        {
            GameManager.Instance.fireImageCount++;
            if (GameManager.Instance.fireImageCount == 6) 
            {
                GameManager.Instance.fireButtonEnabled = false;
                ButtonInteractable(fireButton, GameManager.Instance.fireButtonEnabled);
                GameManager.Instance.fireEvolveButtonEnabled = true;
                fireEvolveButton.interactable = true;
             
            }
            progressImage.sprite = progressSprite[(GameManager.Instance.fireImageCount)];
        }
        else if (element == "Nature")
        {
            GameManager.Instance.natureImageCount++;
            if (GameManager.Instance.natureImageCount == 6)
            {
                GameManager.Instance.natureButtonEnabled = false;
                ButtonInteractable(natureButton, GameManager.Instance.natureButtonEnabled);
                GameManager.Instance.natureEvolveButtonEnabled = true;
                natureEvolveButton.interactable = true;
            }
            progressImage.sprite = progressSprite[(GameManager.Instance.natureImageCount)];
        }
        else if (element == "Water")
        {
            GameManager.Instance.waterImageCount++;
            if (GameManager.Instance.waterImageCount == 6)
            {
                GameManager.Instance.waterButtonEnabled = false;
                ButtonInteractable(waterButton, GameManager.Instance.waterButtonEnabled);
                GameManager.Instance.waterEvolveButtonEnabled =true;
                waterEvolveButton.interactable = true;
            }
            progressImage.sprite = progressSprite[(GameManager.Instance.waterImageCount)];
        }
        else if (element == "OrbArea")
        {
            GameManager.Instance.orbAreaImageCount++;
            if (GameManager.Instance.orbAreaImageCount == 6)
            {
                GameManager.Instance.orbAreaButtonEnabled = false;
                ButtonInteractable(orbAreaButton, GameManager.Instance.orbAreaButtonEnabled);
                
            }
            progressImage.sprite = progressSprite[(GameManager.Instance.orbAreaImageCount)];
        }
        else if (element == "OrbSpeed")
        {
            GameManager.Instance.orbSpeedImageCount++;
            if (GameManager.Instance.orbSpeedImageCount == 6)
            {
                GameManager.Instance.orbSpeedButtonEnabled = false;
                ButtonInteractable(orbSpeedButton, GameManager.Instance.orbSpeedButtonEnabled);
                
            }
            progressImage.sprite = progressSprite[(GameManager.Instance.orbSpeedImageCount)];
        }
        else if (element == "PlayerSpeed")
        {
            GameManager.Instance.playerSpeedImageCount++;
            if (GameManager.Instance.playerSpeedImageCount == 6)
            {
                GameManager.Instance.playerSpeedButtonEnabled = false;
                ButtonInteractable(playerSpeedButton, GameManager.Instance.playerSpeedButtonEnabled);

            }
            progressImage.sprite = progressSprite[(GameManager.Instance.playerSpeedImageCount)];
        }
        else if (element == "DropChance")
        {
            GameManager.Instance.dropChanceImageCount++;
            if (GameManager.Instance.dropChanceImageCount == 6)
            {
                GameManager.Instance.dropChanceButtonEnabled = false;
                ButtonInteractable(dropChanceButton, GameManager.Instance.dropChanceButtonEnabled);

            }
            progressImage.sprite = progressSprite[(GameManager.Instance.dropChanceImageCount)];
        }

    }

    /*private void ButtonDisable(Button button)
    {
        button.enabled = false;
        button.interactable = false;
    }

    private void ButtonEnabledUpdate(Button button,bool enabled)
    {
        button.enabled = enabled;
        button.interactable = enabled;
    }*/


}
