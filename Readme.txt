Tower Defence Case Study
⚠️ Usage Note
This repository is prepared exclusively for a KFA Entertainment case study.
It may not be used, distributed, or modified without my explicit permission.

Overview
Prototype of a Tower Defence loop built in 3D using 2D billboard sprites.
Focus: clean technical structure, scalable performance, and a simple, playable core loop.
Handles 10,000 active enemies simultaneously with smooth gameplay.
Bottleneck appears during scene load when pre-instantiating very large waves; runtime is smooth once the level starts.

Engine / Version
Unity 6 — 6000.0.42f1

Performance (measured)
Resolution: 1920×1080 (Windowed) • VSync: Off, GTX1650Ti Graphics Card, SSD Hard drive, i7 10th gen CPU

From Unity’s Stats during a 10k-enemy stress run:
Frame time: ~4–5 ms (≈ 180–220 FPS)
Sample capture: 182.3 FPS (5.5 ms)
CPU: main 5.5 ms, render thread 1.8 ms
Batches: 218 (Saved by batching: 213)
Tris/Verts: 2.5k / 3.0k
SetPass calls: 12
Shadow casters: 0
Animator components playing: 0 (custom sprite animator)

Architecture
(Planned) Global Managers
GameManager (Singleton, MainMenu): Level flow (progress/next level). Planned but not yet implemented.
SceneTransitionController (Singleton): Centralized scene list & transitions. Planned but not yet implemented.

Content Data
LevelData (ScriptableObject):
Wave count + per-wave enemy entries (type/count/stats). Assigned to WaveController.
SpriteAnimationData (ScriptableObject):
Per-animation sprite lists (Idle/Move/Attack/Death…), used by custom animators.

Wave & Pool
WaveController (MonoBehaviour):
Reads LevelData on load, spawns enemies (note: large counts extend load time).
After initialization, runs a coroutine to deploy enemies per wave.
All enemies are pool-compatible (they deactivate visuals/coroutines on return).

Current state: Pooling not yet used to recycle by WaveController—enemies are instantiated up to the total in LevelData.

Optimization note (example scenario):
If there are 5 waves × 50 enemies and they all use the same prefab (only health/damage differ), instead of spawning 250 enemies at load:
Spawn only 50 at start.
When an enemy dies or reaches the end (returns to pool), retune its stats (HP/DMG/etc.) while pooled to match the next wave’s requirements.
Re-deploy from the pool.
This shifts a small amount of work between waves (acceptable micro-hiccup) but dramatically reduces scene load time and peak allocations.

Enemy
EnemyStateController: 
States = Idle, Navigation, TakeDamage, Death.
Runs a Decision Tick (frequency: DecisionTickDuration) to drive simple loops; handles pool/board enter/exit notifications.
EnemyMovement: Requests next waypoint from a scene PathHolder and moves to it.
EnemySpriteAnimationController:
Custom sprite-swapping animator driven by SpriteAnimationData.
Avoids the overhead of thousands of Animator components—key to scaling to 10k.
EnemyVisualController: Toggles sprite renderer; hook point for VFX/shaders.
EnemyHealth: Applies damage, triggers TakeDamage/Death, uses brief I-frames (collider off) after hits.
EnemyDamageCollider: Child collider that damages Player or Base (configurable separate damage values).

Player
PlayerCharacterController: Simple WASD movement (no jump/sprint). Sets state to Navigation while moving.
PlayerStateController: Idle, Navigation, Combat, TakeDamage, Death; broadcasts state changes.
PlayerSpriteAnimationController: Same custom sprite system as enemy, plus Combat and move looping.
PlayerWeaponController: Offset attack collider that aligns to move direction; auto-attack coroutine triggers Combat at intervals.
PlayerWeaponCollider: Deals damage to enemies on trigger.
PlayerHealth: Receives damage, manages I-frames, notifies state changes; death routes to Death.

Base
BaseHealth: Holds base HP; game-over hook is scaffolded (commented) for future.

Controls
WASD — Move
Combat is auto-triggered by PlayerWeaponController at the configured interval.
Known Limitations
Load times rise when pre-instantiating very large wave counts (e.g., 10k).
WaveController currently does not recycle pooled enemies; enabling that will reduce load significantly.
Roadmap
Implement pooling recycling in WaveController.
Add GameManager and SceneTransitionController for full loop.
Optional: boss waves (5/10/15), early-call next wave, menu, SFX/VFX.