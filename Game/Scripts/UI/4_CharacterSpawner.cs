using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class CharacterSpawner : MonoBehaviour
{
    public GameObject playerCharacters;
    private GameObject[] allCharacters;
    private int currentIndex = 0;
    private int currentOpponentIndex = 1;

   
    void Start()
    {
        allCharacters = new GameObject[playerCharacters.transform.childCount];

        for (int i = 0; i < playerCharacters.transform.childCount; i++)
        {
            allCharacters[i] = playerCharacters.transform.GetChild(i).gameObject;
            allCharacters[i].SetActive(false);
        }

        if (PlayerPrefs.HasKey("SelectedCharacterIndex"))
        {
            currentIndex = PlayerPrefs.GetInt("SelectedCharacterIndex");
        }

        // Load opponent index if exists
        if (PlayerPrefs.HasKey("SelectedOpponentIndex"))
        {
            currentOpponentIndex = PlayerPrefs.GetInt("SelectedOpponentIndex");
        }
        Debug.Log("Spawning character index: " + currentIndex);

        ShowCurrentCharacter();
    }

    void ShowCurrentCharacter()
    {
        foreach (GameObject character in allCharacters)
        {
            character.SetActive(false);
        }
        allCharacters[currentIndex].SetActive(true);

    }




}