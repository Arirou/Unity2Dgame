using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public int maxHealth = 5;
    public int currentHealth;

    public int level = 1;
    public int maxLevel = 20;

    public int currentXP = 0;
    public int xpToNextLevel = 20;
    public int xpStepPerLevel = 20;

    public int totalKills = 0;

    public int bonusDamage = 0;
    public float bonusMoveSpeed = 0f;
    public float bonusAttackRange = 0f;
    public float bonusAttackCooldownReduction = 0f;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if (currentHealth < 0)
        {
            currentHealth = 0;
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void AddXP(int amount)
    {
        if (level >= maxLevel)
        {
            return;
        }

        currentXP += amount;

        while (currentXP >= xpToNextLevel && level < maxLevel)
        {
            currentXP -= xpToNextLevel;
            LevelUp();
        }

        if (level >= maxLevel)
        {
            currentXP = 0;
        }
    }

    void LevelUp()
    {
        if (level >= maxLevel)
        {
            return;
        }

        level++;

        if (level < maxLevel)
        {
            xpToNextLevel += xpStepPerLevel;
        }

        LevelUpManager manager = FindFirstObjectByType<LevelUpManager>();

        if (manager != null)
        {
            manager.OpenLevelUp(this);
        }
    }

    public void AddKill()
    {
        totalKills++;
    }

    public void IncreaseMaxHealth(int amount)
    {
        maxHealth += amount;
        currentHealth += amount;

        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
    }

    public void Heal(int amount)
    {
        currentHealth += amount;

        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
    }

    public void IncreaseDamage(int amount)
    {
        bonusDamage += amount;
    }

    public void IncreaseMoveSpeed(float amount)
    {
        bonusMoveSpeed += amount;
    }

    public void IncreaseAttackRange(float amount)
    {
        bonusAttackRange += amount;
    }

    public void ReduceAttackCooldown(float amount)
    {
        bonusAttackCooldownReduction += amount;
    }

    void Die()
    {
        GameOverManager manager = FindFirstObjectByType<GameOverManager>();

        if (manager != null)
        {
            manager.ShowGameOver();
        }
    }

    public float GetXPPercent()
    {
        if (level >= maxLevel)
        {
            return 1f;
        }

        return (float)currentXP / xpToNextLevel;
    }
}
