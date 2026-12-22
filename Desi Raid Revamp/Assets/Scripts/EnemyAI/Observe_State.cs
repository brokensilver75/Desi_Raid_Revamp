using UnityEngine;

public class Observe_State : IEnemy_AI_State
{
    Enemy_AI_State_Manager ai_state_manager;

    #region IEnemy_State_Implementation
    public void Enter_State(Enemy_AI_State_Manager enemy_AI_State_Manager)
    {
        
    }

    public void Exit_State()
    {
    }

    public void Update_State()
    {
    } 
    #endregion
}
