public class Empty_State : IEnemy_AI_State
{
    private Enemy_AI_State_Manager ai_state_manager;
    #region IEnemy_State_Implementation
    public void Enter_State(Enemy_AI_State_Manager enemy_ai_state_manager)
    {
        ai_state_manager = enemy_ai_state_manager;
        ai_state_manager.navmesh_agent.isStopped = true;
        ai_state_manager.navmesh_agent.ResetPath();
    }

    public void Exit_State()
    {
        return;
    }

    public void Update_State()
    {
        return;
    }
    #endregion   throw new System.NotImplementedException();
}
