using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelUpManager : MonoBehaviour
{
    public GameObject levelUpPanel;

    public Button choiceButton1;
    public Button choiceButton2;
    public Button choiceButton3;

    public TextMeshProUGUI choiceText1;
    public TextMeshProUGUI choiceText2;
    public TextMeshProUGUI choiceText3;

    private PlayerStats currentPlayer;

    private List<UpgradeOption> currentOptions = new List<UpgradeOption>();

    void Start()
    {
        if (levelUpPanel != null)
        {
            levelUpPanel.SetActive(false);
        }
    }

    public void OpenLevelUp(PlayerStats player)
    {
        currentPlayer = player;
        Time.timeScale = 0f;

        if (levelUpPanel != null)
        {
            levelUpPanel.SetActive(true);
        }

        GenerateChoices();
        RefreshButtons();
    }

    void GenerateChoices()
    {
        currentOptions.Clear();

        List<UpgradeOption> allOptions = new List<UpgradeOption>
        {
            new UpgradeOption("Damage +1", p => p.IncreaseDamage(1)),
            new UpgradeOption("Max HP +1", p => p.IncreaseMaxHealth(1)),
            new UpgradeOption("Heal +1", p => p.Heal(1)),
            new UpgradeOption("Move Speed +0.5", p => p.IncreaseMoveSpeed(0.5f)),
            new UpgradeOption("Attack Range +0.5", p => p.IncreaseAttackRange(0.5f)),
            new UpgradeOption("Cooldown -0.1", p => p.ReduceAttackCooldown(0.1f))
        };

        while (currentOptions.Count < 3 && allOptions.Count > 0)
        {
            int randomIndex = Random.Range(0, allOptions.Count);
            currentOptions.Add(allOptions[randomIndex]);
            allOptions.RemoveAt(randomIndex);
        }
    }

    void RefreshButtons()
    {
        if (currentOptions.Count < 3)
        {
            return;
        }

        choiceText1.text = currentOptions[0].label;
        choiceText2.text = currentOptions[1].label;
        choiceText3.text = currentOptions[2].label;

        choiceButton1.onClick.RemoveAllListeners();
        choiceButton2.onClick.RemoveAllListeners();
        choiceButton3.onClick.RemoveAllListeners();

        choiceButton1.onClick.AddListener(() => SelectUpgrade(0));
        choiceButton2.onClick.AddListener(() => SelectUpgrade(1));
        choiceButton3.onClick.AddListener(() => SelectUpgrade(2));
    }

    void SelectUpgrade(int index)
    {
        if (currentPlayer == null || index < 0 || index >= currentOptions.Count)
        {
            return;
        }

        currentOptions[index].Apply(currentPlayer);

        if (levelUpPanel != null)
        {
            levelUpPanel.SetActive(false);
        }

        Time.timeScale = 1f;
    }
}
