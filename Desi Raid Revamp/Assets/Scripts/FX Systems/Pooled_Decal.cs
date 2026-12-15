using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

public class Pooled_Decal : MonoBehaviour
{
    [SerializeField] private float decal_lifetime = 10f;

    private IObjectPool<GameObject> pool;
    private Coroutine releaseRoutine;

    public void SetPool(IObjectPool<GameObject> targetPool)
    {
        pool = targetPool;
    }

    private void OnEnable()
    {
        if (pool != null)
        {
            releaseRoutine = StartCoroutine(ReleaseAfterDelay());
        }
    }

    private void OnDisable()
    {
        if (releaseRoutine != null)
        {
            StopCoroutine(releaseRoutine);
            releaseRoutine = null;
        }
    }

    private IEnumerator ReleaseAfterDelay()
    {
        yield return new WaitForSeconds(decal_lifetime);
        Debug.Log($"Releasing from pool.");
        pool?.Release(gameObject);
    }
}