using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement; // <-- Restart ke liye zaroori

public class WinSceneManager : MonoBehaviour
{
    [Header("Level Score Texts")]
    public TMP_Text level1Text;
    public TMP_Text level2Text;
    public TMP_Text level3Text;

    [Header("Percentage Text")]
    public TMP_Text percentageText; // Percentage UI text

    [Header("Stars")]
    public GameObject star1;
    public GameObject star2;
    public GameObject star3;

    [Header("Trophy")]
    public GameObject trophy;

    void Start()
    {
        // Hide all stars at start
        star1.SetActive(false);
        star2.SetActive(false);
        star3.SetActive(false);
        trophy.SetActive(false);

        // Get scores from PlayerPrefs
        int level1 = PlayerPrefs.GetInt("Level1Score", 0);
        int level2 = PlayerPrefs.GetInt("Level2Score", 0);
        int level3 = PlayerPrefs.GetInt("Level3Score", 0);

        // ✅ Sirf score number likho, koi "Level 1:" text nahi
        level1Text.text = level1.ToString();
        level2Text.text = level2.ToString();
        level3Text.text = level3.ToString();

        // Calculate percentage
        int total = level1 + level2 + level3;
        int maxPossible = 300; // 100 per level
        float percentage = (total / (float)maxPossible) * 100f;

        // Show percentage text
        percentageText.text = Mathf.RoundToInt(percentage) + "%";

        // Always show trophy with LeanTween pop animation
        ShowWithAnimation(trophy, 0f);

        // Stars logic with LeanTween animation
        if (percentage >= 30f && percentage < 55f)
        {
            ShowWithAnimation(star1, 0.5f);
        }
        else if (percentage >= 55f && percentage < 80f)
        {
            ShowWithAnimation(star1, 0.5f);
            ShowWithAnimation(star2, 1f);
        }
        else if (percentage >= 80f)
        {
            ShowWithAnimation(star1, 0.5f);
            ShowWithAnimation(star2, 1f);
            ShowWithAnimation(star3, 1.5f);
        }
    }

    void ShowWithAnimation(GameObject obj, float delay)
    {
        obj.SetActive(true);
        obj.transform.localScale = Vector3.zero;
        LeanTween.scale(obj, Vector3.one, 0.6f)
            .setEaseOutBack()
            .setDelay(delay);
    }

    // ✅ Restart Button function
    public void RestartGame()
    {
        // Optional: Clear scores if you want a fresh start
        // PlayerPrefs.DeleteAll();

        SceneManager.LoadScene("1_MainMenu");
    }
}
