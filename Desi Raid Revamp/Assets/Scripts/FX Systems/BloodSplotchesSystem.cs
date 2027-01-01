using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
public class BloodSplotchesSystem : MonoBehaviour
{
    [Header("Reference setup")]
    [SerializeField] private ParticleSystem Particle;
    [SerializeField] private GameObject BloodDecal;
    private IObjectPool<GameObject> decal_pool;

    [Header("Blood Decal Variation")]
    [SerializeField] private float GroundBloodOffsetY;
    [SerializeField] private Vector2 ScaleRandomizer;
    private readonly List<ParticleCollisionEvent> collisionEvent = new();

    private void Awake()
    {
        decal_pool = new ObjectPool<GameObject>(
            createFunc: Create_Decal,
            actionOnGet: decal => decal.SetActive(true),
            actionOnRelease: decal => decal.SetActive(false),
            actionOnDestroy: decal => Destroy(decal),
            collectionCheck: false,
            defaultCapacity: 30,
            maxSize: 100);
    }

    private GameObject Create_Decal()
    {
        GameObject blood_decal = Instantiate(BloodDecal);
        blood_decal.SetActive(false);

        if (blood_decal.TryGetComponent(out Pooled_Decal pooled_decal))
        {
            pooled_decal.SetPool(decal_pool);
        }

        return blood_decal;
    }

    private void OnParticleCollision(GameObject other)
    {
        Vector3 spawnPos;
        Quaternion spawn_rotation;
        int eventNumber = Particle.GetCollisionEvents(other, collisionEvent);
        for (int i = 0; i < eventNumber; i++)
        {
            ParticleCollisionEvent collision = collisionEvent[i];
            GameObject blood = /*decal_pool.Get();*/Instantiate(BloodDecal);

            if (other.CompareTag("Untagged"))
            {
                spawnPos = new Vector3(collision.intersection.x, GroundBloodOffsetY, collision.intersection.z);
                spawn_rotation = Quaternion.Euler(90f, Random.Range(0, 360), 0f);
            }
            else
            {
                float angleY = (Mathf.Atan2(collision.normal.x, collision.normal.z) * Mathf.Rad2Deg) + 180;
                spawnPos = collision.intersection;
                spawn_rotation = Quaternion.Euler(0f, angleY, 0f);
            }

            blood.transform.SetPositionAndRotation(spawnPos, spawn_rotation);
            float Randomscale = Random.Range(ScaleRandomizer.x, ScaleRandomizer.y);
            blood.transform.localScale = new Vector3(3f * Randomscale, 3f * Randomscale, 1f);
        }
    }

    public ParticleSystem GetParticleSystem()
    {
        return Particle;
    }
}
