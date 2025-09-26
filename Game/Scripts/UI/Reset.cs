using UnityEngine;

public class GameReset : MonoBehaviour
{
    public void ResetGameProgress()
    {
        // Saari saved keys delete kar do
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();

        Debug.Log("Game progress reset ho gaya. Level 1 se shuru hoga.");

        //// Agar tum turant level 1 load karna chaho
        //UnityEngine.SceneManagement.SceneManager.LoadScene("Level1");
    }
}
