using System.Collections;
using UnityEngine;

public class EnviromentDestroyer : MonoBehaviour
{   
    private float delayTime = 1f;
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            StartCoroutine(DelayedDestroy());
        }

    }

    IEnumerator DelayedDestroy()
    {
        yield return new WaitForSeconds(delayTime);
        Destroy(transform.root.gameObject);
    }
}
