using UnityEngine;

public class Stage2Controller : MonoBehaviour
{
    public Animator playerAnimator; // player ka animator assign karna hoga

    void Update()
    {
        // Test ke liye: jab "T" press ho, Throw animation chale
        if (Input.GetKeyDown(KeyCode.T))
        {
            playerAnimator.SetTrigger("Walking");
        }
    }
}
