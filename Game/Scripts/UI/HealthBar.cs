using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthBar : MonoBehaviour
{
    public Slider healthBarSlider;          // Health slider
    public Image characterImage;            // Character portrait
    public TextMeshProUGUI characterName;   // Character name

    public void GiveFullHealth(float health)
    {
        healthBarSlider.maxValue = health;
        healthBarSlider.value = health;
    }

    public void SetHealth(float health)
    {
        healthBarSlider.value = health;
    }

    public void SetCharacterData(string characterNameKey)
    {
        // Load Sprite from Resources/Characters/
        Sprite loadedSprite = Resources.Load<Sprite>("Characters/" + characterNameKey);

        if (loadedSprite != null)
            characterImage.sprite = loadedSprite;

        if (characterName != null)
            characterName.text = characterNameKey.ToUpper();  // Display name
    }
}
