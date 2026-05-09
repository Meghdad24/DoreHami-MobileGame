using System;
using UnityEngine;
using UnityEngine.UI;

public class PlayerFighter : MonoBehaviour
{

    [SerializeField] private RectangleRollerHandler rectangleRollerHandler;
    private enum TeamNumber
    {
        One,
        Two
    }

    [SerializeField] private GameManagerTF gamemanagerTF;

    [SerializeField] private TeamNumber teamNumber;

    [Header("Health Settings")]
    [SerializeField] private float maxHealth;
    [SerializeField] private Slider healthBar;
    private float health;


    [Header("Attack & Guard Settings")]
    [SerializeField] private float attackDamage;
    [SerializeField, Range(0f, 1f)] private float guardReduction = 0.5f;
    private bool closingGuard = false;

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
            damage *= 1f - guardReduction;
        }

        rectangleRollerHandler.DescreaseMoveSpeed();

        health = Mathf.Max(0, health - damage);
        UpdateHealthBar();

        if (health <= 0)
            StartCoroutine(gamemanagerTF.HealthFinishCoroutine(teamNumber.ToString()));
    }

    private void UpdateHealthBar()
    {
        healthBar.value = health / maxHealth;
    }

    public void Attack(PlayerFighter enemy)
    {
        enemy.GetDamage(attackDamage);
        rectangleRollerHandler.IncreaseMoveSpeed();
    }
}
