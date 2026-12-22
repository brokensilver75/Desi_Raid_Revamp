using UnityEngine;
using UnityEngine.AI;

public class Follow_State : IEnemy_AI_State
{
    Enemy_AI_State_Manager ai_state_manager;

    #region IEnemy_AI_State Implementation
    public void Enter_State(Enemy_AI_State_Manager enemy_AI_State_Manager)
    {
        ai_state_manager = enemy_AI_State_Manager;
        ai_state_manager.navmesh_agent.isStopped = false;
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
        
        Transform enemy_transform = ai_state_manager.transform;
        
        NavMeshAgent enemy_navmesh_agent = ai_state_manager.navmesh_agent;
        
        Vector3 direction = (ai_state_manager.player_object.transform.position - enemy_transform.position).normalized;
        
        Vector3 look_direction = new Vector3(direction.x, 0, direction.z);

        if (look_direction != Vector3.zero)
        {
            enemy_transform.forward = look_direction;
        }

        
        if (enemy_navmesh_agent != null)
        {
            enemy_navmesh_agent.destination = ai_state_manager.player_object.transform.position;
        }

        else
        {
            Debug.LogError($"[Follow_State] Enemy Navmesh Agent is null!");
        }    
    }    
    #endregion
}
