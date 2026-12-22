using UnityEngine;

public class Attack_State : IEnemy_AI_State
{
    Enemy_AI_State_Manager ai_state_manager;
    float time_since_attack;

    #region IEnemy_State_Implementation
    public void Enter_State(Enemy_AI_State_Manager enemy_ai_state_manager)
    {
        ai_state_manager = enemy_ai_state_manager;
        time_since_attack = ai_state_manager.enemy_stats_so.shoot_delay;
    }

    public void Exit_State()
    {
        time_since_attack = ai_state_manager.enemy_stats_so.shoot_delay;
    }

    public void Update_State()
    {
        if (time_since_attack <= 0)
        {
            ai_state_manager.enemy_gun.Set_Ignore_Layer_Mask(ai_state_manager.self_layer_mask);
            ai_state_manager.navmesh_agent.isStopped = true;

            Transform enemy_transform = ai_state_manager.transform;
            Vector3 direction = (ai_state_manager.player_object.transform.position - enemy_transform.position).normalized;

            Vector3 look_direction = new Vector3(direction.x, 0, direction.z);

            if (look_direction != Vector3.zero)
            {
                enemy_transform.forward = look_direction;
            }

            ai_state_manager.enemy_gun.Shoot();
            time_since_attack = time_since_attack = ai_state_manager.enemy_stats_so.shoot_delay;
        }

        time_since_attack -= Time.deltaTime;
    }
    #endregion
}
