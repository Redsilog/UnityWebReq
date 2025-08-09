using System.Data.Common;
using TMPro;
using UnityEngine;

public class CurrentPlayerData : MonoBehaviour
{
    public static CurrentPlayerData Instance { get; private set; }

    public GetPlayerData getPlayerData;
    public TextMeshProUGUI playerName, health, score, position;

    public string storeName;
    public int storeHealth;
    public int storeScore;

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        UpdateUI();
    }

    public void StoreData()
    {
        if (getPlayerData.latestPlayers != null && getPlayerData.latestPlayers.Length > 0)
        {
            int lastIndex = getPlayerData.latestPlayers.Length - 1;
            var latest = getPlayerData.latestPlayers[lastIndex];

            storeName = latest.playerName;
            storeHealth = latest.playerHealth;
            storeScore = latest.score;

            transform.position = new Vector3(
                latest.playerPosition.x,
                latest.playerPosition.y,
                latest.playerPosition.z);
        }
    }

    private void UpdateUI()
    {
        playerName.SetText("Name: Player" + storeName);
        health.SetText("Health: " + storeHealth.ToString());
        score.SetText("Score: " + storeScore.ToString());
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Points"))
        {
            Destroy(collision.gameObject);
            storeScore += 20;
        }
        else if (collision.gameObject.CompareTag("HP"))
        {
            Destroy(collision.gameObject);
            storeHealth += 20;
        }
    }
}
