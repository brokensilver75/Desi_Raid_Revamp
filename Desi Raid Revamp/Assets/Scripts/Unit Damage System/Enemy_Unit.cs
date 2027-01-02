using TMPro;
using UnityEngine;
using UnityEngine.VFX;

public class Enemy_Unit : Unit
{
    [SerializeField] private TextMeshProUGUI health_text;

    [Header("BLOOD SYSYTEM")]
    [SerializeField] private VisualEffect blood_effect;
    [SerializeField] private BloodSplotchesSystem blood_splotches_system;
    [SerializeField] private CapsuleCollider unit_collider;

    private void Start()
    {
        health_text.SetText(max_health.ToString());
    }

    public override void Take_Damage(float damage)
    {
        base.Take_Damage(damage);
        //Debug.Log($"[Enemy_Unit] Enemy unit took {damage} damage. Current health: {current_health}");
        health_text.SetText(current_health.ToString());
    }

    public override void Die()
    {
        //Debug.Log($"[Enemy_Unit] Enemy unit has died.");
        gameObject.SetActive(false); // Deactivate the enemy unit instead of destroying it
    }

    public override void Show_Blood(Vector3 impact_point, Vector3 bullet_direction)
    {
        base.Show_Blood(impact_point, bullet_direction);

        if (unit_collider == null)
        {
            if (!TryGetComponent(out unit_collider))
            {
                Debug.LogWarning("[Training Dummy] CapsuleCollider component not found on the GameObject.");
                return;                
            }
        }

        if (blood_effect != null)
        {
            Vector3 blood_splash_point = impact_point + (unit_collider.radius * bullet_direction);
            blood_effect.gameObject.SetActive(true);
            blood_effect.transform.position = blood_splash_point;
            blood_effect.transform.forward = bullet_direction;

            blood_splotches_system.transform.position = blood_splash_point;
            blood_splotches_system.transform.forward = bullet_direction;

            blood_splotches_system.GetParticleSystem().Play();
            blood_effect.Play();
        }

        else
        {
            Debug.LogWarning("[Training Dummy] Blood effect is not assigned in the inspector.");
        }
    }
}
