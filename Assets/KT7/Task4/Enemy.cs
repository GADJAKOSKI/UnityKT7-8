
using TMPro;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Enemy Data")]
    public string enemyName = "Goblin";
    public int health = 100;
    public int level = 1;

    [Header("World UI")]
    public TMP_Text nameText;
    public TMP_Text healthText;
    public TMP_Text levelText;

    private void Start()
    {
        UpdateUI();
    }

    public void UpdateUI()
    {
        nameText.text = enemyName;
        healthText.text = "HP: " + health;
        levelText.text = "Level: " + level;
    }

    public void UpgradeToBoss()
    {
        enemyName = "Boss";
        level += 1;
        health *= 3;

        UpdateUI();
    }
}
