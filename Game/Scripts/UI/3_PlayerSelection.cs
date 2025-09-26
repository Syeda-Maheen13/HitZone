using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerSelection : MonoBehaviour
{
    public GameObject[] characterCards;      // Character buttons/images
    public GameObject[] lockOverlays;        // 🔒 Padlock overlays (assign in Inspector)

    private int selectedCharacterIndex = -1;

    void Start()
    {
        SetupCharacterLocks();
        AssignCardClickHandlers();
        HighlightSelectedCard();
    }

    void SetupCharacterLocks()
    {
        for (int i = 0; i < characterCards.Length; i++)
        {
            Button btn = characterCards[i].GetComponent<Button>();

            // ✅ Default: first 2 unlocked
            bool isUnlocked = PlayerPrefs.GetInt("Character" + i + "Unlocked", (i < 2 ? 1 : 0)) == 1;

            btn.interactable = isUnlocked;

            // 🔒 Show/Hide padlock image
            if (lockOverlays != null && i < lockOverlays.Length && lockOverlays[i] != null)
            {
                lockOverlays[i].SetActive(!isUnlocked); // Locked → show padlock
            }
        }
    }

    void AssignCardClickHandlers()
    {
        for (int i = 0; i < characterCards.Length; i++)
        {
            int index = i;
            Button btn = characterCards[i].GetComponent<Button>();
            if (btn != null)
            {
                btn.onClick.AddListener(() => OnCardClicked(index));
            }
        }
    }

    void OnCardClicked(int index)
    {
        selectedCharacterIndex = index;
        HighlightSelectedCard();
    }

    void HighlightSelectedCard()
    {
        for (int i = 0; i < characterCards.Length; i++)
        {
            Image img = characterCards[i].GetComponent<Image>();
            if (img != null)
            {
                bool isUnlocked = PlayerPrefs.GetInt("Character" + i + "Unlocked", (i < 2 ? 1 : 0)) == 1;
                img.color = (i == selectedCharacterIndex && isUnlocked) ? Color.gray : Color.white;
            }
        }
    }

    public void OnYesButtonClick()
    {
        if (selectedCharacterIndex == -1)
        {
            Debug.LogWarning("⚠️ No character selected!");
            return;
        }

        // ❌ Prevent selecting locked characters
        if (PlayerPrefs.GetInt("Character" + selectedCharacterIndex + "Unlocked", (selectedCharacterIndex < 2 ? 1 : 0)) == 0)
        {
            Debug.LogWarning("⚠️ This character is locked!");
            return;
        }

        PlayerPrefs.SetInt("SelectedCharacterIndex", selectedCharacterIndex);
        PlayerPrefs.Save();

        Debug.Log("✅ Selected Character: " + selectedCharacterIndex);

        SceneManager.LoadScene("4_TextEditorScene");
    }
}
