using UnityEngine;

public class Weapon_Pickup : MonoBehaviour
{
    [SerializeField] GameObject gun_prefab;

    private void Start()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (other.TryGetComponent(out Gun_Selector gun_Selector))
            {
                if (gun_prefab != null && gun_prefab.TryGetComponent(out Gun _))
                {
                    GameObject spawned_gun = Instantiate(gun_prefab, gun_Selector.transform);
                    spawned_gun.SetActive(false);

                    Gun gun_component = spawned_gun.GetComponent<Gun>();
                    gun_Selector.Assign_Slots(gun_component, Equipment_Slots.SECONDARY_SLOT);
                    gameObject.SetActive(false);
                }
            } 
        }
    }
}
