using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class MissionDialogue : MonoBehaviour
{
    [Header("Player Dialogue UI")]
    public GameObject playerDialogueBox;
    public Text playerStoryText;

    [Header("Opponent Dialogue UI")]
    public GameObject opponentDialogueBox;
    public Text opponentStoryText;

    [Header("Characters (Static Images)")]
    public Image playerImage;   // Always visible
    public Image opponentImage; // Always visible

    [Header("Character Data")]
    public CharacterData[] playerCharacters;   // Player list
    public CharacterData[] opponentCharacters; // AI list

    [Header("Stage-wise Story Lines")]
    [TextArea(3, 10)] public string[] stage1Story;
    public bool[] stage1Speakers;

    [TextArea(3, 10)] public string[] stage2Story;
    public bool[] stage2Speakers;

    [TextArea(3, 10)] public string[] stage3Story;
    public bool[] stage3Speakers;

    // Runtime story
    private string[] storyLines;
    private bool[] isPlayerSpeaker;

    private int currentLine = 0;
    private bool isTyping = false;
    private string fullText = "";

    public float typeSpeed = 0.03f;
    public float nextLineDelay = 1.0f;

    [Header("UI Controls")]
    public Button skipButton; // ✅ Skip button reference

    void Start()
    {
        // Dialogue boxes hidden initially
        InitBox(playerDialogueBox);
        InitBox(opponentDialogueBox);

        // Reset texts
        playerStoryText.text = "";
        opponentStoryText.text = "";

        // ✅ Load selected player
        int playerIndex = PlayerPrefs.GetInt("SelectedCharacterIndex", 0);

        // ✅ Select opponent here
        int opponentIndex = playerIndex;
        while (opponentIndex == playerIndex && opponentCharacters.Length > 1)
        {
            opponentIndex = Random.Range(0, opponentCharacters.Length);
        }

        // ✅ Save opponent index globally
        PlayerPrefs.SetInt("SelectedOpponentIndex", opponentIndex);
        PlayerPrefs.Save();

        // ✅ Get CharacterData
        CharacterData playerData = playerCharacters[playerIndex];
        CharacterData opponentData = opponentCharacters[opponentIndex];

        // ✅ Set their portraits
        playerImage.sprite = playerData.characterPortrait;
        opponentImage.sprite = opponentData.characterPortrait;

        // ✅ Load Stage-specific story
        int stageIndex = PlayerPrefs.GetInt("SelectedStageIndex", 1); // default stage 1
        LoadStageStory(stageIndex);

        // ✅ Skip Button listener
        if (skipButton != null)
            skipButton.onClick.AddListener(SkipDialogue);

        ShowNextLine();
    }

    void LoadStageStory(int stageIndex)
    {
        switch (stageIndex)
        {
            case 1:
                storyLines = stage1Story;
                isPlayerSpeaker = stage1Speakers;
                break;
            case 2:
                storyLines = stage2Story;
                isPlayerSpeaker = stage2Speakers;
                break;
            case 3:
                storyLines = stage3Story;
                isPlayerSpeaker = stage3Speakers;
                break;
            default:
                storyLines = stage1Story; // fallback
                isPlayerSpeaker = stage1Speakers;
                break;
        }
    }

    void InitBox(GameObject box)
    {
        CanvasGroup cg = box.GetComponent<CanvasGroup>();
        if (cg == null) cg = box.AddComponent<CanvasGroup>();
        cg.alpha = 0f;
    }

    void ShowNextLine()
    {
        if (isTyping) return;

        if (currentLine < storyLines.Length)
        {
            fullText = storyLines[currentLine];
            bool playerSpeaking = isPlayerSpeaker[currentLine];

            if (playerSpeaking)
            {
                playerStoryText.text = "";
                StartCoroutine(TypeLine(fullText, playerStoryText, playerDialogueBox));
            }
            else
            {
                opponentStoryText.text = "";
                StartCoroutine(TypeLine(fullText, opponentStoryText, opponentDialogueBox));
            }

            currentLine++;
        }
        else
        {
            LoadVsScene();
        }
    }

    IEnumerator TypeLine(string line, Text targetText, GameObject dialogueBox)
    {
        isTyping = true;

        // Fade in dialogue box
        yield return StartCoroutine(FadeBox(dialogueBox, 0f, 1f));

        // Typewriter effect
        foreach (char c in line)
        {
            targetText.text += c;
            yield return new WaitForSeconds(typeSpeed);
        }

        // Wait then fade out
        yield return new WaitForSeconds(nextLineDelay);
        yield return StartCoroutine(FadeBox(dialogueBox, 1f, 0f));

        isTyping = false;
        ShowNextLine();
    }

    IEnumerator FadeBox(GameObject box, float start, float end)
    {
        CanvasGroup cg = box.GetComponent<CanvasGroup>();
        if (cg == null) cg = box.AddComponent<CanvasGroup>();

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * 2;
            cg.alpha = Mathf.Lerp(start, end, t);
            yield return null;
        }
    }

    // ✅ Skip dialogue immediately
    public void SkipDialogue()
    {
        StopAllCoroutines(); // Stop typing effect
        LoadVsScene();
    }

    void LoadVsScene()
    {
        SceneManager.LoadScene("4_VsScene");
    }
}
