using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class ResultUIManager : MonoBehaviour
{
    public GameObject resultPanel;

    public Text resultTitleText;       // YOU WIN or GAME OVER
    public Image[] stars;              // Show only on win

    public Button nextButton;          // Only on win
    public Button retryButton;         // Only on loss
    public Button mainMenuButton_Win;  // Only on win
    public Button mainMenuButton_Loss; // Only on loss

    private int nextStageIndex;        // index in allStages array (0-based)

    public void ShowResult(float score, bool didPlayerWin)
    {
        resultPanel.SetActive(true);
        Time.timeScale = 0f;

        if (didPlayerWin)
        {
            resultTitleText.text = "YOU WIN!";
            UpdateStars(score);

            // ⭐⭐ Save Score ⭐⭐
            string currentScene = SceneManager.GetActiveScene().name;
            if (currentScene == "Map1") PlayerPrefs.SetInt("Level1Score", Mathf.RoundToInt(score));
            if (currentScene == "Map2") PlayerPrefs.SetInt("Level2Score", Mathf.RoundToInt(score));
            if (currentScene == "Map3") PlayerPrefs.SetInt("Level3Score", Mathf.RoundToInt(score));
            PlayerPrefs.Save();

            nextButton.gameObject.SetActive(true);
            mainMenuButton_Win.gameObject.SetActive(true);
            retryButton.gameObject.SetActive(false);
            mainMenuButton_Loss.gameObject.SetActive(false);

            UnlockNextStage();

            mainMenuButton_Win.onClick.RemoveAllListeners();
            mainMenuButton_Win.onClick.AddListener(() =>
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene("1_MainMenu");
            });
        }
        else
        {
            resultTitleText.text = "GAME OVER";
            HideStars();

            nextButton.gameObject.SetActive(false);
            retryButton.gameObject.SetActive(true);
            mainMenuButton_Loss.gameObject.SetActive(true);
            mainMenuButton_Win.gameObject.SetActive(false);

            retryButton.onClick.RemoveAllListeners();
            retryButton.onClick.AddListener(() =>
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            });

            mainMenuButton_Loss.onClick.RemoveAllListeners();
            mainMenuButton_Loss.onClick.AddListener(() =>
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene("1_MainMenu");
            });
        }
    }

    void UpdateStars(float score)
    {
        int starCount = (score >= 80) ? 3 : (score >= 40 ? 2 : 1);
        for (int i = 0; i < stars.Length; i++)
            stars[i].enabled = i < starCount;
    }

    void HideStars()
    {
        foreach (Image star in stars)
            star.enabled = false;
    }

    void UnlockNextStage()
    {
        string currentScene = SceneManager.GetActiveScene().name;

        // ⚠️ Make sure these names match your actual level scene names
        string[] allStages = new string[] { "Map1", "Map2", "Map3" };

        for (int i = 0; i < allStages.Length; i++)
        {
            if (allStages[i] == currentScene)
            {
                // 🟢 Last Stage check
                if (i + 1 >= allStages.Length)
                {
                    // Last stage — no next, no main menu button
                    nextButton.gameObject.SetActive(false);
                    mainMenuButton_Win.gameObject.SetActive(false);
                    mainMenuButton_Loss.gameObject.SetActive(false);

                    // Auto load WinScene after 2 sec
                    StartCoroutine(LoadFinalWinScene());

                    return;
                }

                // Figure out "next stage"
                nextStageIndex = i + 1;
                string nextStageSceneName = allStages[nextStageIndex];

                // ✅ Unlock the next stage
                PlayerPrefs.SetInt("Stage" + nextStageIndex + "Cleared", 1);

                // ✅ Story dialogue stage index
                int nextStageNumberForDialogue = nextStageIndex + 1;
                PlayerPrefs.SetInt("SelectedStageIndex", nextStageNumberForDialogue);

                // ✅ Store actual stage name
                PlayerPrefs.SetString("2_StageSelection", nextStageSceneName);

                // 🔥 Character unlock rules
                int charA = -1, charB = -1;
                if (currentScene == "Map1") { charA = 2; charB = 3; }
                if (currentScene == "Map2") { charA = 4; charB = 5; }

                if (charA != -1 && charB != -1)
                {
                    int unlockShown = PlayerPrefs.GetInt("UnlockShown_" + currentScene, 0);

                    if (unlockShown == 0)
                    {
                        // Mark unlocked
                        PlayerPrefs.SetInt("Character" + charA + "Unlocked", 1);
                        PlayerPrefs.SetInt("Character" + charB + "Unlocked", 1);

                        // Pass data to unlock scene
                        PlayerPrefs.SetInt("LastUnlockedCharA", charA);
                        PlayerPrefs.SetInt("LastUnlockedCharB", charB);

                        // Next after unlock = TextEditor scene
                        PlayerPrefs.SetString("NextStageToLoad", "4_TextEditorScene");
                        PlayerPrefs.Save();

                        nextButton.onClick.RemoveAllListeners();
                        nextButton.onClick.AddListener(() =>
                        {
                            Time.timeScale = 1f;
                            PlayerPrefs.SetInt("UnlockShown_" + currentScene, 1);
                            PlayerPrefs.Save();
                            SceneManager.LoadScene("6_CharacterUnlockScene");
                        });
                    }
                    else
                    {
                        nextButton.onClick.RemoveAllListeners();
                        nextButton.onClick.AddListener(() =>
                        {
                            Time.timeScale = 1f;
                            SceneManager.LoadScene("4_TextEditorScene");
                        });
                    }
                }
                else
                {
                    nextButton.onClick.RemoveAllListeners();
                    nextButton.onClick.AddListener(() =>
                    {
                        Time.timeScale = 1f;
                        SceneManager.LoadScene("4_TextEditorScene");
                    });
                }

                return;
            }
        }

        // If current scene not found
        nextButton.gameObject.SetActive(false);
    }

    IEnumerator LoadFinalWinScene()
    {
        yield return new WaitForSecondsRealtime(2f); // wait 2 sec
        Time.timeScale = 1f;
        SceneManager.LoadScene("WinScene"); // 🟢 replace with your final win scene name
    }
}
