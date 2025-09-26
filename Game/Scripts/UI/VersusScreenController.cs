//using UnityEngine;
//using UnityEngine.UI;
//using UnityEngine.SceneManagement;

//public class VSSceneManager : MonoBehaviour
//{
//    [Header("UI References")]
//    public Image playerImage;
//    public Image opponentImage;

//    [Header("Character Data")]
//    public CharacterData[] playerCharacters;
//    public CharacterData[] opponentCharacters;

//    void Start()
//    {
//        // Load saved indices
//        int playerIndex = PlayerPrefs.GetInt("SelectedCharacterIndex", 0);
//        int opponentIndex = PlayerPrefs.GetInt("SelectedOpponentIndex", 0);

//        // Load character data
//        CharacterData playerData = playerCharacters[playerIndex];
//        CharacterData opponentData = opponentCharacters[opponentIndex];

//        // Set UI
//        playerImage.sprite = playerData.characterPortrait;
//        opponentImage.sprite = opponentData.characterPortrait;

//        // 🔥 Shake animation lagao
//        ShakeImage(playerImage.gameObject, 20f);   // 20 pixels left-right
//        ShakeImage(opponentImage.gameObject, 20f);

//        // Auto-load selected stage after short delay
//        Invoke("LoadFightingScene", 2f);
//    }

//    void LoadFightingScene()
//    {
//        string stageName = PlayerPrefs.GetString("2_StageSelection", "Map1");
//        SceneManager.LoadScene(stageName);
//    }

//    // 🔥 Left-right shake effect
//    void ShakeImage(GameObject target, float strength)
//    {
//        // Starting position save karo
//        Vector3 startPos = target.transform.localPosition;

//        // LeanTween move left-right
//        LeanTween.moveLocalX(target, startPos.x + strength, 0.1f)
//            .setLoopPingPong(6)   // 6 bar left-right
//            .setOnComplete(() =>
//            {
//                // Wapas original pos pe le aana
//                target.transform.localPosition = startPos;
//            });
//    }
//}
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class VSSceneManager : MonoBehaviour
{
    [Header("UI References")]
    public Image playerImage;
    public Image opponentImage;

    [Header("Character Data")]
    public CharacterData[] playerCharacters;
    public CharacterData[] opponentCharacters;

    void Start()
    {
        // Load saved indices
        int playerIndex = PlayerPrefs.GetInt("SelectedCharacterIndex", 0);
        int opponentIndex = PlayerPrefs.GetInt("SelectedOpponentIndex", 0);

        // Load character data
        CharacterData playerData = playerCharacters[playerIndex];
        CharacterData opponentData = opponentCharacters[opponentIndex];

        // Set UI sprites
        playerImage.sprite = playerData.characterPortrait;
        opponentImage.sprite = opponentData.characterPortrait;

        // 🔥 Animate entry
        AnimateEntry();

        // Auto-load selected stage after short delay
        Invoke("LoadFightingScene", 0.9f);
    }

    void LoadFightingScene()
    {
        string stageName = PlayerPrefs.GetString("2_StageSelection", "Map1");
        SceneManager.LoadScene(stageName);
    }

    // 🔥 Entry Animation
    void AnimateEntry()
    {
        // Save final positions
        Vector3 playerFinalPos = playerImage.transform.localPosition;
        Vector3 opponentFinalPos = opponentImage.transform.localPosition;

        // Start from off-screen positions
        playerImage.transform.localPosition = playerFinalPos + new Vector3(-600f, -400f, 0);   // Left-Bottom
        opponentImage.transform.localPosition = opponentFinalPos + new Vector3(600f, 400f, 0); // Right-Top

        // Animate into final position
        LeanTween.moveLocal(playerImage.gameObject, playerFinalPos, 0.8f).setEaseOutBack();
        LeanTween.moveLocal(opponentImage.gameObject, opponentFinalPos, 0.8f).setEaseOutBack().setDelay(0.2f);
    }
}



//using UnityEngine;
//using UnityEngine.UI;
//using UnityEngine.SceneManagement;

//public class VSSceneManager : MonoBehaviour
//{
//    [Header("UI References")]
//    public Image playerImage;
//    public Image opponentImage;

//    [Header("Character Data")]
//    public CharacterData[] playerCharacters;
//    public CharacterData[] opponentCharacters;

//    [Header("Audio")]
//    public AudioSource vsAudio;   // 🎵 AudioSource component jisme tumhara 2 sec ka sound hai

//    void Start()
//    {
//        // Load saved indices
//        int playerIndex = PlayerPrefs.GetInt("SelectedCharacterIndex", 0);
//        int opponentIndex = PlayerPrefs.GetInt("SelectedOpponentIndex", 0);

//        // Load character data
//        CharacterData playerData = playerCharacters[playerIndex];
//        CharacterData opponentData = opponentCharacters[opponentIndex];

//        // Set UI sprites
//        playerImage.sprite = playerData.characterPortrait;
//        opponentImage.sprite = opponentData.characterPortrait;

//        // 🔥 Animate entry
//        AnimateEntry();

//        // 🎵 Play Audio
//        if (vsAudio != null)
//        {
//            vsAudio.Play();
//            // Scene tabhi load hoga jab audio khatam hoga
//            Invoke("LoadFightingScene", vsAudio.clip.length);
//        }
//        else
//        {
//            // Fallback agar audio missing ho
//            Invoke("LoadFightingScene", 2f);
//        }
//    }

//    void LoadFightingScene()
//    {
//        string stageName = PlayerPrefs.GetString("2_StageSelection", "Map1");
//        SceneManager.LoadScene(stageName);
//    }

//    // 🔥 Entry Animation
//    void AnimateEntry()
//    {
//        Vector3 playerFinalPos = playerImage.transform.localPosition;
//        Vector3 opponentFinalPos = opponentImage.transform.localPosition;

//        // Start off-screen
//        playerImage.transform.localPosition = playerFinalPos + new Vector3(-600f, -400f, 0);
//        opponentImage.transform.localPosition = opponentFinalPos + new Vector3(600f, 400f, 0);

//        // Animate into position
//        LeanTween.moveLocal(playerImage.gameObject, playerFinalPos, 0.8f).setEaseOutBack();
//        LeanTween.moveLocal(opponentImage.gameObject, opponentFinalPos, 0.8f).setEaseOutBack().setDelay(0.2f);
//    }
//}
