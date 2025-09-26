using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;  // 🔁 Easy access anywhere
    public Image fillImage;
    [SerializeField] private float score = 100f;
    public float Score => score;  // read-only property


    private void Awake()
    {
        instance = this;
    }

    void Update()
    {
        fillImage.fillAmount = score / 100f;

        if (score <= 49)
            fillImage.color = Color.yellow;
        else if (score <= 79)
            fillImage.color = new Color(1f, 0.5f, 0f);
      
    }

    public void ReduceScore(float amount)
    {
        score -= amount;
        if (score < 0) score = 0;
    }

    public void ResetScore()
    {
        score = 100f;
    }
}
