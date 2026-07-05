using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Monster : MonoBehaviour
{
    public string RuntimeId { get; private set; }
    public string MonsterName { get; private set; }
    public int CurrentHealth { get; private set; }
    public int MaxHealth { get; private set; }

    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private Slider healthSlider;
    [SerializeField] private Animator animator;

    public void Initialize(MonsterDto dto)
    {
        RuntimeId = dto.runtimeId;
        MonsterName = dto.name;
        CurrentHealth = dto.currentHealth;
        MaxHealth = dto.maxHealth;

        if (nameText != null) nameText.text = $"{MonsterName} (Niv. {dto.level})";
        UpdateHealthUI();
    }

    public void UpdateHealth(int newHealth)
    {
        CurrentHealth = newHealth;
        UpdateHealthUI();

        if (CurrentHealth <= 0)
        {
            Die();
        }
    }

    private void UpdateHealthUI()
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = MaxHealth;
            healthSlider.value = CurrentHealth;
        }
    }

    private void Die()
    {
        if (animator != null) animator.SetTrigger("Die");

        Destroy(gameObject, 2f);
    }
}