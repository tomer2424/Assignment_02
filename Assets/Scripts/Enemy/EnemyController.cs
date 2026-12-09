using System.Collections;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    private Rigidbody2D rb;
    private GameObject player;
    private Animator anim;

    private string playerTag = "Player";
    public float timeBetweenAttacks = 2f;
    public DetectionRange detectionRange;

    public float flipDeadZone = 0.1f;
    public float moveSpeed = 5.0f;
    private bool facingRight = true;
    private bool isDead = false;
    private float lastAttackTime = -Mathf.Infinity;

    public float blinkDuration = 1.0f;
    public float blinkInterval = 0.1f;
    private string dieAnimationName = "Enemy_Die";

    private string isWalkingParam = "isWalking";
    private string isAttackingParam = "isAttacking";
    private string hurtParam = "hurt";
    private string dieParam = "die";
    private string busyTag = "Busy";
    private SpriteRenderer sr;

    private void Awake()
    {
        player = GameObject.FindGameObjectWithTag(playerTag);
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();

        if (rb == null || anim == null || sr == null || detectionRange == null || player == null ||
            moveSpeed <= 0 || timeBetweenAttacks < 0 || blinkInterval <= 0 || blinkDuration < 0)
        {
            Debug.LogError(gameObject.name + ": EnemyController has a missing reference or an invalid value");
            enabled = false;
        }
    }

    void Update()
    {
        if (isDead || IsBusy() || !HasTarget())
        {
            return;
        }
        HandleRotate();
    }

    private void FixedUpdate()
    {
        if (isDead || IsBusy())               
        {
            return;
        }

        if (!HasTarget())
        {
            StopAttacking();
            anim.SetBool(isWalkingParam, false);
            return;
        }

        if (TryToDetectPlayer())             
        {
            anim.SetBool(isWalkingParam, false);
            if (CanAttack())
            {
                Attack();
            }
            return;
        }

        StopAttacking();                      
        anim.SetBool(isWalkingParam, true);
        Vector2 playerPosition = GetPlayerPosition();
        MoveTowards(playerPosition);
    }

    private Vector2 GetPlayerPosition()
    {
        return player.transform.position;
    }

    private void MoveTowards(Vector2 targetPosition)
    {
        float step = moveSpeed * Time.fixedDeltaTime;
        Vector2 newPosition = Vector2.MoveTowards(rb.position, targetPosition, step);
        rb.MovePosition(newPosition);
    }

    private bool HasTarget()
    {
        return player != null;
    }

    private bool CanAttack()
    {
        return Time.time >= lastAttackTime + timeBetweenAttacks;
    }

    private void Attack()
    {
        anim.SetTrigger(isAttackingParam);
        lastAttackTime = Time.time;
    }

    private void StopAttacking()
    {
        anim.ResetTrigger(isAttackingParam);
    }

    private bool IsBusy()
    {
        return anim.GetCurrentAnimatorStateInfo(0).IsTag(busyTag);
    }

    public void Hurt()
    {
        if (isDead || !enabled)
        {
            return;
        }
        StopAttacking();
        anim.SetTrigger(hurtParam);
    }

    public void Die()
    {
        if (isDead || !enabled)
        {
            return;
        }
        isDead = true;
        StopAttacking();
        anim.SetBool(isWalkingParam, false);
        anim.SetTrigger(dieParam);
        StartCoroutine(BlinkAndDisappear());
    }

    private bool TryToDetectPlayer()
    {
        return detectionRange.IsPlayerInRange();
    }

    private void HandleRotate()
    {
        float distanceX = player.transform.position.x - transform.position.x;

        if (distanceX > flipDeadZone && !facingRight)
        {
            Flip();
        }
        else if (distanceX < -flipDeadZone && facingRight)
        {
            Flip();
        }
    }

    private void Flip()
    {
        facingRight = !facingRight;
        gameObject.transform.Rotate(0f, 180.0f, 0f);
    }

    private IEnumerator BlinkAndDisappear()
    {
        while (!UtilityFunctions.IsAnimationFinished(anim, dieAnimationName))
        {
            yield return null;
        }

        float elapsed = 0f;
        while (elapsed < blinkDuration)
        {
            sr.enabled = !sr.enabled;
            yield return new WaitForSeconds(blinkInterval);
            elapsed += blinkInterval;
        }

        Destroy(gameObject);
    }
}
