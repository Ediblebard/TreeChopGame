
using UnityEngine;

public class Tree : MonoBehaviour
{
    [Header("Tree Stats")]
    [SerializeField, Min(1)] private int maxHealth = 3;

    [Header("Harvesting")]
    [SerializeField] private GameObject logPrefab;
    [SerializeField] private Transform logSpawnPoint;

    private int currentHealth;
    private bool isHarvested;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void Chop(int damage)
    {
        if (isHarvested || damage <= 0)
            return;

        if (logPrefab == null || logSpawnPoint == null)
        {
            Debug.LogError("Tree harvest references are missing!", this);
            return;
        }

        currentHealth = Mathf.Max(0, currentHealth - damage);

        Debug.Log($"Tree health: {currentHealth}/{maxHealth}");

        if (currentHealth == 0)
        {
            Harvest();
        }
    }

    private void Harvest()
    {
        isHarvested = true;

        Vector3 spawnPosition = logSpawnPoint.position;
        Quaternion spawnRotation = logSpawnPoint.rotation;

        gameObject.SetActive(false);

        Instantiate(logPrefab, spawnPosition, spawnRotation);

        Debug.Log("Timber! Tree harvested.");

        Destroy(gameObject);
    }
}
