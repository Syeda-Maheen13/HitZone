using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class CharacterUnlockSceneManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject leftCard;
    public Image leftPortrait;
    public Text leftNameText;
    public Image leftLockImage;

    public GameObject rightCard;
    public Image rightPortrait;
    public Text rightNameText;
    public Image rightLockImage;

    public Text headerText;
    public Button skipButton;

    [Header("Character Data")]
    public CharacterData[] allCharacters;

    private int charA, charB;

    void Start()
    {
        charA = PlayerPrefs.GetInt("LastUnlockedCharA", -1);
        charB = PlayerPrefs.GetInt("LastUnlockedCharB", -1);

        if (charA == -1 || charB == -1)
        {
            Debug.LogWarning("⚠️ No unlock info found, fallback to StageSelect");
            SceneManager.LoadScene("StageSelect");
            return;
        }

        headerText.text = "Character Unlock";

        // Fill cards
        leftPortrait.sprite = allCharacters[charA].characterFullBody;
        leftNameText.text = allCharacters[charA].characterName;

        rightPortrait.sprite = allCharacters[charB].characterFullBody;
        rightNameText.text = allCharacters[charB].characterName;

        // Mark as unlocked (persist)
        PlayerPrefs.SetInt("Character" + charA + "Unlocked", 1);
        PlayerPrefs.SetInt("Character" + charB + "Unlocked", 1);
        PlayerPrefs.Save();

        // Animations
        FadeInCard(leftCard, 0f, () => { FadeOutLock(leftLockImage, 0f); });
        FadeInCard(rightCard, 0.5f, () => { FadeOutLock(rightLockImage, 0f); });

        AddCardSelection();

        // Skip → go to next stage in flow (TextEditorScene)
        skipButton.onClick.RemoveAllListeners();
        skipButton.onClick.AddListener(() =>
        {
            string nextStage = PlayerPrefs.GetString("NextStageToLoad", "4_TextEditorScene");
            Debug.Log("⏭️ Skipped unlock selection. Loading " + nextStage);
            SceneManager.LoadScene(nextStage);
        });
    }

    void FadeInCard(GameObject card, float delay, System.Action onComplete)
    {
        CanvasGroup cg = card.GetComponent<CanvasGroup>();
        if (cg == null) cg = card.AddComponent<CanvasGroup>();

        cg.alpha = 0f;
        card.transform.localScale = Vector3.one * 0.9f;

        LeanTween.alphaCanvas(cg, 1f, 1f)
            .setDelay(delay)
            .setEase(LeanTweenType.easeInOutQuad);

        LeanTween.scale(card, Vector3.one, 1f)
            .setDelay(delay)
            .setEase(LeanTweenType.easeOutBack)
            .setOnComplete(() => onComplete?.Invoke());
    }

    void FadeOutLock(Image lockImg, float delay)
    {
        if (lockImg == null) return;

        lockImg.gameObject.SetActive(true);
        lockImg.color = new Color(1, 1, 1, 1);

        LeanTween.alpha(lockImg.rectTransform, 0f, 1.2f)
            .setDelay(delay)
            .setOnComplete(() => lockImg.gameObject.SetActive(false));
    }

    void AddCardSelection()
    {
        Button leftBtn = leftCard.GetComponent<Button>();
        if (leftBtn != null)
        {
            leftBtn.onClick.RemoveAllListeners();
            leftBtn.onClick.AddListener(() => SelectCharacterAndProceed(charA, leftPortrait));
        }

        Button rightBtn = rightCard.GetComponent<Button>();
        if (rightBtn != null)
        {
            rightBtn.onClick.RemoveAllListeners();
            rightBtn.onClick.AddListener(() => SelectCharacterAndProceed(charB, rightPortrait));
        }
    }

    void SelectCharacterAndProceed(int index, Image portrait)
    {
        // Save selected character
        PlayerPrefs.SetInt("SelectedCharacterIndex", index);
        PlayerPrefs.Save();

        Debug.Log("✅ Selected from unlock screen: " + allCharacters[index].characterName);

        // Tiny feedback
        if (portrait != null)
        {
            portrait.color = Color.gray;
            LeanTween.scale(portrait.rectTransform, Vector3.one * 1.1f, 0.2f).setEasePunch();
        }

        // Continue flow → 4_TextEditorScene
        string nextStage = PlayerPrefs.GetString("NextStageToLoad", "4_TextEditorScene");
        SceneManager.LoadScene(nextStage);
    }
}
