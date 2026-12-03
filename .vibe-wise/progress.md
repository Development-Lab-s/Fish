# Learning Progress

## Pending decision
Decision: MiniGame design. Stage: awaiting reasoning (Build checkpoint).
Learner so far: input = on-screen stick rotated (PlayerInputSO.JoystickInput Vector2); green arc initially only on right, reference point "leftmost" (meaning unclear), later moving -> must be data-driven; escape gauge rises constantly, falls when following green; success/fail by gauge; separate MonoBehaviour class driven by events (not logic inside MiniGameState).
Learner decisions (round 2): rotation angle needed (speed = skill expression, faster rotate -> faster gauge drop); timeline of green/red windows (e.g. CreateGreen(t)/CreateRed(t)); green window + rotate -> gauge down, rotate outside green -> gauge up; passive rise always; gauge starts middle, 0=success, max=fail, configurable; reference point: tutorial=left end (green from right), mid=center (both sides), late=moving; green is visual only, judgment is time-based (learner's idea). Result reported via event channel (to use the infra).
Round 3: wrong direction during green -> gauge up; result = single bool event; start = MiniGameState.Enter raises start event.
Approved with AI additions (segment direction, tuning fields, deadzone 0.5, temp WaitBite 2s auto-transition, UI out of scope). AI implemented EventChannel/SO/BoolEventSO.cs and MiniGame/ReelMiniGame.cs (compiles).
Learner edits: inlined tuning constants in ReelMiniGame (deadzone 0.5, rise 5, 0.05/0.03; plans per-fish/region values later); namespace EventChannel.SO; wrote MiniGameState (bool _clear polled in UpdateState) + WaitBite immediate ChangeState in Enter. Review found: _clear can't express "waiting" -> instant Idle on first frame; not reset; Escape not raised; `using UnityEditor` breaks builds; nested ChangeState in Enter shows wrong state text.
Learner fixed MiniGameState to decide in HandleResult (event-driven); fail path still missing ChangeState(Idle). WaitBite timer usage pending fix (null _timer, discarded deadline, IsInTime(1f)).
Hook-set design (deferred, learner decisions): random wait before "thud"; use existing angle for lift detection; lifting before thud = fail; time window after thud. Decided to keep temp auto-transition and test minigame first.
AI added MiniGame/ReelMiniGameDebug.cs (separate debug script, learner chose) and in SampleScene: Canvas/ReelDebugText (malgun SDF) + ReelMiniGame object (ReelMiniGame + Debug, playerInput wired). Scene saved. Pattern decision: per-fish patterns (delivery mechanism deferred; BK fish code will be rewritten by a friend, so don't build on BK). New requirement: yellow = bonus segment, input is lifting the phone (sensor), so it never overlaps green (can't stick-rotate and lift at once). Reel UI = rainbow/semicircle arc shape. Decided: green window starts when arc arrives at reference point; yellow = one-time lump gauge drop per yellow segment, no penalty if missed. AI explained Image Filled Radial180 + rotation concept. Open: arc travel (lead) time; arc behavior during window.
2026-12-02: learner clarified green AND red segments both keep flowing (a moving strip); added 14 rod types (moving/twin/inertia reference, elastic arc length, full circle, speed-varying flow, hidden/fog, vibration-only, gray neutral, multipliers). AI assessed current time-only model can't express most rods; proposed reconsidering spatial (position-on-arc) judgment. Learner decided: switch to spatial judgment; all 14 rods must ship; wants fast pace — AI writes most code, learner focuses on understanding structure. Awaiting: rod-variation mechanism choice (strategy composition vs enum switch). Next: reel UI.
Learner did WaitBite fix + assets + wiring. AI filled temp pattern (red1.0/greenCW1.5/red0.8/greenCW1.2), scene saved. Awaiting learner play test. (old: Learner still to: fix WaitBite (_timer null, inverted IsInTime), create Start/Result SO assets and wire to FishingController + ReelMiniGame, fill pattern.
Awaiting (old): (1) learner writes FishingController MiniGameStart/MiniGameResult props, MiniGameState (Enter raise start + subscribe result; true->Catch, false->OnFailed Escape + Idle; Exit unsubscribe), WaitBite temp transition; (2) learner explain-back of ReelMiniGame.

## Spatial reel + rods (2026-12-02)
- Learner decided: strategy pattern (composition) for rod variation, follow SOLID. Reason given: AI writes it anyway (needs a stronger interview reason; ask later).
- AI implemented: Board/ReelBoard (bands/lanes/references, pos 0..1), Strategy SOs (Reference: Fixed/Wander/Inertia; Flow: Stream/Wave/Elastic/Orbit/Static; Display: Normal/Fog/HiddenGreen/Afterimage), RodSO, ReelJudge (rotation picks lane; band at reference decides; per-reference sum = twin 2x), ReelMiniGame rewritten. 14 rod assets in Assets/Works/RYU/SO/Reel/Rods, scene uses 01_Sprout + temp pattern. Compiles, not play-tested.
- Not done: ReelView (rainbow UI), sell-price/badge rewards, vibration hookup for HiddenGreen, afterimage trail drawing.
- Explain-back pending: why strategy SOs must be stateless; how judge picks lane.

## Event channel hookup (implemented 2026-11-26)
- AI wrote SO channel files; learner wrote FishingController (OnCast/OnFailed SO properties) + AimingState Raise calls. Compiles with 0 errors.
- Learner decision: SO refs on FishingController (main owner); States call Owner.X.Raise() directly, no relay methods (avoid per-event functions; accepts SO dependency).
- Learner revealed solo dev; earlier "teammate readability" rationale now = future-self/interviewer readability.
- First subscriber written by learner: UIManager subscribes OnFailed (+=/-= in OnEnable/OnDisable, switch on FailReason). Compiles. Known issue flagged: AimingState.Exit clears noticeText right after Raise, so message may not show.
- Decided: keep UIManager singleton for now (deadline ~3 weeks, submission around 2026-12-17). Channel-grouping question left open.
- Learner play-tested: OnFailed -> UIManager message works end to end (2026-11-26).
- Working style: mixed — AI writes boilerplate, learner explains back, learner writes decision-heavy parts.
Learner chose (A) separate classes. Proposed scope (AI additions): GameEventSO<T>/GameEventListener<T> bases, FailReasonEventSO/Listener concrete classes, FishingController uses SO fields instead of OnCast/OnFailed.
Context: FSM reduced to 5 states (Idle/Aiming/WaitBite/MiniGame/Catch); FishingController's OnCast/OnFailed to move to event channel SOs. Existing GameEventSO is no-value only.

## SO Event Channel
- Demonstrated: compared separate classes vs generic+Empty; chose separate classes for teammate readability (calls read as plain Raise()).
- Explain-back (2026-11-26): knew subscribers use += directly (not why one event reaches many -> multicast delegate explained); knew missing -= can cause duplicate calls on re-enable (destroyed-object/SO-outlives-scene risk explained); knew concrete subclass inherits logic from parent (Unity serialization reason reinforced).
- Decided: listener response uses Action (learner reason: UnityEvent is slower). AI noted main tradeoff is inspector wiring.
- Needs reinforcement: picturing generic base class + concrete subclass structure.
- Introduced: SO channel as shared asset reference decoupling sender/receiver; C# generics + Unity's non-serialization of open generic types.
