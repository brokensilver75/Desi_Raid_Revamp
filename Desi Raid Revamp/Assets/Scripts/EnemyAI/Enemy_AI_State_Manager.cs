using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Enemy_AI_State_Manager : MonoBehaviour
{
    [Header("Data and Stats")]
    [SerializeField] public Enemy_AI_Stats_SO enemy_stats_so;
    [SerializeField] public NavMeshAgent navmesh_agent;
    [SerializeField] public GameObject player_object;
    [Space(20)]


    [Header("AI States")]
    public Dictionary<Enemy_AI_State_ID, IEnemy_AI_State> enemy_states;
    IEnemy_AI_State current_state;
    Enemy_AI_State_ID current_state_id;
    [Space(20)]

    [Header("Enemy Gun")]
    public Gun enemy_gun;

    public LayerMask self_layer_mask;


    void Awake()
    {
        enemy_states = new Dictionary<Enemy_AI_State_ID, IEnemy_AI_State>
        {
            { Enemy_AI_State_ID.OBSERVE, new Observe_State() },
            { Enemy_AI_State_ID.FOLLOW, new Follow_State() },
            { Enemy_AI_State_ID.ATTACK, new Attack_State() },
            { Enemy_AI_State_ID.OVER, new Empty_State() }
        };

        if (!TryGetComponent(out navmesh_agent))
        {
            Debug.LogError($"[Enemy_AI_State_Manager] Enemy Unit Missing Navmesh Agent.");
        }

        GameStateManager.On_Game_State_Changed += On_Game_Over;
    }

    private void On_Game_Over(GameState state)
    {
        if (state == GameState.GAME_OVER)
        {
            Change_State(Enemy_AI_State_ID.OVER);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Change_State(Enemy_AI_State_ID.OBSERVE);
    }

    // Update is called once per frame
    void Update()
    {
        Handle_State_Transitions();
        if (current_state != null)
        {
            current_state.Update_State();
        }
    }

    private void OnDisable()
    {
        GameStateManager.On_Game_State_Changed -= On_Game_Over;
    }

    private void OnDestroy()
    {
        GameStateManager.On_Game_State_Changed -= On_Game_Over;
    }

    public void Change_State(Enemy_AI_State_ID next_state_id)
    {
        if (!enemy_states.TryGetValue(next_state_id, out IEnemy_AI_State next_state))
        {
            return;
        }

        if (current_state == next_state)
        {
            return;
        }

        if (current_state != null)
        {
            current_state.Exit_State();
        }

        current_state = next_state;
        current_state_id = next_state_id;
        current_state.Enter_State(this);
    }

    public void Handle_State_Transitions()
    {
        #region Null Guards
        if (player_object == null)
        {
            Debug.LogError($"[Enemy_AI_State_Manager] Player Object is null");
            return;
        }

        if (enemy_stats_so == null)
        {
            Debug.LogError($"[Enemy_AI_State_Manager] Enemy Stats Scriptable Object is null");
            return;
        }
        #endregion
        float distance_to_target = Vector3.Distance(transform.position, player_object.transform.position);

        switch (current_state_id)
        {
            case Enemy_AI_State_ID.OBSERVE:
                if (distance_to_target < enemy_stats_so.vision_radius)
                {
                    Change_State(Enemy_AI_State_ID.FOLLOW);
                }
                break;
            case Enemy_AI_State_ID.FOLLOW:
                if (enemy_gun != null)
                {
                    if (distance_to_target <= enemy_gun.Get_Gun_Config().effective_range)
                    {
                        navmesh_agent.isStopped = true;
                        Change_State(Enemy_AI_State_ID.ATTACK);
                    }
                }

                break;
            case Enemy_AI_State_ID.ATTACK:
                if (distance_to_target > enemy_gun.Get_Gun_Config().effective_range)
                {
                    Change_State(Enemy_AI_State_ID.FOLLOW);
                }
                break;
            case Enemy_AI_State_ID.OVER:
                break;
            default:
                break;
        }

    }

}
