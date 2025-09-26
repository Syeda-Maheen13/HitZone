using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpponentAI : MonoBehaviour
{
    private bool isDead = false;
    private bool hasWon = false; // ✅ Added

    [Header("Opponent Movement")]
    public float movementSpeed = 1f;
    public float rotationSpeed = 10f;
    public CharacterController characterController;
    public Animator animator;

    [Header("Opponent Fight")]
    public float attackCooldown = 0.5f;
    public int attackDamages = 3;
    public string[] attackAnimations = { "Attack1Animation", "Attack2Animation", "Attack3Animation", "Attack4Animation" };
    public float dodgeDistance = 2f;
    public int attackCount = 0;
    public int randomNumber;
    public float attackRadius = 2f;
    public FightingController[] fightingController;
    public Transform[] players;
    public bool isTakingDamage;
    private float lastAttackTime;

    [Header("Effects and Sound")]
    public ParticleSystem attack1Effect;
    public ParticleSystem attack2Effect;
    public ParticleSystem attack3Effect;
    public ParticleSystem attack4Effect;
    public AudioClip[] hitSounds;
    public AudioClip dodgeSound; // 🎵 Dodge sound clip

    [Header("Health")]
    public int maxHealth = 100;
    public int currentHealth;
    public HealthBar healthBar;

    [Header("Defense Logic")]
    public int maxContinuousHits = 3;
    private int currentHitCount = 0;
    private float hitResetTime = 2f;
    private float lastHitTime;
    private bool isDefending = false;

    void Awake()
    {
        currentHealth = maxHealth;
        healthBar.GiveFullHealth(currentHealth);
        createRandomNumber();

        if (animator == null)
            animator = GetComponent<Animator>(); // ✅ Fix null animator
    }


    void Update()
    {
        if (isDead || hasWon || isDefending) return; // ✅ Prevent actions if dead or has won

        for (int i = 0; i < fightingController.Length; i++)
        {
            if (players[i].gameObject.activeSelf && Vector3.Distance(transform.position, players[i].position) <= attackRadius)
            {
                animator.SetBool("Walking", false);

                if (Time.time - lastAttackTime > attackCooldown && !isTakingDamage)
                {
                    PerformAttack(Random.Range(0, attackAnimations.Length));
                }
            }
            else
            {
                if (players[i].gameObject.activeSelf)
                {
                    Vector3 direction = (players[i].position - transform.position).normalized;
                    characterController.Move(direction * movementSpeed * Time.deltaTime);
                    Quaternion targetRotation = Quaternion.LookRotation(direction);
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
                    animator.SetBool("Walking", true);
                }
            }
        }
    }

    void PerformAttack(int attackIndex)
    {
        animator.Play(attackAnimations[attackIndex]);
        lastAttackTime = Time.time;

        for (int i = 0; i < fightingController.Length; i++)
        {
            if (players[i].gameObject.activeSelf && Vector3.Distance(transform.position, players[i].position) <= attackRadius)
            {
                StartCoroutine(fightingController[i].PlayHitDamageAnimation(attackDamages));
            }
        }
    }

    void createRandomNumber()
    {
        randomNumber = Random.Range(1, 5);
    }

    public IEnumerator PlayHitDamageAnimation(int takeDamage)
    {
        yield return new WaitForSeconds(0.5f);

        if (hitSounds.Length > 0)
        {
            int randomIndex = Random.Range(0, hitSounds.Length);
            AudioSource.PlayClipAtPoint(hitSounds[randomIndex], transform.position);
        }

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

        if (Time.time - lastHitTime > hitResetTime)
        {
            currentHitCount = 0;
        }

        currentHitCount++;
        lastHitTime = Time.time;

        if (currentHitCount >= maxContinuousHits && !isDefending)
        {
            StartCoroutine(PerformDefense());
        }
    }

    IEnumerator PerformDefense()
    {
        isDefending = true;
        currentHitCount = 0;
        animator.Play("DodgeBackAnimation");

        // 🎵 Dodge sound play
        if (dodgeSound != null)
        {
            AudioSource.PlayClipAtPoint(dodgeSound, transform.position);
        }

        Vector3 dodgeDirection = -transform.forward * dodgeDistance;
        characterController.Move(dodgeDirection);
        yield return new WaitForSeconds(1.0f);
        isDefending = false;
    }


    void Die()
    {
        if (isDead) return;
        isDead = true;

        Debug.Log("Opponent Died...");
        animator.CrossFade("Fall_Down", 0.1f);

        foreach (FightingController player in fightingController)
        {
            if (player != null && player.gameObject.activeInHierarchy)
            {
                player.PlayVictoryAnimation();
            }
        }


        StartCoroutine(ShowResultAfterFall());
    }

    IEnumerator ShowResultAfterFall()
    {
        yield return new WaitForSeconds(8f);
        float finalScore = ScoreManager.instance.Score;
        FindObjectOfType<ResultUIManager>().ShowResult(finalScore, true); // player won
    }

    public void PlayVictoryAnimation()
    {
        if (hasWon) return;
        if (!gameObject.activeInHierarchy) return;
        if (animator == null)
        {
            Debug.LogError("Opponent Animator not assigned!");
            return;
        }

        hasWon = true;
        animator.Play("Victory");
    }



    public void Attack1Effect() => attack1Effect.Play();
    public void Attack2Effect() => attack2Effect.Play();
    public void Attack3Effect() => attack3Effect.Play();
    public void Attack4Effect() => attack4Effect.Play();
}
