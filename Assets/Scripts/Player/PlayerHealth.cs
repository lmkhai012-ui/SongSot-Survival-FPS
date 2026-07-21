using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;
    private int currentHealth;
    private bool isDead = false;

    public int MaxHealth => maxHealth;
    public int CurrentHealth => currentHealth;
    public bool IsDead => isDead;

    private void Start()
    {
        currentHealth = maxHealth;
        Debug.Log($"[PlayerHealth] Khởi tạo HP: {currentHealth}/{maxHealth}");
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        Debug.Log($"[PlayerHealth] Nhận sát thương {damage}, HP còn: {currentHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(int amount)
    {
        if (isDead) return;

        int healedAmount = Mathf.Min(amount, maxHealth - currentHealth);
        currentHealth += healedAmount;
        Debug.Log($"[PlayerHealth] Hồi máu: {healedAmount}, HP hiện tại: {currentHealth}");
    }

    private void Die()
    {
        isDead = true;
        Debug.Log("[PlayerHealth] ☠️ NHÂN VẬT ĐÃ CHẾT!");
        Time.timeScale = 0f; // Dừng game
        
        // TODO: Hiển thị Game Over screen
    }
}
