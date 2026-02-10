using UnityEngine;

public class EnviromentSpawner : MonoBehaviour
{
    public GameObject enviromentPrefab;

    private bool hasSpawned = false;
    private void OnTriggerEnter(Collider other)
    {
        if (hasSpawned) return;
        if (!other.CompareTag("Player")) return;

        var segment = GetComponentInParent<EnviromentSegment>();
        if (segment == null || segment.spawnPoint == null)
        {
            Debug.LogError("EnviromentSegment or spawnPoint is not assigned.");
            return;
        }

        Instantiate(enviromentPrefab,
                    segment.spawnPoint.position, 
                    segment.spawnPoint.rotation);
       
        hasSpawned = true;
    }
}
