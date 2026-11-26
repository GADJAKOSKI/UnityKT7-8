
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EnemyChanger : MonoBehaviour
{
    [Header("Input Fields")]
    public TMP_InputField healthInput;
    public TMP_InputField levelInput;
    public TMP_InputField nameInput;

    private Enemy[] enemies;

    private void Start()
    {
        enemies = FindObjectsByType<Enemy>();
    }

    public void FilterByHealth()
    {
        if (!int.TryParse(healthInput.text, out int value))
        {
            Debug.LogWarning("Введите корректное значение здоровья.");
            return;
        }

        foreach (Enemy enemy in enemies)
        {
            enemy.gameObject.SetActive(enemy.health > value);
        }
    }

    public void FilterByLevel()
    {
        if (!int.TryParse(levelInput.text, out int value))
        {
            Debug.LogWarning("Введите корректный уровень.");
            return;
        }

        foreach (Enemy enemy in enemies)
        {
            enemy.gameObject.SetActive(enemy.level == value);
        }
    }

    public void ResetEnemies()
    {
        foreach (Enemy enemy in enemies)
        {
            enemy.gameObject.SetActive(true);
        }
    }

    public void UpgradeByName()
    {
        string targetName = nameInput.text.Trim();

        if (string.IsNullOrEmpty(targetName))
        {
            Debug.LogWarning("Введите имя юнита.");
            return;
        }

        int upgradedCount = 0;

        foreach (Enemy enemy in enemies)
        {
            if (enemy.enemyName == targetName)
            {
                enemy.UpgradeToBoss();
                upgradedCount++;
            }
        }

        Debug.Log("Улучшено юнитов: " + upgradedCount);
    }
}
