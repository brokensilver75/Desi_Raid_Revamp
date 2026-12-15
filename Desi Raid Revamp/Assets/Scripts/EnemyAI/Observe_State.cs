using UnityEngine;

public class Observe_State : IEnemy_AI_State
{
    Enemy_AI_State_Manager ai_state_manager;

    #region IEnemy_State_Implementation
    public void Enter_State(Enemy_AI_State_Manager enemy_AI_State_Manager)
    {
        ai_state_manager = enemy_AI_State_Manager;
    }

    public void Exit_State()
    {
    }

    public void Update_State()
    {
        if (ai_state_manager == null)
        {
            return;
        }
        
        float distance_to_target = Vector3.Distance(ai_state_manager.transform.position, ai_state_manager.player_object.transform.position);

        if (distance_to_target > ai_state_manager.enemy_stats_so.vision_radius)
        {
            return;
        }

        ai_state_manager.Change_State(ai_state_manager.follow_state);
    } 
    #endregion
}
