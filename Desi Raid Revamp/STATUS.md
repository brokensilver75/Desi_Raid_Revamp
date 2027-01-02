# Desi Raid Revamp — At-a-Glance Project Status

> **Purpose:** Quick-start reference for resuming development after time away.  
> **Engine:** Unity `6000.3.11f1` (URP `17.3.0`) | **Last Updated:** 2027-01-02

---

## 1. 30-Second Orientation

* **Core Scenes (`Assets/Scenes/`):**
  * `GameScene_Combat.unity` — Primary combat testing / level play scene.
  * `GameScene_Gym.unity` — Feature showcase & testing gym (gun placement, bullet path LineRenderer, isolated mechanics).
  * `GameScene_Hub.unity` — Hub scene (hub movement logic is currently commented out).
  * `PlayerScene.unity` — Isolated player setup/testing scene.
* **Startup Flow:**
  1. `Game_Manager.Start()` sets the initial `GameState` via `GameStateManager.ChangeGameState(level_game_state)` and flips `game_manager_initialized = true`.
  2. `CameraManager` and `Player_Controller_Combat` wait on `Game_Manager.game_manager_initialized` before initializing.
* **Weapon Archetypes (`Ammo_Type`):** `KATTA` (0), `ASSAULT` (1), `SHOTTY` (2).

---

## 2. System Readiness Board

| System | Status | What Works Today | What's Missing / Broken | Key Files |
|---|---|---|---|---|
| **Game State & Camera** | 🟡 Partial | `GameStateManager` broadcasts state changes; `CameraManager` toggles Cinemachine cameras; `Player_Unit.Die()` triggers `GameState.GAME_OVER`; `Player_Controller_Combat` and `Enemy_AI_State_Manager` both subscribe/unsubscribe to `On_Game_State_Changed`. | `HUB_PLAY` player movement is commented out. | `Game_Manager.cs`, `GameStateManager.cs`, `CameraManager.cs` |
| **Player Movement & Aim** | 🟡 Partial | Top-down movement (`CharacterController`), mouse aim rotation, and scroll weapon switching work in `LEVEL_PLAY`. | Mouse raycast runs in `FixedUpdate` (50Hz jitter risk) using `Camera.main`; `AimPLayer()` has no zero-vector guard if raycast fails; Hub camera-relative movement is commented out. | `Player_Controller_Combat.cs`, `Mouse_Input.cs` |
| **Animation & IK** | ⚪ Deferred | Intentionally removed (`Player_Animation_Controller.cs`, `Player_IK_Controller.cs`, and grip/animator hooks in `Gun.cs` / `Gun_Selector.cs` / `Player_Controller_Combat.cs`) to be rebuilt from scratch later. | Re-implement animation & IK system when ready. | — |
| **Weapons & Pooling** | 🟢 Working | `Gun_SO` & `Bullet_SO` data assets; `ObjectPool<Bullet_Behaviour>` (30 default / 100 max); Semi/Full/Burst/Single fire modes; muzzle flash VFX; safe `Gun_Selector.Init()` loop; safe `Weapon_Pickup` instantiation; consolidated `Gun.Refill()`. | *(Arcade direct-to-magazine ammo confirmed — no reload loop needed.)* | `Gun.cs`, `Gun_Selector.cs`, `Gun_SO.cs`, `Weapon_Pickup.cs` |
| **Ballistics & Impacts** | 🟡 Partial | Raycast-based flight, `Handle_Impact(RaycastHit)`, `Armor_Piercing_Bullet` (`PIERCING_OFFSET`), and `Ricochet_Bullet` (`hit.normal` reflection + `BOUNCE_OFFSET`) all implemented; legacy `Handle_Impact(Collider)` removed. | **VFX stubbed:** `Impact_Config_SO` & `Bullet_Impact_Manager` are not wired. | `Bullet_Behaviour.cs`, `Armor_Piercing_Bullet.cs`, `Ricochet_Bullet.cs`, `Bullet_Impact_Manager.cs` |
| **Ammo Pickups** | 🟢 Working | `Ammo_Box` (single type) and `Ammo_Cache` (full refill) trigger refills via `Player_External_Ammo_Handler`. | Refills magazine directly (arcade style). | `Ammo_Box.cs`, `Ammo_Cache.cs`, `Player_External_Ammo_Handler.cs` |
| **Unit Damage & Blood FX** | 🟢 Working | Polymorphic `Unit` damage via `Try_Damage_Unit(RaycastHit)`; `Enemy_Unit` (world-space HP text + `Show_Blood`), `Player_Unit` (`Die()` → `GameStateManager.ChangeGameState(GameState.GAME_OVER)`), `Training_Dummy_Unit` (damage counter + blood VFX); `BloodSplotchesSystem` uses `CompareTag("Untagged")` and `ObjectPool<GameObject>` with `Pooled_Decal` timed auto-release. | — | `Unit.cs`, `Enemy_Unit.cs`, `Player_Unit.cs`, `Training_Dummy_Unit.cs`, `BloodSplotchesSystem.cs`, `Pooled_Decal.cs` |
| **Enemy AI** | 🟢 Working | Decoupled FSM (`OBSERVE` → `FOLLOW` ↔ `ATTACK`, plus `OVER` → `Empty_State` on `GAME_OVER`); `Handle_State_Transitions()` runs in `Update()` with null guards; `Follow_State` applies `move_speed` and zero-vector look guard; `Attack_State` stops `navmesh_agent`, rotates toward player every frame, and fires `enemy_gun` on `shoot_delay` using `Gun_SO.effective_range`; `Gun.Shoot()` skips ammo reduction when tagged `"Enemy"`. *(Permanent aggro once spotted by design.)* | Ensure enemy `Gun` GameObjects are tagged `"Enemy"` in the Inspector; optionally move `Set_Ignore_Layer_Mask` to `Enter_State()`. | `Enemy_AI_State_Manager.cs`, `Enemy_AI_State_ID.cs`, `Observe_State.cs`, `Follow_State.cs`, `Attack_State.cs`, `Empty_State.cs`, `Enemy_AI_Stats_SO.cs`, `Gun.cs` |

---

## 3. Master Bug & Improvement Checklist

Use this checklist to pick **one small, complete task** per work session:

### Phase 1: Fix Broken Mechanics (Do First)
- [x] **Pass `RaycastHit` into `Handle_Impact(RaycastHit hit)`** in `Bullet_Behaviour.cs` so `Ricochet_Bullet` uses `hit.normal` directly without a second raycast (`BOUNCE_OFFSET = 0.01f`).
- [x] **Advance `Armor_Piercing_Bullet` past the hit point** (`transform.position = hit.point + (transform.forward * PIERCING_OFFSET)`) so it doesn't burn all penetrations on the same collider.
- [x] **Fix `Gun_Selector.Init()` loop** (`for (int i = 0; i < gun_prefabs.Length; i++)`) to prevent `IndexOutOfRangeException`.
- [x] **Instantiate or detach world instances in `Weapon_Pickup.cs`** instead of reparenting a project prefab asset directly.

### Phase 2: Clean Up & Decouple (Quick Wins)
- [x] **Replace concrete unit checks in bullets** with polymorphic `Unit` via `Try_Damage_Unit(RaycastHit hit)` in `Bullet_Behaviour.cs`.
- [x] **Remove unused legacy `Handle_Impact(Collider other)` overload** from `Bullet_Behaviour.cs`.
- [x] **Remove remaining per-frame `Debug.Log`** in `Observe_State.cs` (`Follow_State.cs` and combat/unit logs also cleaned up).
- [x] **Delete remaining duplicate file:** `Player_Combat_Animation_Controller.cs` (`CameraStates.cs` has been deleted).
- [x] **Consolidate `Gun.Refill()` and `Gun.Add_Ammo()`** into one method (`Refill`).
- [x] **Pool `BloodDecal` objects in `BloodSplotchesSystem.cs`** (`ObjectPool<GameObject>` + `Pooled_Decal.cs` timed auto-release + `CompareTag("Untagged")`).
- [x] **Fix `Player_External__Ammo_Handler.cs`** filename typo (renamed to `Player_External_Ammo_Handler.cs`).

### Phase 3: Gameplay Loop & Gym Showcase (Active)
- [x] **Call `Handle_State_Transitions()` in `Enemy_AI_State_Manager.Update()`** (with null guards) and implement `Attack_State` + `FOLLOW <-> ATTACK` transitions using `Gun_SO.effective_range`.
- [x] **Polish Enemy Combat AI:** fixed double assignment in `Attack_State.cs`, applied `Enemy_AI_Stats_SO.move_speed` to `NavMeshAgent.speed` in `Follow_State.Enter_State()`, added `"Enemy"` tag infinite ammo in `Gun.Shoot()`, and added `Empty_State` (`Enemy_AI_State_ID.OVER`) on `GAME_OVER`.
- [x] **Wire `GameState.GAME_OVER` handling in Player & Enemy AI:** `Player_Controller_Combat` and `Enemy_AI_State_Manager` now subscribe/unsubscribe cleanly to `GameStateManager.On_Game_State_Changed`.
- [x] **Fix 2 quick regressions:** `Player_Unit.Die()` now calls `GameStateManager.ChangeGameState(GameState.GAME_OVER)` directly (removing the static event leak), and `Enemy_Unit.Show_Blood()` now uses `if (!TryGetComponent(out unit_collider))`.
- [x] **Gym Feature 1 — Gun Placement in Player's Hands:** positioned & oriented all player guns under `Weapon_Socket` (`mixamorig:RightHand`) with tuned `Gun_SO.equip_position` / `equip_rotation` (`Katta_Regular_SO`, `Katta_Ricochet_SO`, `Katta_AP_SO`, `AK74_Regular_SO`).
- [ ] **Gym Feature 2 — Bullet Path `LineRenderer`:** visualize bullet trajectory from the gun (including ricochet bounces & AP penetration paths).
- [ ] **Gym Feature 3 — Construct `GameScene_Gym`:** build dedicated showcase stations for each mechanic (standard, ricochet, AP, AI states, pickups, blood FX).
- [ ] **Move mouse aiming raycast to `Update()`** with cached `Camera` and a ground `Plane` fallback.
- [ ] **Wire `Impact_Config_SO` + `Bullet_Impact_Manager`** (pooled surface VFX on hit).

---

## 4. Session Resume Protocol (For Returning After Long Breaks)
1. **Check the checkboxes above** to see the last completed milestone.
2. **Pick 1 checkbox only** for your current session—keep changes scoped to 1–2 scripts so you leave the project in a compiling, playable state.
3. **Verify in `GameScene_Combat.unity`** before wrapping up, and check off the item here.
