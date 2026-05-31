using System.Collections;
using System.Collections.Generic;
using Unity.Burst;
using UnityEngine;
using UnityEngine.AI;

public enum ZombieType
{
    Walker,
    Crawler,
    FastWalker
}


public class NPCMovement : MonoBehaviour
{
    private NavMeshAgent nav;
    private Animator animator;
    public Transform target;
    private bool isCrawler;
    public ZombieType tipo;
    private bool hasStoodUp = false;
    private bool isAwake = false;
    private bool isDead;
    private bool isPerformingAction;
    public float attackRange = 1.5f;
    private bool isBiting;
    public float health = 100;
    public float distanciaMaxima = 100f;
    private GameManager gameManager;
    private float velocidadOriginal;
    private float velocidadMinima = 0.2f;
    private float animatorOriginalSpeed = 1f;

    void Start()
    {
        nav = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();

        FirstPersonController player = FindObjectOfType<FirstPersonController>();

        if (player != null)
        {
            target = player.transform;
        }
        else
        {
            Debug.LogError("FirstPersonController no encontrado en la escena.");
        }

        gameManager = FindObjectOfType<GameManager>();

        float r = Random.value;
        if (r < 0.4f)
            tipo = ZombieType.Walker;
        else if (r < 0.7f)
            tipo = ZombieType.Crawler;
        else
            tipo = ZombieType.FastWalker;

        isCrawler = tipo == ZombieType.Crawler;
        animator.SetBool("Crawler", isCrawler);

        float multiplicadorVelocidad = 1f + gameManager.zombiesMuertos * 0.02f;

        switch (tipo)
        {
            case ZombieType.Walker:
                velocidadOriginal = Random.Range(1.5f, 2.5f) * multiplicadorVelocidad;
                break;
            case ZombieType.FastWalker:
                velocidadOriginal = Random.Range(7f, 10f) * multiplicadorVelocidad;
                animator.speed = 2.0f * multiplicadorVelocidad;
                break;
            case ZombieType.Crawler:
                velocidadOriginal = Random.Range(0.3f, 0.7f) * multiplicadorVelocidad;
                break;
        }

        nav.speed = velocidadMinima;

        animator.speed = 0.5f;
        StartCoroutine(RestaurarVelocidadAnimacion(1f));
        StartCoroutine(ActivarVelocidadReal(5f));


        StartCoroutine(InitZombie());
    }
    IEnumerator RestaurarVelocidadAnimacion(float delay)
    {
        yield return new WaitForSeconds(delay);
        animator.speed = animatorOriginalSpeed;
    }

    IEnumerator ActivarVelocidadReal(float delay)
    {
        yield return new WaitForSeconds(delay);
        nav.speed = velocidadOriginal;
    }



    IEnumerator InitZombie()
    {
        yield return new WaitForSeconds(1f);
        if (isCrawler)
        {
            animator.SetBool("Crawl", true);
        }
        else
        {
            animator.SetTrigger("Wake");
            yield return new WaitForSeconds(1.5f);
            animator.SetBool("Walk", true);
            hasStoodUp = true;
        }
        isAwake = true;
    }

    void Update()
    {
        if (!isAwake || isDead || target == null) return;

        float distance = Vector3.Distance(transform.position, target.position);
        if (distance > distanciaMaxima)
        {
            Destroy(gameObject);
            ZombieSpawner.zombiesActivos--;
            return;
        }
        if (target.CompareTag("Food"))
        {
            if (distance <= attackRange)
            {
                if (!isPerformingAction)
                    StartCoroutine(PerformEat());
            }
            else
            {
                nav.isStopped = false;
                nav.SetDestination(target.position);
                StartCoroutine(SetMovementState());
            }
        }
        else if (target.CompareTag("Player"))
        {
            if (distance <= attackRange)
            {
                if (isCrawler && !hasStoodUp)
                {
                    if (!isPerformingAction)
                        StartCoroutine(StandUpAndAttack());
                }
                else
                {
                    HandleAttackOrBite(true);
                }
            }
            else
            {
                StopBiting();
                HandleAttackOrBite(false);
                nav.isStopped = false;
                nav.SetDestination(target.position);
                StartCoroutine(SetMovementState());
            }
        }
    }


    IEnumerator SetMovementState()
    {
        if (isCrawler)
        {
            yield return new WaitForSeconds(1.5f);
            nav.speed = .5f;
            animator.SetBool("Crawl", true);
        }
        else
        {
            float speed = nav.velocity.magnitude;
            animator.SetBool("Walk", true);
            yield return new WaitForSeconds(2.5f);
            if (speed < 1f) nav.speed = .4f;
        }
    }

    IEnumerator PerformEat()
    {
        isPerformingAction = true;
        nav.isStopped = true;

        animator.SetBool("Eat", true);

        while (target != null && Vector3.Distance(transform.position, target.position) <= attackRange + 1)
        {
            yield return null;
        }

        animator.SetBool("Eat", false);
        yield return new WaitForSeconds(1f);
        nav.isStopped = false;
        isPerformingAction = false;
    }

    IEnumerator StandUpAndAttack()
    {
        isPerformingAction = true;
        nav.isStopped = true;

        animator.SetBool("Crawl", false);
        animator.SetTrigger("Walke");
        isCrawler = false;
        yield return new WaitForSeconds(2.5f);

        hasStoodUp = true;
        animator.SetBool("Walk", true);

        HandleAttackOrBite(true);
        isPerformingAction = false;
    }

    void HandleAttackOrBite(bool inRange)
    {
        if (!inRange)
        {
            StopBiting();
            return;
        }
        if (inRange && !isPerformingAction)
        {
            if (Random.value < 0.5f)
            {
                StartCoroutine(PerformAttack());
                StopBiting();
            }
            else StartCoroutine(PerformBite());
        }
    }

    void StopBiting()
    {
        isBiting = false;
        animator.SetBool("Bite", false);
        nav.isStopped = false;
    }

    IEnumerator PerformAttack()
    {
        isPerformingAction = true;
        nav.isStopped = true;

        animator.SetTrigger("Attack");

        yield return new WaitForSeconds(1.5f);

        if (target.CompareTag("Player"))
        {
            FirstPersonController player = target.GetComponent<FirstPersonController>();
            if (player != null)
            {
                player.Die();
                PlayerReaparecer playerHealth = target.GetComponent<PlayerReaparecer>();
                if (playerHealth != null)
                {
                    playerHealth.Die();
                }

            }
        }

        isPerformingAction = false;
        nav.isStopped = false;
        nav.SetDestination(target.position);
    }


    IEnumerator PerformBite()
    {
        isPerformingAction = true;
        nav.isStopped = true;

        animator.SetBool("Bite", true);
        isBiting = true;

        yield return new WaitForSeconds(2.5f);

        animator.SetBool("Bite", false);
        isPerformingAction = false;
        nav.isStopped = false;
        nav.SetDestination(target.position);
    }


    public void Hit(string body)
    {
        if (isDead || !isAwake) return;

        if (isBiting) StopBiting();

        StartCoroutine(PerformHit());

        float damage = 0;
        switch (body)
        {
            case "Head":
                damage = Random.Range(60f, 150f);
                break;
            case "Spine2":
                damage = Random.Range(50f, 60f);
                break;
            case "CopZombie":
                damage = 30;
                break;
        }
        health -= damage;
        if (health <= 0)
        {
            Die();
        }
        else
        {
            StartCoroutine(PerformHit());
        }
    }

    IEnumerator PerformHit()
    {
        isPerformingAction = true;
        nav.isStopped = true;

        animator.SetTrigger("Hit");
        yield return new WaitForSeconds(1.2f);

        nav.isStopped = false;
        isPerformingAction = false;
    }

    public void Die()
    {
        if (isDead) return;

        gameManager.SumarZombie();
        isDead = true;
        nav.isStopped = true;
        nav.ResetPath();
        nav.enabled = false;

        animator.SetTrigger(Random.value < .5f ? "Death1" : "Death2");
        animator.SetBool("Crawl", false);
        animator.SetBool("Walk", false);
        animator.SetBool("Eat", false);
        animator.SetBool("Bite", false);

        Debug.Log("El zombie murio");
        ZombieSpawner.zombiesActivos--;
        StartCoroutine(DestruirZombie());
    }

    IEnumerator DestruirZombie()
    {
        yield return new WaitForSeconds(20f);
        Destroy(gameObject);
    }

}