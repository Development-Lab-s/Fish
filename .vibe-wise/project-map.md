# Project Map

## Purpose
Mobile fishing game (Unity 6000.3.20f1, URP, 2D packages). Phone sensors (gyro/attitude) and touch drive casting/fishing. Two work areas: `Assets/Works/RYU` (player/FSM/input), `Assets/Works/BK` (fish data/spawn).

## Requirements
Source: web prototype https://handam1008.github.io/sonmat/ ("손맛 낚시", reservoir fishing, "phone is the rod", portrait only). Only ~540 chars of text extracted (page may be JS-rendered); details beyond this unknown.
- Sensor calibration: hold phone upright facing player, stay still briefly.
- Cast: hold touch, pull back to aim, swing forward, release.
- Wait: small taps = nibble; big "thud" = bite.
- Hook set: lift phone sharply on the thud.
- Fight: turn reel toward green arc (right=CW, left=CCW) until escape gauge reaches 0.
- Meta: money (원), rank (초보 낚시꾼), fish tank 0/5, shop, collection (도감).
- Camera photo mode: hold phone in one hand, bring other hand to fish tail (dotted circle); retake, save/share. Likely why MediaPipe is in the project (unconfirmed).
- Earphones recommended (water/drag sounds). Fail rules, numbers, fish/region data: not in the page.

## Components
- FishingController (`Works/RYU/Script/FSM/FishingController.cs`): MonoBehaviour, owns StateMachine, ticks current state in Update. Requires SensorController.
- StateMachine (`FSM/StateMachine.cs`): dictionary of State -> AbstractGameState; Init/ChangeState; updates UIManager state text.
- States (`FSM/States/`): Idle, Aiming, WaitBite, MiniGame, Catch (older Charging/Cast/Flying/... states deleted in working tree).
- SensorController (`Script/SensorController.cs`): reads PlayerInputSO (gyro, attitude, touch), computes Angle.
- PlayerInputSO (`Script/PlayerInput/PlayerInputSO.cs`), Controls.inputactions (Input System 1.19).
- UIManager, Vibration, EventChannel (GameEventSO/Listener), Timer service.
- DevLib: ServiceLocator (audio), SoundSystem.
- BK: AbstractFish, FishDataSO, SpawnTableSO, RegionDataSO, PlayerSaveSO, CatchType/FishGrade enums.
- MediaPipe package present (use unknown).

## Main Flow
Input devices -> PlayerInputSO -> SensorController(Angle, touch) -> FishingController.Update -> StateMachine.CurrentState.UpdateState
Idle -> Aiming -> WaitBite -> MiniGame -> Catch (transitions/ fail paths: ?)
BK fish data/spawn <-> fishing FSM: ?

## Data and Trust Boundaries
ScriptableObjects for data; PlayerSaveSO persistence mechanism: unknown.

## Build and Deployment
Unity Editor; Android likely (logcat package). Not verified.

## Constraints
- Project submission deadline: ~2026-12-17 (3 weeks from 2026-11-26). Prioritize working features over refactors.

## Unknowns
- FishingController references `OnCast`/`OnFailed` events that are not declared (observed 2026-11-26; working tree mid-refactor).
- How BK fish systems connect to the FSM.
