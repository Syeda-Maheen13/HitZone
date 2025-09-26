using UnityEngine;

public class OpponentManager : MonoBehaviour
{
    public GameObject[] opponentCharacters;

    void Start()
    {
        if (opponentCharacters.Length == 0)
        {
            Debug.LogError("No opponent assigned to the OpponentManager!");
            return;
        }

        // Get already selected opponent from PlayerPrefs (no random here)
        int opponentIndex = PlayerPrefs.GetInt("SelectedOpponentIndex", 0);

        // Activate only the selected opponent
        for (int i = 0; i < opponentCharacters.Length; i++)
        {
            opponentCharacters[i].SetActive(i == opponentIndex);
        }
    }
}
