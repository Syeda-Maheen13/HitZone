using UnityEngine;
using UnityEngine.UI;

public class CharacterUI : MonoBehaviour
{
    public CharacterData[] playerCharacters;    // Only player characters
    public CharacterData[] opponentCharacters;  // Only opponent characters

    public Image playerImage;
    public Text playerName;

    public Image opponentImage;
    public Text opponentName;

    void Start()
    {
        int playerIndex = PlayerPrefs.GetInt("SelectedCharacterIndex", 0);
        int opponentIndex = PlayerPrefs.GetInt("SelectedOpponentIndex", 0);

        // Load player data from playerCharacters[]
        if (playerIndex >= 0 && playerIndex < playerCharacters.Length)
        {
            CharacterData player = playerCharacters[playerIndex];
            playerImage.sprite = player.characterImage;
            playerName.text = player.characterName;
        }

        // Load opponent data from opponentCharacters[]
        if (opponentIndex >= 0 && opponentIndex < opponentCharacters.Length)
        {
            CharacterData opponent = opponentCharacters[opponentIndex];
            opponentImage.sprite = opponent.characterImage;
            opponentName.text = opponent.characterName;
        }
    }
}
