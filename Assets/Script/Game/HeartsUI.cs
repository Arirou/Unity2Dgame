using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class HeartsUI : MonoBehaviour
{
    public GameObject heartPrefab;
    public Transform container;

    private List<GameObject> hearts = new List<GameObject>();
    private PlayerStats playerStats;
    private bool heartsCreated = false;

    void Update()
    {
        if (playerStats == null)
        {
            FindPlayer();
            return;
        }

        if (!heartsCreated)
        {
            CreateHearts();
        }

        UpdateHearts();
    }

    void FindPlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            playerStats = player.GetComponent<PlayerStats>();
        }
    }

    void CreateHearts()
    {
        if (heartPrefab == null || container == null || playerStats == null)
        {
            return;
        }

        foreach (Transform child in container)
        {
            Destroy(child.gameObject);
        }

        hearts.Clear();

        for (int i = 0; i < playerStats.maxHealth; i++)
        {
            GameObject heart = Instantiate(heartPrefab, container);
            hearts.Add(heart);
        }

        heartsCreated = true;
    }

    void UpdateHearts()
    {
        for (int i = 0; i < hearts.Count; i++)
        {
            if (hearts[i] != null)
            {
                hearts[i].SetActive(i < playerStats.currentHealth);
            }
        }
    }
}