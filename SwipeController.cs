using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SwipeController : MonoBehaviour
{
    [Header("Swipe Settings")]
    [SerializeField] int maxPage;
    [SerializeField] Vector3 pageStep;
    [SerializeField] RectTransform levelPagesRect;
    [SerializeField] float tweenTime;
    [SerializeField] LeanTweenType tweenType;

    [Header("Navigation Buttons")]
    [SerializeField] GameObject leftButton;   // Assign Left Button GameObject
    [SerializeField] GameObject rightButton;  // Assign Right Button GameObject

    [Header("Character Selection")]
    [SerializeField] GameObject[] characterCards; // Player buttons

    private int currentPage;
    private Vector3 targetPos;
    private int selectedCharacterIndex = 0; // default first character

    private void Awake()
    {
        currentPage = 1;
        targetPos = levelPagesRect.localPosition;

        AssignCardClickHandlers();
        UpdateButtonVisibility();
    }

    // ✅ Next Page
    public void Next()
    {
        if (currentPage < maxPage)
        {
            currentPage++;
            targetPos += pageStep;
            MovePage();
            UpdateButtonVisibility();
        }
    }

    // ✅ Previous Page
    public void Previous()
    {
        if (currentPage > 1)
        {
            currentPage--;
            targetPos -= pageStep;
            MovePage();
            UpdateButtonVisibility();
        }
    }

    private void MovePage()
    {
        levelPagesRect.LeanMoveLocal(targetPos, tweenTime).setEase(tweenType);
    }

    // ✅ Show/Hide navigation buttons based on page
    private void UpdateButtonVisibility()
    {
        if (leftButton != null)
            leftButton.SetActive(currentPage > 1);

        if (rightButton != null)
            rightButton.SetActive(currentPage < maxPage);
    }

    // ✅ Click Handling
    private void AssignCardClickHandlers()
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

    private void OnCardClicked(int index)
    {
        selectedCharacterIndex = index;
        Debug.Log($"Selected Character: {index}");

        PlayerPrefs.SetInt("SelectedCharacterIndex", selectedCharacterIndex);
        PlayerPrefs.Save();

        // Load next scene
        SceneManager.LoadScene("4_TextEditorScene");
    }
}
