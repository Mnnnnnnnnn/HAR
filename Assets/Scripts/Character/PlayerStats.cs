using UnityEngine;
using System;

public class PlayerStats : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private float maxHealth = 100f;
    private float _currentHealth;

    [Header("Mana Settings")]
    [SerializeField] private float maxMana = 100f;
    private float _currentMana;

    [Header("Stamina Settings")]
    [SerializeField] private float maxStamina = 100f;
    [SerializeField] private float staminaRegenRate = 20f;
    [SerializeField] private float sprintStaminaCost = 15f;
    [SerializeField] private float rollStaminaCost = 30f;
    private float _currentStamina;

    // Events for UI updates
    public event Action<float, float> OnHealthChanged;
    public event Action<float, float> OnManaChanged;
    public event Action<float, float> OnStaminaChanged;

    public float CurrentHealth => _currentHealth;
    public float CurrentMana => _currentMana;
    public float CurrentStamina => _currentStamina;
    public float MaxHealth => maxHealth;
    public float MaxMana => maxMana;
    public float MaxStamina => maxStamina;

    private void Awake()
    {
        _currentHealth = maxHealth;
        _currentMana = maxMana;
        _currentStamina = maxStamina;
    }

    private void Start()
    {
        // Trigger initial UI update
        OnHealthChanged?.Invoke(_currentHealth, maxHealth);
        OnManaChanged?.Invoke(_currentMana, maxMana);
        OnStaminaChanged?.Invoke(_currentStamina, maxStamina);
    }

    public bool HasStamina(float amount)
    {
        return _currentStamina >= amount;
    }

    public bool ConsumeStamina(float amount)
    {
        if (_currentStamina >= amount)
        {
            _currentStamina -= amount;
            _currentStamina = Mathf.Max(0f, _currentStamina);
            OnStaminaChanged?.Invoke(_currentStamina, maxStamina);
            return true;
        }
        return false;
    }

    public void RegenerateStamina(float deltaTime)
    {
        if (_currentStamina < maxStamina)
        {
            _currentStamina += staminaRegenRate * deltaTime;
            _currentStamina = Mathf.Min(_currentStamina, maxStamina);
            OnStaminaChanged?.Invoke(_currentStamina, maxStamina);
        }
    }

    public void TakeDamage(float damage)
    {
        _currentHealth -= damage;
        _currentHealth = Mathf.Max(0f, _currentHealth);
        OnHealthChanged?.Invoke(_currentHealth, maxHealth);
    }

    public void Heal(float amount)
    {
        _currentHealth += amount;
        _currentHealth = Mathf.Min(_currentHealth, maxHealth);
        OnHealthChanged?.Invoke(_currentHealth, maxHealth);
    }

    public void ConsumeMana(float amount)
    {
        _currentMana -= amount;
        _currentMana = Mathf.Max(0f, _currentMana);
        OnManaChanged?.Invoke(_currentMana, maxMana);
    }

    public void RestoreMana(float amount)
    {
        _currentMana += amount;
        _currentMana = Mathf.Min(_currentMana, maxMana);
        OnManaChanged?.Invoke(_currentMana, maxMana);
    }

    public float GetSprintStaminaCost()
    {
        return sprintStaminaCost;
    }

    public float GetRollStaminaCost()
    {
        return rollStaminaCost;
    }
}