using System;
using UnityEngine;
using UnityEngine.UI;

public class PlayerFighter : MonoBehaviour
{
    [SerializeField] private PlayerColor.Color teamColor;

    private float health;

    [SerializeField] private float maxHealth;

    [SerializeField] private Slider healthBar;

    [SerializeField] private float attackDamage;

    private bool closingGuard = false;

    [Header("Guard Settings")]
    [SerializeField, Range(0f, 1f)] private float guardReduction = 0.5f;

    //public float AttackDamage => attackDamage;

    //public event Action OnDeath;

    private void Awake()
    {
        health = maxHealth;
    }

    public void ClosingGuard()
    {
        closingGuard = true;
    }

    public void OpeningGuard()
    {
        closingGuard = false;
    }

    public void Heal(float amount)
    {
        health = Mathf.Min(maxHealth, health + amount);
        UpdateHealthBar();
    }

    public void GetDamage(float damage)
    {
        if (closingGuard)
        {
            Debug.Log("You get Punch but you are Defencing!");
            damage *= (1f - guardReduction);
        }

        health = Mathf.Max(0, health - damage);
        UpdateHealthBar();

        if (health <= 0)
            SceneManager.GameOver(null, teamColor);
    }

    private void UpdateHealthBar()
    {
        healthBar.value = health / maxHealth;
    }

    public void Attack(PlayerFighter enemy)
    {
        enemy.GetDamage(attackDamage);
    }
}
