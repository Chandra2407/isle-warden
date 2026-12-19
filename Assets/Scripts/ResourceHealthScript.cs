using UnityEngine;

public class ResourceHealthScript : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float currentHealth;
    [SerializeField] private ResourceType resourceType;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if (currentHealth <= 0)
        {
            DestroyResource();
        }
    }

    private void DestroyResource()
    {
        // Base resource amount depends on max health
        int baseAmount = Mathf.Max(1, Mathf.RoundToInt(maxHealth / 10f));

        // Add randomness: 70% to 130% of the base amount
        int minAmount = Mathf.Max(1, Mathf.RoundToInt(baseAmount * 0.7f));
        int maxAmount = Mathf.Max(minAmount + 1, Mathf.RoundToInt(baseAmount * 1.3f));

        int resourceAmount = Random.Range(minAmount, maxAmount + 1);

        switch (resourceType)
        {
            case ResourceType.Wood:
                GameManagerScript.Instance.AddWood(resourceAmount);
                break;

            case ResourceType.Stone:
                GameManagerScript.Instance.AddStone(resourceAmount);
                break;
        }

        Destroy(gameObject);
    }
}

