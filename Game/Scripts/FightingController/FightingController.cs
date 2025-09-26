using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FightingController : MonoBehaviour
{
    private bool isDead = false;
    private bool hasWon = false;

    [Header("Player Movement")]
    public float movementSpeed = 1f;
    public float rotationSpeed = 10f;
    private CharacterController characterController;
    private Animator animator;

    [Header("Player Fight")]
    public float attackCooldown = 0.5f;
    public int attackDamages = 3;
    public string[] attackAnimations = { "Attack1Animation", "Attack2Animation", "Attack3Animation", "Attack4Animation" };
    public float dodgeDistance = 2f;
    public Transform[] opponents;
    private float lastAttackTime;

    [Header("Effects and Sound")]
    public ParticleSystem attack1Effect;
    public ParticleSystem attack2Effect;
    public ParticleSystem attack3Effect;
    public ParticleSystem attack4Effect;
    public AudioClip[] hitSounds;

    [Header("Health")]
    public int maxHealth = 100;
    public int currentHealth;
    public HealthBar healthBar;

    [Header("Win/Lose Sound")]
    public AudioClip winSound;
    public AudioClip loseSound;

    private bool soundPlayed = false;

    void Awake()
    {
        currentHealth = maxHealth;
        healthBar.GiveFullHealth(currentHealth);
        characterController = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        if (animator == null)
            animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (isDead || hasWon) return;

        PerformMovement();
        PerformDodgeFront();

        // ✅ Normal attacks (1–4 keys)
        if (Input.GetKeyDown(KeyCode.Alpha1)) PerformAttack(0);
        else if (Input.GetKeyDown(KeyCode.Alpha2)) PerformAttack(1);
        else if (Input.GetKeyDown(KeyCode.Alpha3)) PerformAttack(2);
        else if (Input.GetKeyDown(KeyCode.Alpha4)) PerformAttack(3);

        // ✅ Special attacks (Q, R keys)
        else if (Input.GetKeyDown(KeyCode.Q)) PerformSpecialAttack("UppercutTrigger", 5);
        else if (Input.GetKeyDown(KeyCode.R)) PerformSpecialAttack("FlyingKickTrigger", 7);
    }

    // -------------------------
    // MOVEMENT
    // -------------------------
    void PerformMovement()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");
        Vector3 movement = new Vector3(-verticalInput, 0f, horizontalInput);

        if (movement != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(movement);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            animator.SetBool("Walking", true);
        }
        else
        {
            animator.SetBool("Walking", false);
        }

        characterController.Move(movement * movementSpeed * Time.deltaTime);
    }

    // -------------------------
    // NORMAL ATTACK
    // -------------------------
    void PerformAttack(int attackIndex)
    {
        if (Time.time - lastAttackTime > attackCooldown)
        {
            animator.Play(attackAnimations[attackIndex]);
            lastAttackTime = Time.time;

            foreach (Transform opponent in opponents)
            {
                float distance = Vector3.Distance(transform.position, opponent.position);
                if (distance < 2f)
                {
                    PlayHitSound(opponent.position);

                    OpponentAI opponentAI = opponent.GetComponent<OpponentAI>();
                    if (opponentAI != null)
                    {
                        opponentAI.StartCoroutine(opponentAI.PlayHitDamageAnimation(attackDamages));
                    }
                }
            }
        }
    }

    // -------------------------
    // SPECIAL ATTACK
    // -------------------------
    void PerformSpecialAttack(string triggerName, int extraDamage)
    {
        if (Time.time - lastAttackTime > attackCooldown)
        {
            animator.SetTrigger(triggerName); // ✅ use trigger for special move
            lastAttackTime = Time.time;

            foreach (Transform opponent in opponents)
            {
                float distance = Vector3.Distance(transform.position, opponent.position);
                if (distance < 2f)
                {
                    PlayHitSound(opponent.position);

                    OpponentAI opponentAI = opponent.GetComponent<OpponentAI>();
                    if (opponentAI != null)
                    {
                        opponentAI.StartCoroutine(opponentAI.PlayHitDamageAnimation(attackDamages + extraDamage));
                    }
                }
            }
        }
    }

    // -------------------------
    // DODGE
    // -------------------------
    void PerformDodgeFront()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            animator.Play("DodgeFrontAnimation");
            Vector3 dodgeDirection = transform.forward * dodgeDistance;
            characterController.Move(dodgeDirection);
        }
    }

    // -------------------------
    // DAMAGE / HEALTH
    // -------------------------
    public IEnumerator PlayHitDamageAnimation(int takeDamage)
    {
        yield return new WaitForSeconds(0.5f);

        PlayHitSound(transform.position);

        currentHealth -= takeDamage;
        healthBar.SetHealth(currentHealth);

        if (currentHealth <= 0)
        {
            Die();
            yield break;
        }

        if (!isDead)
        {
            animator.Play("HitDamageAnimation");
        }

        ScoreManager.instance.ReduceScore(takeDamage);
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        animator.CrossFade("Fall_Down", 0.1f);

        if (!soundPlayed && loseSound != null)
        {
            AudioSource.PlayClipAtPoint(loseSound, transform.position);
            soundPlayed = true;
        }

        foreach (Transform opponent in opponents)
        {
            if (opponent.gameObject.activeInHierarchy)
            {
                OpponentAI ai = opponent.GetComponent<OpponentAI>();
                if (ai != null)
                {
                    ai.PlayVictoryAnimation();
                }
            }
        }

        StartCoroutine(ShowResultAfterFall());
    }

    IEnumerator ShowResultAfterFall()
    {
        yield return new WaitForSeconds(8f);
        float finalScore = ScoreManager.instance.Score;
        FindObjectOfType<ResultUIManager>().ShowResult(finalScore, false);
    }

    // -------------------------
    // VICTORY
    // -------------------------
    public void PlayVictoryAnimation()
    {
        if (hasWon) return;
        if (!gameObject.activeInHierarchy) return;

        if (animator == null)
        {
            Debug.LogError($"{gameObject.name} has no Animator assigned in FightingController!");
            return;
        }

        hasWon = true;
        animator.Play("Victory");

        if (!soundPlayed && winSound != null)
        {
            AudioSource.PlayClipAtPoint(winSound, transform.position);
            soundPlayed = true;
        }

        StartCoroutine(ShowResultAfterWin());
    }

    IEnumerator ShowResultAfterWin()
    {
        yield return new WaitForSeconds(8f);
        float finalScore = ScoreManager.instance.Score;
        FindObjectOfType<ResultUIManager>().ShowResult(finalScore, true);
    }

    // -------------------------
    // EFFECTS
    // -------------------------
    public void Attack1Effect() => attack1Effect.Play();
    public void Attack2Effect() => attack2Effect.Play();
    public void Attack3Effect() => attack3Effect.Play();
    public void Attack4Effect() => attack4Effect.Play();

    // -------------------------
    // HELPER
    // -------------------------
    void PlayHitSound(Vector3 pos)
    {
        if (hitSounds.Length > 0)
        {
            int randomIndex = Random.Range(0, hitSounds.Length);
            AudioSource.PlayClipAtPoint(hitSounds[randomIndex], pos);
        }
    }
}
