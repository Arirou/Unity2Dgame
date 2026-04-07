using TMPro;
using UnityEngine;

public class GameUI : MonoBehaviour
{
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI killLevelText;

    private PlayerStats playerStats;
    private float timer;

    void Update()
    {
        if (playerStats == null)
        {
            FindPlayer();
            return;
        }

        timer += Time.deltaTime;

        UpdateTimer();
        UpdateLevelAndXP();
    }

    void FindPlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            playerStats = player.GetComponent<PlayerStats>();
        }
    }

    void UpdateTimer()
    {
        if (timerText == null) return;

        int minutes = Mathf.FloorToInt(timer / 60f);
        int seconds = Mathf.FloorToInt(timer % 60f);

        timerText.text = "Time: " + minutes.ToString("00") + ":" + seconds.ToString("00");
    }

    void UpdateLevelAndXP()
    {
        if (killLevelText == null || playerStats == null) return;

        if (playerStats.level >= playerStats.maxLevel)
        {
            killLevelText.text = "Lvl MAX - Kills: " + playerStats.totalKills;
        }
        else
        {
            killLevelText.text =
                "Lvl " + playerStats.level +
                " | XP: " + playerStats.currentXP + "/" + playerStats.xpToNextLevel +
                " | Kills: " + playerStats.totalKills;
        }
    }
}