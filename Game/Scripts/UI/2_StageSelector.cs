using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class StageSelector : MonoBehaviour
{
    public Button[] stageButtons;         // Buttons for each stage
    public bool[] stageUnlocked;          // true = unlocked, false = locked
    public string[] stageSceneNames;      // Exact scene names to load
    public GameObject[] padlockImages;    // Padlock images to show/hide

    [Header("UI Controls")]
    public Button backButton;             // ✅ Back button reference

    void Start()
    {
        UpdateStageButtons();

        // ✅ Back button listener
        if (backButton != null)
            backButton.onClick.AddListener(GoBackToMainMenu);
    }

    void UpdateStageButtons()
    {
        for (int i = 0; i < stageButtons.Length; i++)
        {
            int index = i;

            // 🔹 Simple Unlock Logic
            if (i == 0)
                stageUnlocked[i] = true; // First stage always unlocked
            else
                stageUnlocked[i] = PlayerPrefs.GetInt("Stage" + i + "Cleared", 0) == 1;

            bool isUnlocked = stageUnlocked[i];
            stageButtons[i].interactable = isUnlocked;

            // Update button text
            Text buttonText = stageButtons[i].GetComponentInChildren<Text>();
            buttonText.text = isUnlocked ? "SELECT" : "LOCKED";

            // Show/Hide padlock
            if (padlockImages.Length > i && padlockImages[i] != null)
                padlockImages[i].SetActive(!isUnlocked);

            // Clear old listeners
            stageButtons[i].onClick.RemoveAllListeners();

            // Assign click listener only if unlocked
            if (isUnlocked)
                stageButtons[i].onClick.AddListener(() => LoadStage(index));
        }
    }

    public void LoadStage(int index)
    {
        PlayerPrefs.SetString("2_StageSelection", stageSceneNames[index]);

        // ✅ Stage index bhi save karo
        PlayerPrefs.SetInt("SelectedStageIndex", index + 1);
        // +1 because tumhare switch-case 1,2,3 par hai
        PlayerPrefs.Save();

        SceneManager.LoadScene("3_CharacterSelection");
    }


    // ✅ Back Button Function
    public void GoBackToMainMenu()
    {
        SceneManager.LoadScene("1_MainMenu"); // Apni main menu scene ka naam yahan daalna
    }



    //testing mood
    //void UpdateStageButtons()
    //{
    //    bool testingMode = true;

    //    for (int i = 0; i < stageButtons.Length; i++)
    //    {
    //        int index = i;
    //        if (testingMode)
    //        {
    //            stageUnlocked[i] = true;
    //        }
    //        else
    //        {
    //            if (i == 0)
    //                stageUnlocked[i] = true;
    //            else
    //                stageUnlocked[i] = PlayerPrefs.GetInt("Stage" + i + "Cleared", 0) == 1;
    //        }

    //        bool isUnlocked = stageUnlocked[i];
    //        stageButtons[i].interactable = isUnlocked;

    //        Text buttonText = stageButtons[i].GetComponentInChildren<Text>();
    //        buttonText.text = isUnlocked ? "SELECT" : "LOCKED";

    //        if (padlockImages.Length > i && padlockImages[i] != null)
    //            padlockImages[i].SetActive(!isUnlocked);

    //        stageButtons[i].onClick.RemoveAllListeners();

    //        if (isUnlocked)
    //            stageButtons[i].onClick.AddListener(() => LoadStage(index));
    //    }
    //}
}
