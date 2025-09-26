using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class LoadingScreen : MonoBehaviour
{
    [Header("Loading Settings")]
    public Slider loadingBar;
    public Text percentageText;
    public float fakeLoadTime = 5f;
    public string nextScene = "1_MainMenu";

    [Header("Glow Effect")]
    public Image glowEffect;
    public float glowSpeed = 2f;

    [Header("Transition Settings")]
    public Animator transitionAnimator;  // Swipe animation ka Animator
    public float transitionTime = 1f;    // Swipe animation ka duration

    private float timer = 0f;
    private bool effectPlayed = false;
    private bool isLoadingComplete = false;

    void Update()
    {
        if (!isLoadingComplete)
        {
            if (timer < fakeLoadTime)
            {
                timer += Time.deltaTime;
                float progress = (timer / fakeLoadTime) * 100f;
                loadingBar.value = progress;
                percentageText.text = Mathf.FloorToInt(progress) + "%";
            }
            else if (!effectPlayed)
            {
                percentageText.text = "100%";
                effectPlayed = true;
                isLoadingComplete = true;

                // Play swipe transition animation
                StartCoroutine(PlayTransitionAndLoad());
            }
        }

        // Glow Effect
        if (loadingBar.value >= 99.9f)
        {
            float glowIntensity = Mathf.PingPong(Time.time * glowSpeed, 0.5f) + 0.5f;
            glowEffect.color = new Color(1, 0.8f, 0.2f, glowIntensity);
        }
        else
        {
            glowEffect.color = new Color(1, 1, 1, 0);
        }
    }

    IEnumerator PlayTransitionAndLoad()
    {
        if (transitionAnimator != null)
        {
            transitionAnimator.SetTrigger("SwipeOut"); // Animator trigger call
            yield return new WaitForSeconds(transitionTime);
        }

        SceneManager.LoadScene(nextScene);
    }
}
