using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject[] enemyPrefabs;
    public Transform[] spawnLocations;

    private bool gameOver = false;
    public TextMeshProUGUI resultText;

    private void Start()
    {
        if (resultText == null || enemyPrefabs == null || enemyPrefabs.Length == 0 ||
            spawnLocations == null || spawnLocations.Length == 0)
        {
            Debug.LogError(gameObject.name + ": GameManager has a missing reference, no enemy prefabs or no spawn locations");
            enabled = false;
            return;
        }

        resultText.gameObject.SetActive(false);

        Transform spawnPoint = spawnLocations[Random.Range(0, spawnLocations.Length)];
        if (spawnPoint == null)
        {
            Debug.LogError(gameObject.name + ": one of the spawn locations is empty");
            enabled = false;
            return;
        }

        GameObject prefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
        if (prefab == null)
        {
            Debug.LogError(gameObject.name + ": one of the enemy prefabs is empty");
            enabled = false;
            return;
        }

        GameObject enemy = Instantiate(prefab, spawnPoint.position, Quaternion.identity);
        HealthAndDamage enemyHealth = enemy.GetComponent<HealthAndDamage>();

        if (enemyHealth == null)
        {
            Debug.LogError(gameObject.name + ": the enemy prefab has no HealthAndDamage");
            enabled = false;
            return;
        }

        enemyHealth.whenDie.AddListener(PlayerWon);
    }

    private void PlayerWon()
    {
        ShowResult("You Won");
    }

    public void PlayerLost()
    {
        ShowResult("You Lose");
    }

    private void ShowResult(string message)
    {
        if (gameOver || !enabled)
        {
            return;
        }
        gameOver = true;
        resultText.text = message;
        resultText.gameObject.SetActive(true);
    }
}
