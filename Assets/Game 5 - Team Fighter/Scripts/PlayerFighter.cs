using System;
using UnityEngine;
using UnityEngine.UI;

public class PlayerFighter : MonoBehaviour
{
    private float health;
    [SerializeField] private float maxHealth;

    [SerializeField] private Slider healthBar;

    [SerializeField] private float attackDamage;

    private void Awake()
    {
        health = maxHealth;
    }

    public void GetDamage(float damage)
    {
        if (health - damage > 0)
            health -= damage;
        else health = 0;
        UpdateHealthBar();
    }

    private void UpdateHealthBar()
    {
        healthBar.value = health / maxHealth;
        Debug.Log(health / maxHealth);
    }

    public void Attack(PlayerFighter enemy)
    {
        enemy.GetDamage(attackDamage);
    }
}
