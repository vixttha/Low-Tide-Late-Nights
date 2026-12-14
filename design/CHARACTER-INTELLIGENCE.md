# Low Tide, Late Nights — Character Intelligence Design, Revision 1

**Status:** complete proposed paper specification for the three core systems; no game implementation, qualification, or benchmark. Numerical parameters are recommended initial tuning defaults, not owner-locked values or observed performance. This specification elaborates the existing [mechanical systems baseline](MECHANICAL-SYSTEMS.md); no new feature IDs, game code, or release commitments. Source baseline: 02aff6752b79a8ba9d0520ac760f0b3d76aa363f.

## 0. Shared architecture and invariants

The same engine serves all compatible adult characters, official or community. Thirteen official women (01–11, 12A/12B); names not chosen. Each world selects 5–8 featured women, 1–3 initially present, remaining 2–7 scheduled; no selection of additional featured women after generation. Linked characters, including twins, have independent brains. Selected-but-not-arrived characters have only the world-generated pre-arrival circumstances and permitted remote actions; unselected featured templates have no world actors or identifiable history, contacts, dialogue, images, memories or events; solo history fallback must not imply absent counterparts. Departed characters retain history and can act remotely only when their circumstances allow. Distinguish physical presence, remote availability and social contact. Other town NPCs can use a smaller capability profile; they are not automatically featured romance characters. The player retains control of major personal/relationship decisions, including consent; routine automation is optional. No mandatory LLM, ML inference, network or AI service. Rarity affects selection probability only; no special intelligence/relationship quality based on rarity.

### 0.1 State ownership (single writer per responsibility)
| Data | Authority | Consumers |
| --- | --- | --- |
| Stable identity, authored traits, values and preferences | Versioned character template | Brain, emotion, relationships, dialogue, presentation |
| Time, weather, locations, resources and activity commitments | World/activity/clock systems (FEAT-000002, 000012) | All |
| Needs, goals, active plan, decision trace | NPC brain (FEAT-000004) | Activity coordinator, dialogue and UI |
| Observations, beliefs, memories, gossip | Knowledge/memory (FEAT-000005) | Brain, emotions, relationships, dialogue |
| Transient emotion, mood, directional bond values, agreements | Emotion/relationship responsibilities (FEAT-000006; separate internal state, not separate product) | Brain, dialogue, presentation, ending resolver |
| Communication delivery and visibility | FEAT-000007 | Knowledge/memory, narrative, phone |
| Actual event journal, saves and random-stream state | FEAT-000008 | Replay, recovery, ending resolver |
| Choice text, scene eligibility and dialogue presentation | FEAT-000016, 000018 | Player/NPC intent proposals |

FEAT-000001 coordinates commands and committed events, FEAT-000003 validates bounded declarative conditions, FEAT-000009 validates templates. No module directly mutates another module's owned state. No duplicate global relationship mode. No new global authority for phone or narrative effects. All state is scoped to a world and stable character IDs, not display names.

### 0.2 Transaction and causal order

1. World clock advances to the next due simulation event (not a rendering tick). Resolve completed actions and deliveries due at that instant using stable ordering (due time, event class priority, stable ID).
2. Validate action prerequisites, consent if applicable, resources, and reservations; atomically commit effects or record failure. Write unique event ID, time, participants, actual outcome, visibility and causal parent IDs. No side effect from an action that was merely considered.
3. Deliver permitted observations to recipients. Update their beliefs and memories using source provenance; hidden truth is not injected into private character state.
4. Appraise each recipient's new observations against their own goals, values, expectations and relationships. Update emotions, mood and relevant directional relationship evidence once for each eligible observation and effect.
5. Mark affected decisions dirty, then evaluate at a bounded decision boundary. Propose new actions; revalidate before acceptance and execution. Deliver consequential events via the same pipeline. Avoid recursive dispatch and repeated appraisal of the same cause; schedule derived events with stable causal IDs.
6. Save authoritative state and actual journal records at consistent boundaries. Mid-action saves retain reservations, queued deliveries, event processing marks, and RNG positions.

A newly delivered rumor can cause hurt even if false; the event log distinguishes objective facts from that recipient's belief and interpretation. Corrections trigger reappraisal, not a second copy of the original event. A canceled proposal never generates fictional behavior. Both accelerated and ordinary time process the same consequential events in chronological order; any batching of routine events must preserve their relevant effects. Simulation fidelity cannot depend on camera, device speed, frame rate or wall-clock race.

## 1. Mechanical NPC brains — FEAT-000004

### 1.1 Template and runtime fields

| Group | Template inputs | Per-world runtime state |
| --- | --- | --- |
| Identity | Stable namespaced ID, package/schema versions, adult identity, background | World ID, lifecycle, generated circumstances |
| Personality | Sociability, assertiveness, patience, impulsivity, independence, empathy, curiosity, emotional sensitivity, conscientiousness, risk tolerance | Contextual adaptations; never rewrite authored identity silently |
| Values | Honesty, loyalty, fairness, privacy, autonomy, ambition, care, stability, novelty; ordered or weighted, not moral ranking | Current priorities, expectations, changed preferences with explicit reasons |
| Needs | Baseline need rates, comfort thresholds, recovery preferences | Rest, hunger, hygiene/comfort, social contact, solitude, stress, financial pressure (derived), current urgency |
| Emotional profile | Sensitivities, regulation, expression, recovery, appraisal modifiers | Feelings and mood owned by emotion system |
| Memory/knowledge | Permitted backstory and initial knowledge | Beliefs, episodic and semantic memories, obligations, recent-use history |
| Goals | Eligible goal types, priorities, criteria, personal themes | Selected goals, progress, deadlines, blocked reasons, completion/failure history |
| Relationships | Individual preferences, initial tendencies, family links, boundaries | Directional graph and agreements owned by social system |
| Activity | Skills/preferences, routine windows, work options, permitted behaviors | Current location, travel, active action, interruptions, reservations, next decision time |
| Decision | Response-curve modifiers, risk and persistence settings, behavior intent eligibility | Candidate scores, deterministic tie-break key, decision sequence, outcome/adaptation records |

Use bounded normalized scalars internally (proposed 0–1); display player-facing information as readable cues, not raw hidden stats. Traits describe tendencies, never rigid stereotypes or guaranteed romance. Identity fields remain stable within a world; development of preferences and goals occurs via explicit bounded runtime adaptation. Define initial defaults for omitted optional creator fields, reject invalid values and unsupported references. Never require creators to author custom AI code.

### 1.2 Needs and goals

Needs are deficits (0 fulfilled, 1 urgent), with rates per simulated minute, not frame. Recovery and drain depend on actual activities and circumstances. Solitude and social contact are independent; a socially exhausted person can still feel lonely. Financial pressure is derived from known funds and obligations, not an additional duplicated balance. Stress and mood are separate states. Critical safety, health and time requirements constrain choices before scoring; rest and available basic alternatives avoid deadlock. Hunger/rest at extremes produce coherent fatigue/recovery/obligation consequences, not arbitrary game-over. The player may opt out of routine micromanagement.

Goals have a stable ID, target, value/priority, achievable completion condition, due window (if any), progress, opportunity, blockers, dependencies and persistence. Four broad scopes: immediate need, routine responsibility, short-term personal/social goal, long-term ambition. A goal can be inactive, pursuing, blocked, completed, abandoned or superseded. A blocked goal seeks alternatives or pauses; it must not demand unavailable actions indefinitely. Completed goals do not instantly reactivate unless the goal definition is recurring. A missed commitment is recorded with its reason and communicated when appropriate.

### 1.3 Action library and contract

Each reusable action declares actor and optional target(s), required knowledge, location/travel, activity capability, preconditions, duration range, cost/reward, required resources/participants, allowed interruption points, cooldown, effects and outcome variants, eligibility of remote execution, presentation hooks. Categories: personal care, rest, work, errands, household, travel, hobbies, invitations, communication, dates, support, conflict resolution, boundary-setting, independent goals. One action can have shared and character-specific narrative variants. Do not enumerate a separate copy of every action for each installed template.

Actions are proposed, accepted/reserved, traveling, executing, completed, interrupted, canceled or failed. Reserve resources and participants for a specific time window; accept joint activities only when each participant is available and independently agrees. Recheck at start and material changes; release all reservations on completion, interruption or failure. Duration and effects are based on actual elapsed simulated time; apply one-time payments or social consequences only once. Work obligations can be missed with appropriate costs, not blindly hard-block all alternatives. Infeasible movement leads to replan, communicate delay, choose alternative or rest; never teleport to solve an invalid schedule.

### 1.4 Decision algorithm (recommended)

Use utility selection rather than a giant hard-coded decision tree. Filter candidates by lifecycle, knowledge, action capability, time, actual feasibility (without leaking hidden details), resources, privacy, consent, cooldown and active commitments. Apply hard constraints before scoring. Separate urgency tiers: critical needs/safety, due responsibilities with feasible alternatives, ordinary opportunities. Select highest applicable tier; allow valid overrides and record missed commitments. No score may override a hard refusal.

For each eligible candidate, normalize relevant considerations using linear, threshold or smooth response curves (0–1). Define nonnegative weights and normalize by their sum. Proposed starting blend: 30% need relevance, 25% goal/obligation alignment, 20% relationship/emotional motivation, 15% practical suitability, 10% personal preference. Omit inapplicable dimensions and renormalize; all-zero or missing weights use a documented valid fallback, not NaN. Score = weighted mean; optional bounded current-action persistence bonus (0.08 initial). Personality and context alter curves and weights; a shared score range is not a universal measure of human worth. Penalties for repetition and avoidable switching remain bounded. Active noninterruptible actions continue until safe transition unless hard invalidation; interruptible actions require a meaningful improvement (proposed 0.08) or changed urgent circumstances. Commitments cannot be ignored by a tiny random nudge. If no eligible ordinary action exists, choose a valid wait, rest, travel recovery or reschedule; no zero-time loop. At a decision boundary, choose the best candidate, using a seeded stable near-tie selection within a proposed 0.03 band only for ordinary choices. Same seed, content version, inputs and event ordering reproduce the same result; separate RNG substreams for generation, decisions and narrative. Tie draws are recorded/recoverable, not dependent on frame order.

Illustrative ordinary actions (need, goal, social, practicality, preference):
- Message a friend: (0.8, 0.5, 0.9, 1.0, 0.7) -> 0.765.
- Rest: (0.9, 0.6, 0.3, 1.0, 0.8) -> 0.710.
- Extra shift: (0.6, 0.8, 0.2, 0.5, 0.6) -> 0.555.
These scores are hand-calculated examples without persistence modifiers. If the friend has blocked contact, messaging is excluded before scoring. If a safe existing action is committed, don't interrupt on this example's 0.055 advantage. If rest is critical, the urgency tier supersedes these ordinary scores.

Limited goal planning uses reusable short sequences (e.g., buy ingredients -> travel home -> prepare meal) only when no single action suffices. Proposed initial depth 3, expansion cap 32 and finite retry/backoff; no general-purpose search of all possible lives. Do not replan until relevant conditions change or plan step fails/completes. Schedules provide commitments, windows and routine preferences; they are not deterministic scripts for all behavior.

### 1.5 Memory and knowledge

Observation contains event ID, subject, proposition, source, recipient, observed time, visibility, source reliability and confidence. Separate objective event from recipient belief. Beliefs can be unknown, suspected, believed, disputed or corrected; support contradictory evidence and revision. Confidence is bounded; do not count repetitions of the same original source as independent confirmation. Gossip requires an eligible sharing action and audience, with privacy/relationship constraints, finite propagation and duplicate detection; hearsay never grants omniscience. Secret/private conversations are visible only to participants and legitimately informed observers.

Memories contain cause, participants, context, time, personal significance, associated emotion and goals, retention priority, last recalled time and links to beliefs. Working memory holds immediate context; episodic memory retains meaningful events; semantic memory summarizes stable knowledge; relationship memories preserve promises, important moments and unresolved harms. Forgetting/summarization affects recall, not objective truth or active agreements. Retain unresolved promises, significant contradictions and high-priority causes until resolved or safely archived. Proposed initial active cache 128 episodic entries per featured character, with ordinary low-priority entries summarized; protected entries may move to indexed durable storage rather than be lost. The actual event/replay journal is persisted independently and queried lazily; storage retention policy for indefinite worlds requires later design. No automatic transfer of knowledge from previous unrelated worlds.

### 1.6 Scheduling and scalability

Event-driven plus periodic need/routine refresh; proposed logical decision cadence 5 simulated minutes when idle for all featured characters, with immediate invalidation for due commitments, arrivals, meaningful messages, urgent needs and significant observations. The camera must not change decision timing or outcomes. Distant presentation and routine state updates may batch up to 15 simulated minutes only when the engine can preserve the same logical decisions and consequential events; otherwise process each due boundary. These are proposed tuning intervals, not deadlines delaying critical events. Use analytical need updates and cached eligibility rather than camera-dependent logic. Character decisions use relevant locations, social neighbors and action indices; no exhaustive cross-product over every template. Avoid full simulation on render ticks. Bound ordinary optional candidates (initial 32 per decision after relevance filtering), planning work, event queue processing per frame, dialogue searches and active memory. Mandatory needs, obligations and explicitly offered opportunities are not silently discarded by this cap; process them at their logical due times in bounded deterministic batches. Deterministically defer remaining processing without dropping consequential events; during fast-forward advance only after all due logical work is resolved. No promise of real hardware performance until profiling.

### 1.7 Character adaptation

Every character learns mechanically from experiences, not model training. Track successful/unsuccessful activities, reliability evidence, comfort and skill progress; apply slow bounded changes with cause records and recovery. Traits and hard personal limits remain distinct from mutable willingness. The game never changes sexual orientation or consent simply because the player repeated an action. Persistent changes require meaningful evidence and contextual opportunity; no farming the same gift/apology/compliment. Character templates remain reusable across new worlds.

## 2. Dynamic emotional system — FEAT-000006 (emotion responsibility)

### 2.1 Distinguish the layers
- Stable temperament: sensitivities, regulation and expression preferences.
- Needs: current deficits driving behavior.
- Transient feelings: target/cause-specific intensities that rise and decay.
- Mood: slower aggregate of recent personally significant feelings; proposed valence and arousal plus stress context.
- Belief: confidence about a proposition, including suspicion; not a proven fact.
- Relationship: enduring directional values and explicit agreements; not a momentary emotion.
- Expression: what is observable, not direct access to private feelings.

Love, affection and attraction can be felt as subjective experiences but enduring affection/attraction are separate directional bond dimensions. Loneliness is a feeling, not a duplicate of social-contact deficit. Suspicion is presented as an emotional/uncertainty cue backed by specific belief evidence. These distinctions prevent double counting.

### 2.2 Shared emotional library (starting vocabulary, extensible)

Every compatible woman can express the library in appropriate circumstances, with individualized reactions, duration and behavior. A category's presence does not require every emotion to occur in every playthrough.

| Emotion or feeling | Example eligible appraisal |
| --- | --- |
| Happiness / joy | Desired outcome achieved |
| Contentment | Comfortable stable conditions |
| Excitement | Highly desirable upcoming activity |
| Hope | Desired uncertain outcome appears possible |
| Relief | Feared outcome averted |
| Gratitude | Intentional helpful action toward her |
| Pride | Personal valued achievement |
| Admiration | Another's valued behavior |
| Amusement | Enjoyable unexpected or playful interaction |
| Affection / warmth | Meaningful safe connection |
| Love / longing | Deep connection or desired closeness |
| Curiosity | Relevant unknown information or novelty |
| Surprise | Unexpected observation |
| Nostalgia | Meaningful recalled past experience |
| Confusion | Conflicting expectations/information |
| Uncertainty / apprehension | Relevant ambiguous future outcome |
| Suspicion | Evidence-based concern or inconsistent story |
| Embarrassment | Unwanted social exposure |
| Guilt / remorse | Own behavior conflicts with values |
| Shame | Negative evaluation of self in context |
| Disappointment | Valued expectation not met |
| Sadness / grief | Meaningful loss or setback |
| Loneliness | Desired closeness unmet |
| Anger | Perceived blameworthy harm or unfairness |
| Frustration | Blocked goal or repeated obstacle |
| Fear / anxiety | Anticipated threat or uncertainty |
| Jealousy | Perceived threat to valued relationship or attention |
| Envy | Desired advantage held by another |
| Resentment | Accumulated unresolved perceived unfairness |
| Disgust / aversion | Strong perceived incompatibility or unwanted stimulus |
| Boredom | Insufficient desired stimulation |
| Indifference | Low personal relevance/interest |

Use one shared vocabulary, with variants and extensions via validated IDs. Treat pairs such as fear/anxiety or love/longing as distinct tags where the final content requires different appraisals. Do not create dozens of mutually exclusive character states. No emotion is inherently a moral judgment or a guaranteed response.

### 2.3 Appraisal and intensity

Each newly perceived event has the observer, time, causal ID, target, expectation/goal relevance, perceived desirability, agency/responsibility, confidence, surprise, coping/control, and context (commitment, privacy, needs, prior memory). Evaluate only observations actually available to that character. Appraisal rules select eligible emotion types and target; one event can produce multiple emotions with different interpretations. E.g., a late reply may cause concern, relief, anger or no meaningful response based on expectations and circumstances. Never derive jealousy from proximity alone.

Proposed normalized intensity contribution = significance x appraisal relevance x confidence x personal sensitivity, with each factor in 0–1. Use appropriate confidence for uncertain beliefs; uncertainty itself can produce apprehension. Clamp contributions to [0,1]. Combine a new independent stimulus with existing same emotion/target using saturation: new = old + (1-old) x contribution; do not repeatedly add the same source event. Different targets and causes remain traceable. Corrections adjust appraisal and may cause relief or renewed distress; preserve event history. Repeated unresolved reminders may reactivate only through new context or a valid recall event with cooldown, not every tick.

Example: meaningful broken promise has significance 0.75, relevance 0.80, confidence 0.90, sensitivity 1.0 -> contribution 0.54. Existing disappointment 0.20 becomes 0.632. Another woman with sensitivity 0.4 receives 0.216 contribution from the otherwise same appraisal; an existing 0.20 becomes 0.3728. These are tuning illustrations, not final character stats.

### 2.4 Time and regulation

Proposed initial half-lives in simulated time: surprise 10 min, brief amusement/embarrassment 30 min, typical anger/happiness/disappointment 120 min, ongoing loneliness/anxiety 240 min, unresolved resentment/grief 24 h or longer through sustained cause-specific appraisal. These are balancing defaults, not literal psychological assertions; each emotion profile can vary and ongoing circumstances can refresh the feeling. For decaying intensity I after elapsed time t, I(t)=I0 x 2^(-t/halfLife). Compute using elapsed simulated time, not frame updates. A 0.8 feeling with 2-hour half-life becomes 0.4 after two hours and 0.2 after four if nothing reactivates it. Below a small proposed epsilon 0.01, prune inactive transient entries while retaining source history. Never decay a contractual commitment, consent refusal, objective fact or lasting trust injury simply because an emotion faded.

Mood update uses bounded slower smoothing of current salient appraisals and needs; proposed 6-hour half-life to tune. A character can be happy about work and disappointed in a partner at the same time. Regulation actions: rest, solitude, talk, seek support, distraction, address the cause, reconsider beliefs. Their availability and utility vary; not all characters want comfort from the player.

### 2.5 Behavior and visible emotion

Emotion contributes to decision scoring, interpretation, communication intent, and optional action eligibility (e.g., taking space). An emotional impulse does not override consent or physically impossible actions. Personality maps internal emotion to observable expression, tone, behavior, animation and authored dialogue. Expressiveness and social setting determine masking/visibility; don't expose private thoughts in gameplay automatically. Shared expression tags plus optional custom artwork map many emotions to the same visual expression without limiting internal feelings; neutral fallback if art missing. Optional UI cues may show inferred/observable feelings with uncertainty, not exact hidden stats. Post-conclusion review may show recorded private appraisals with causal context. No claim of real clinical or human psychological accuracy.

## 3. Relationship webs — FEAT-000006 (relationship responsibility)

### 3.1 Directed graph, agreements and history

Nodes are stable per-world actors; edges are individual perspectives A->B and B->A. Actual reciprocal commitments are separate records with participants, scope, accepted terms, activation, changes, expiry, withdrawal and history. Every bond has its own progression and outcomes, regardless of the player's other relationships. For 8 featured women and 1 player, 36 undirected pairs and 72 possible directed perspectives; create only relevant edges, with neutral/default unknown state for never-met characters. Include other eligible NPC edges as needed; no pair graph over the entire template library. Family relations are separate typed links, not romance candidates with each other. Romantic eligibility respects adult status, individual preferences and applicable relationship constraints. Never assume everyone is attracted to everyone.

### 3.2 Candidate enduring dimensions

| Dimension | Meaning | Example positive / negative evidence |
| --- | --- | --- |
| Familiarity | How well she knows someone | Shared interactions / lack of contact (not erased instantly) |
| Friendship | Enjoyment and companionship | Shared interests / repeated hostile behavior |
| Affection | Personal warmth/attachment | Meaningful care / persistent disregard |
| Trust | Confidence in intentions/honesty | Honesty / proven deception |
| Respect | Regard for autonomy/values | Listening / boundary violation |
| Comfort | Felt ease and safety with person | Safe interaction / unwanted pressure |
| Attraction | Individual romantic/physical interest | Compatible qualities / loss of interest |
| Reliability | Expected follow-through | Kept promise / missed obligation |
| Intimacy | Mutual closeness and understood vulnerability | Consensual sharing / betrayal of confidence |
| Tension | Unresolved friction | Conflict / resolution |
| Resentment | Accumulated perceived unfairness | Repeated harm / genuine repair |

No aggregate love score, no automatic agreement based on a threshold. Commitment is explicit agreement, not a numeric meter. Jealousy and suspicion are transient affect and evidence-based beliefs respectively; enduring patterns may affect trust/tension. Love can emerge through sustained affection and closeness, not a single mandatory combination. Internal numeric ranges proposed 0–1 (higher tension/resentment mean more friction, not quality). Values are distinct and can move in different directions.

Changes require a qualifying observed event and per-edge causal attribution. Use bounded saturating gains/losses: for positive change with factor g in [0,1], x'=x+(1-x)g; for negative loss factor l, x'=x(1-l). Factors derive from significance, relevance, interpretation, credibility and personal sensitivity. A single event may affect several distinct dimensions once each; separate repeated events from duplicate delivery. Limit repetitive actions, cumulative growth and unjustified stat farming. Meaningful sustained changes and a long-term pattern matter more than spam. Never erase recorded obligations by stat decay. If relevant, gradual relationship drift moves selected dimensions toward individual baseline over elapsed simulated time, while history and agreement remain. Exact rates need balancing. Corrections can repair false beliefs and prompt changes, not automatically erase all resulting consequences.

### 3.3 Relationship descriptions are a web, not one ladder

Maintain separate descriptive axes:
- Acquaintance/familiarity: unknown, acquainted, familiar, close; can drift.
- Social bond: neutral, friendly, close friendship, rivalry, estranged; contextual and nonexclusive with romantic axis.
- Romantic engagement: uninterested, interested, mutual interest, dating, committed, former partners; explicitly mutual states require valid participation.
- Conflict: none, tension, active conflict, repair, resolved, unresolved.
- Contact: in-person available, remote, restricted, no contact, departed.

States may coexist. A friend can also be a rival; former partners can become friends or reconcile; one-sided attraction is not mutual dating. Descriptions derive from facts and directional histories, with hysteresis for noisy derived labels. Authored milestones use actual eligibility instead of a mandatory sequence. The player can choose romance, friendship or independence without losing access to core simulation. NPC-to-NPC relationships use exactly the same principles.

### 3.4 Agreement mechanics and boundaries

A proposal is an invitation, not a status mutation. Consent participants evaluate their own preferences, boundaries, known terms, existing agreements, current circumstances and willingness; they can accept, decline, counteroffer, defer, or withdraw. Player chooses for player; autonomous NPC chooses for NPC. No forced group acceptance. Agreements record disclosure requirements, exclusivity or openness, permitted types of contact, relevant participants/visibility, boundaries and changes. Hard limits never overridden by scores, gifts, persistence or rarity. Mutable willingness may change from meaningful events, self-reflection or negotiated circumstances; respectful refusal remains valid. An agreement requires all affected participants to explicitly accept its actual terms; a changed proposal invalidates previous partial acceptance for the new terms. Withdrawal immediately stops applicable authorization; one person can end their own relationship unilaterally. A breakup is recorded, does not erase history, and cannot be undone by simply editing stats. Renewal requires new agreement.

### 3.5 The four possibility networks

| Configuration | Example paths (not exhaustive or isolated modes) |
| --- | --- |
| Exclusive | Slow or rapid mutual interest -> dating -> exclusive agreement -> stable commitment, conflict, distance, mutual renegotiation, separation, breakup, friendship, repair, reconciliation |
| Secret multi-romance | Parallel dating with relevant undisclosed information -> ambiguity, suspicion, gossip, evidence, voluntary disclosure, discovery -> different individuals may leave, forgive, renegotiate or remain undecided. Distinguish ordinary private/early dating without disclosure obligation from actual broken agreement; private is not automatically deception. |
| Consensual multi-romance | Independent proposals -> disclosure and negotiation -> accepted compatible agreements, declined invitations, separate bonds, group activities, jealousy and check-ins, renegotiation, individual exit, exclusive change if remaining parties agree, continued independent romances. No requirement for women to date each other. |
| Platonic / solo | Acquaintance -> close friendship, support, personal goals, rivalry, community connection, distance, renewed contact, optional future romance. Valid satisfying outcome; not a failed route. |

Derive these labels per relationship and, if helpful, summarize the world's mixture. An exclusive couple, uncommitted parallel dating, one person's secret breach and consenting relationships can coexist among different actors; no world-global mode forces all women into the same state. Contradictory existing agreement terms trigger proposals/refusal or actual recorded violations, not silent automatic consent. Private knowledge remains asymmetric, including knowledge of agreements.

### 3.6 Distance, rejection and repair

Evaluate contact expectations using mutual promises, usual rhythm, work/travel availability, last meaningful contact, observed communication and character preferences. A missed promised dinner is distinct from three days of mutually understood space or an unread message. Possible reactions include indifference, worry, loneliness, hurt, anger, reaching out, giving space or seeking other activities. No universal neglect penalty; assess changes at relevant events and bounded expectation checkpoints. Account for known reasons, not invented alibis.

After refusal, respect cooldown/contact restrictions and do not repeatedly propose the same action. Conflict can lead to discussion, boundaries, space, mediation, repair, estrangement or departure. Reconciliation requires contextual willingness, accountability, evidence of changed behavior, time or resolution when relevant; a sincere apology may help but never guarantees restoration. Permanent separation is allowed. A woman can pursue other goals and relationships. Continue simulation coherently even when romance is impossible.

### 3.7 Groups and outcomes

Group dynamics derive from individual relationships and actual joint events: members can initiate, decline, cooperate, disagree, support, compete or leave; invitations respect available participants and group compatibility. Do not treat group approval as every individual's approval. Gossip, jealousy and conflict propagate through valid observations and choices, not universal automatic penalties. Twins have linked family history and independent memories, attraction and commitments; either can be present without the other, no forced synchronized opinions.

At Day 90, compose personalized outcome components from actual history: relationship and agreement status, unresolved conflicts, personal goal progress, household/town circumstances, departures and continuation eligibility. No single relationship is required for completion. Continuing worlds retain state and queued events; ending a chapter isn't necessarily concluding a playthrough. Full private conversation/decision review unlocks after explicit conclusion; if a concluded save is reopened, prevent hidden-information review from silently becoming ordinary live-world play (separate clearly labeled analysis/replay branch of save or do not resume). Do not claim exact ending count; combinatorial variety is a design objective.

## 4. Integrated worked example

Day 18, player and Character 07 agreed to dinner at 19:00. Player goes to boardwalk with Character 02 instead, without telling 07. Character 07 sees the empty seat when agreed time passes; Character 05 later shows her a public photo. Character 07 knows the missed promise; the photo confirms an outing, not whether it was romantic. Character 07's appraisal may yield disappointment 0.632 in the illustrative numeric example; mild concern or suspicion depends on evidence/expectations. Reliability declines for the actual missed promise. Trust changes only from relevant credibility/behavior evidence; no automatic cheating verdict. Character 07's brain chooses an eligible message, alternate dinner with a friend, or solitude based on her own preferences and needs. She may send an authored message with a few context-appropriate replies. Character 02 cannot read private conversation unless legitimately informed. An honest reply can provide new information and possibly enable discussion; a misleading reply is recorded as what was said, not automatically believed or exposed. Character 07 can accept, refuse, reschedule or take space independently. Other relationships continue. The post-game journal shows actual time, observed information, appraisals, choice, message and subsequent outcomes. If Day 18 is skipped, all meaningful events still occur in chronological order, with the player's authorized routine policy, pending decisions or appropriate missed-choice consequences. No forced major consent decision during skip.

## 5. Verification plan — planned, not executed

| Case | Expected paper contract |
| --- | --- |
| CI-01 Template independence | Same engine, different trait/value profiles produce plausibly distinct eligible choices. |
| CI-02 Rarity neutrality | Equal character state and behavior profile yields identical decision rules regardless of selection rarity. |
| CI-03 Inactive characters | Unselected templates have no live brain; scheduled arrivals/departures cannot act in person when absent. |
| CI-04 Need override | Critical need displaces ordinary action when valid; commitments resolve or record missed consequence. |
| CI-05 Action feasibility | No double-booked actors/beds/locations, overspend or action outside availability; joint actions require acceptance. |
| CI-06 Interruption | Cancellation frees resources once; resume/retry does not duplicate effects. |
| CI-07 Bounded decisions | No eligible action -> valid wait/recovery; no zero-time loop, infinite planning or repeated toggling. |
| CI-08 Determinism | Same world/content/version/input sequence yields same meaningful event order, choices, scores and RNG; save/reload preserves pending work. |
| CI-09 Privacy | Nonparticipant cannot know a private message, offscreen event or hidden state unless valid observation is delivered. |
| CI-10 Rumor reliability | Duplicate hearsay doesn't multiply independent confidence; correction revises belief without rewriting history. |
| CI-11 Mixed feelings | Same event may generate multiple emotions; stable traits and agreement remain separate. |
| CI-12 Decay | Decay follows simulated elapsed time; saturation stays bounded; duplicate event cannot reapply contribution. |
| CI-13 Directionality | A->B attraction/trust can differ from B->A; unilateral attraction does not become mutual dating. |
| CI-14 Agreements | Partial agreement, refusal, withdrawal, conflicting terms and changed proposal handled without implicit consent. |
| CI-15 Configuration coexistence | Exclusive, open, undisclosed and platonic relationships can coexist in distinct compatible actor contexts; no global forced transition. |
| CI-16 Neglect | Known work absence vs broken promise vs agreed solitude produce distinct appraisal possibilities. |
| CI-17 Repair | Repeated apology/gift cannot guarantee trust/consent; permanent refusal and independent paths remain valid. |
| CI-18 Twins | Both/either/neither generated; each has independent decisions, memories and bonds; no family romance. |
| CI-19 Fast-forward | Equivalent time/input policies produce equivalent consequential event sequence regardless of camera/frame speed; no skipping actual consequences. |
| CI-20 Continuation | Chapter boundary retains ongoing obligations, memories, relationships and valid arrivals/departures; new worlds isolated. |
| CI-21 Replay | Actual causal event history only; private data unavailable in ordinary live play; concluded review protected. |
| CI-22 Mod safety | Invalid IDs, weights, rules, assets or dependencies rejected; no arbitrary executable behavior. |
| CI-23 Resource budgets | Growth of template library does not increase active featured brain count; bounded work and memory, lazy journal access. |
| CI-24 Presentation | Missing optional emotion art uses valid fallback; readable cues do not expose hidden thoughts. |

Future Lydite cases should reference existing LLLN-AI-001, LLLN-EMO-001, LLLN-REL-001, LLLN-TIME-001, LLLN-PHONE-001, LLLN-REPLAY-001 and LLLN-MOD-001; CI-01–24 are proposed scenario IDs for refinement, not executed test records or new mandatory gates. No performance or behavioral correctness claims until implementation and actual approved public-runner evidence.

## 6. Design audit, limits and remaining work

Intent: preserves 13 unnamed official concepts, generic reusable mod engine, autonomy, all shared emotional/relationship mechanics, contextual boundaries, one interconnected world, rarity neutrality, 90-day conclusion/continuation, smartphone and review privacy, offline low-resource goal.

Consistency: needs and emotion distinguished; beliefs vs facts; actor-local directed bonds vs explicit mutual agreements; cancellation/consent before effects; event/recipient/edge deduplication; hard constraints before utility score; no score-based consent; private knowledge gating; nonblocking failure fallback; fast-forward equivalence; stable ordering and save state; no global route lock; no hidden state leakage via UI. Example arithmetic checked on paper, not executed simulation.

Extensibility: templates use shared capabilities, versioned namespaced tags and validated optional modifiers. Bounds, caches, selective instantiation and indexed candidates avoid dependence on total template count. Actual content/asset and runtime contracts, minimum hardware, performance budgets and empirical tuning remain open. Exact traits and weights for each of the 13 women are not determined here; locked 20-part standard in FEAT-000014 still applies. Detailed activity/economy/phone/narrative/household design and compatible technology selection remain separate paper-design work. No actual source or tests created.

Design references (technique background only; the specific rules and numbers above are project proposals):
- Kevin Dill and Dave Mark, GDC 2010, Improving AI Decision Modeling Through Utility Theory: https://www.gdcvault.com/play/1012747/Improving-AI-Decision-Modeling-Through
- Kevin Dill and Dave Mark, GDC, Embracing the Dark Art of Mathematical Modeling in AI: https://www.gdcvault.com/play/1015683/Embracing-the-Dark-Art-of
- Andrew Ortony, Gerald Clore, Allan Collins, The Cognitive Structure of Emotions: https://www.cambridge.org/core/books/cognitive-structure-of-emotions/87ED4D16E77B2DFF433F3400DB3C0D34/listing
- W3C, Vocabularies for EmotionML (including OCC appraisals): https://www.w3.org/TR/emotion-voc/
