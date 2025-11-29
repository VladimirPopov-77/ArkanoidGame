using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MenuActions : MonoBehaviour
{
    [HideInInspector] public static Material CurrentPlatformMaterial;

    [SerializeField] private TMP_Text pointsText;
    [SerializeField] private TMP_Text priceText;
    [SerializeField] private TMP_Text purchaseButtonText;
    [SerializeField] private SpriteRenderer platformSpriteRenderer;
    [SerializeField] private CustomPlatform[] customPlatforms;

    private int points;
    private int currentTextureID;

    private void Awake()
    {
        points = PlayerPrefs.GetInt("Points", 0);
        pointsText.text = points.ToString();
        CurrentPlatformMaterial = platformSpriteRenderer.material;
    }

    public void SwitchTexture(bool isUpper)
    {
        if (isUpper)
            currentTextureID = currentTextureID + 1 == customPlatforms.Length ?
                                                                            0 : currentTextureID + 1;
        else
            currentTextureID = currentTextureID - 1 == -1 ? 
                                                    customPlatforms.Length - 1 : currentTextureID - 1;

        purchaseButtonText.text = customPlatforms[currentTextureID].IsBought ? 
                                                                    "Выбрать" : "Купить";

        platformSpriteRenderer.material = customPlatforms[currentTextureID].Material;
        priceText.text = customPlatforms[currentTextureID].Price.ToString();
    }

    public void BuyOrChooseTexture()
    {
        if(customPlatforms[currentTextureID].IsBought)
            CurrentPlatformMaterial = customPlatforms[currentTextureID].Material;
        else if(points >= customPlatforms[currentTextureID].Price)
        {
            points -= customPlatforms[currentTextureID].Price;
            PlayerPrefs.SetInt("Points", points);
            PlayerPrefs.SetInt(customPlatforms[currentTextureID].Material.name, 1);
            PlayerPrefs.Save();
            purchaseButtonText.text = "Выбрать";
            pointsText.text = points.ToString();
            CurrentPlatformMaterial = customPlatforms[currentTextureID].Material;
        }
    }

    [Serializable]
    private class CustomPlatform
    {
        public int Price;
        public Material Material;
        public bool IsBought => PlayerPrefs.GetInt(Material.name, 0) == 1;
    }
}
