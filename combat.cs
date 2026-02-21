using UnityEngine;
using System.Collections;
using UnityEngine.UI;  

public class Combat : MonoBehaviour
{
    [Header("Health UI")]
    public Image healthFillImage;
    
    [Header("Attack Settings")]
    public Transform attackPoint;
    public float attackRange = 0.5f;
    public LayerMask enemyLayer;
    public int damage = 10;
    
    [Header("Combo Settings")]
    public float comboReset = 0.6f;
    private int comboStep = 0;
    private float lastAttackTime;
    private bool canAttack = true;
    
    [Header("Special Attack")]
    public float specialMeter = 0f;
    public float maxSpecial = 100f;
    public float specialFillPerHit = 10f;
    public float specialDamageMultiplier = 2.5f;
    private bool specialReady = false;

    [Header("Player Health")]
    public int maxHealth = 100;
    private int currentHealth;
    private bool isHurt = false;
    
    [Header("Feel Settings")]
    public float knockbackForce = 2f;
    public float hitStopTime = 0.05f;
    private bool isHitStopping = false;
    private bool isAttacking = false;
    
    [Header("Special UI")]
    public Image specialFillImage;
    public Animator anim;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;
        UpdateHealthUI();
        UpdateSpecialUI();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.J) && canAttack && !isHurt)
        {
            HandleAttack();
        }
        if (Input.GetKeyDown(KeyCode.K) && specialReady)
        {
            PerformSpecialAttack();
        }
        if (Time.time - lastAttackTime > comboReset)
        {
            comboStep = 0;
        }
    }

    void UpdateHealthUI()
    {
        if (healthFillImage != null)
        {
            healthFillImage.fillAmount = (float)currentHealth / maxHealth;
        }
    }

    void UpdateSpecialUI()
    {
        if (specialFillImage != null)
        {
            float normalized = specialMeter / maxSpecial;
            float minFill = 0.173f;
            float maxFill = 1f;
            specialFillImage.fillAmount = Mathf.Lerp(minFill, maxFill, normalized);
        }
    }

    void HandleAttack()
    {
        isAttacking = true;
        canAttack = false;
        lastAttackTime = Time.time;
        comboStep++;
        DealDamage();
        if (comboStep > 3) comboStep = 1;

        if (anim != null)
            anim.SetTrigger("Attack" + comboStep);
    }

    public void DealDamage()
    {
        if (attackPoint == null) return;

        Collider2D[] enemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayer);

        foreach (Collider2D enemyCollider in enemies)
        {
            // Normal Enemy
            Enemy enemyScript = enemyCollider.GetComponent<Enemy>();
            if (enemyScript != null)
            {
                enemyScript.TakeDamage(damage);
                FillSpecialMeter();
            }

            // Knockback
            Rigidbody2D enemyRb = enemyCollider.GetComponent<Rigidbody2D>();
            if (enemyRb != null)
            {
                Vector2 dir = (enemyCollider.transform.position - transform.position).normalized;
                enemyRb.AddForce(dir * knockbackForce, ForceMode2D.Impulse);
            }

            // Hit Stop
            if (!isHitStopping)
                StartCoroutine(HitStop());
        }
    }

    void FillSpecialMeter()
    {
        if (specialReady) return;

        specialMeter += specialFillPerHit;
        UpdateSpecialUI();
        if (specialMeter >= maxSpecial)
        {
            specialMeter = maxSpecial;
            specialReady = true;
            Debug.Log("Special Ready!");
        }
    }

    void PerformSpecialAttack()
    {
        if (anim != null) anim.SetTrigger("SpecialAttack");
        Debug.Log("SPECIAL ATTACK!");

        Collider2D[] enemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange + 1.5f, enemyLayer);

        foreach (Collider2D enemyCollider in enemies)
        {
            Enemy enemyScript = enemyCollider.GetComponent<Enemy>();
            if (enemyScript != null)
            {
                int finalDamage = Mathf.RoundToInt(damage * specialDamageMultiplier);
                enemyScript.TakeDamage(finalDamage);
            }
        }
        StartCoroutine(SpecialSlowMo());
        ResetSpecialMeter();
    }

    void ResetSpecialMeter()
    {
        specialMeter = 0f;
        specialReady = false;
        UpdateSpecialUI();
    }

    IEnumerator SpecialSlowMo()
    {
        Time.timeScale = 0.5f;
        yield return new WaitForSecondsRealtime(0.2f);
        Time.timeScale = 1f;
    }

    public void EndAttack()
    {
        isAttacking = false;
        canAttack = true;
    }

    // Yeh dono function add kiye gaye hain taaki Enemy aapko damage de sake
    public void TakeDamage(int damageAmount)
    {
        ApplyDamage(damageAmount, Vector2.zero);
    }

    public void TakeDamage(int damageAmount, Vector2 knockbackDir)
    {
        ApplyDamage(damageAmount, knockbackDir);
    }

    // Actual logic for taking damage
    private void ApplyDamage(int damageAmount, Vector2 dir)
    {
        if (isHurt || currentHealth <= 0) return;
        
        currentHealth -= damageAmount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth); 
        
        UpdateHealthUI();
        
        if (anim != null) anim.SetTrigger("Hurt");
        
        if (dir != Vector2.zero)
        {
            StartCoroutine(HurtRoutine(dir));
        }
        
        if (currentHealth <= 0)
            Die();

        Debug.Log("PLAYER HP: " + currentHealth);
    }

    public bool IsAttacking()
    {
        return isAttacking;
    }

    IEnumerator HurtRoutine(Vector2 dir)
    {
        isHurt = true;
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero; // Purane unity versions mein isko rb.velocity kar dena agar error aaye
            rb.AddForce(dir * knockbackForce, ForceMode2D.Impulse);
        }
        yield return new WaitForSeconds(0.3f);
        isHurt = false;
    }

    void Die()
    {
        if (anim != null) anim.SetTrigger("Die");
        this.enabled = false;
    }

    IEnumerator HitStop()
    {
        isHitStopping = true;
        float originalTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(hitStopTime);
        Time.timeScale = originalTimeScale;
        isHitStopping = false;
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(attackPoint.position, attackRange);
        }
    }
}