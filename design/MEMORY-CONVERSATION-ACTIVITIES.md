# Low Tide, Late Nights — Memory, Conversation, Activity and Goal Design, Revision 1

Status: detailed proposed paper design, not implementation or executed qualification.
Baseline: 1146ac1d67d56f59607295ce8b8966e3ded0efa8. Read [Character Intelligence Design](CHARACTER-INTELLIGENCE.md) and [Mechanical Systems](MECHANICAL-SYSTEMS.md) first. The existing canonical catalog remains authoritative; this document elaborates FEAT-000005, 000007, 000016, 000012 and their existing dependencies without adding parallel feature identities. It does not change the owner's locked 13-character scope, world generation, relationship boundaries, 90-day structure, or development freeze. All specific numerical values below are proposed starting parameters, not measured or approved tuning.

## 0. Shared execution and ownership

| Responsibility | Canonical owner | Interfaces |
| --- | --- | --- |
| Observation, beliefs, recall, disclosure | FEAT-000005 | Brain 000004, emotion/relationship 000006, dialogue 000016 |
| Channel, message lifecycle, access | FEAT-000007 | Knowledge 000005, phone 000017, presentation 000018 |
| Authored dialogue intents, eligible lines and scene state | FEAT-000016 | Brain 000004, condition evaluator 000003, channel 000007 |
| Activity definition, reservation, economy and fulfillment | FEAT-000012 | Clock 000002, brain 000004, relationships 000006, locations 000020 |
| Personal goals, candidate actions, decision plan | FEAT-000004 | Activity 000012, knowledge 000005 |
| Actual world events, causal history, persistence | FEAT-000001/000008 | All, review 000019 |

One authoritative transition pipeline: action/utterance proposal -> eligibility and reservations -> commit actual effects/event -> permitted observation delivery -> belief/memory update -> emotional/relationship appraisal -> affected goal/brain invalidation -> next bounded decision. An utterance is an event asserting something, not proof that the asserted proposition is true. The world journal is not a character-accessible knowledge store. Each module owns its state; other modules submit commands. All IDs are world-scoped, versioned or namespaced as appropriate; never key on character display names. Use the same shared template and rules for official and compatible community characters. Unselected featured templates have no world state or identifiable world reference (including past history, dialogue, photos, rumors or contacts); selected remote/departed characters may only use authorized remote actions; no in-person actions without actual presence. All major player choices remain player-controlled. Equal seed, version, inputs and time policy produce equal meaningful simulation outcomes regardless of camera or frame rate.

## 1. Character memory and knowledge — FEAT-000005

### 1.1 Records and distinctions

| Record | Required semantic fields |
| --- | --- |
| World event | Event ID, time, actors, location, actual effects, visibility, causal parents; authoritative history |
| Proposition | Typed subject, predicate, object/value, validity interval, optional location; represents a claim, not necessarily fact |
| Observation | Observer, observed time, original event or claim, channel, accessible payload, evidence lineage, immediate source, reliability |
| Belief | Owner, proposition, confidence, status, supporting/contradicting evidence, last revised, validity/freshness |
| Memory | Owner, personally perceived episode, participant IDs, salience, emotion/goal tags, recall strength, timestamp and source links |
| Disclosure | Sender, actual recipients, original lineage, disclosed payload, authorized observation channel, confidentiality/terms, transmission time |
| Agreement or promise | Reference to authoritative commitment in relationship/activity state; never a duplicated mutable promise in memory |
| Knowledge cue | Safe subset of observed or voluntarily shared information presented to the player |

Knowledge may be unknown, suspected, believed, contradicted, disputed, corrected or stale. "Known" for UI means observed or sufficiently supported within character context, not necessarily objective certainty. Explicit unknown differs from a false claim and from a fact the character has never encountered. Dynamic propositions such as current location or availability expire at an authored validity window or superseding observation; historical claims retain their time. Do not infer a character's present location from an old sighting. Facts about identity and family are not automatically available to strangers. Generated backstory and initial beliefs have explicit provenance and audience. Separate private internal thoughts from expressed knowledge.

### 1.2 Perception and visibility

Eligibility for in-person observation depends on actual location, distance/room boundary, line of sight or audibility as appropriate, attention, event visibility, and relevant context. Exact sensing geometry is a later world-design parameter; the paper contract is that nearby is not automatically witness. Phone observations depend on delivery, access rights and actual reading/listening; preview content may be observed without a read receipt if UI explicitly provides it. A delivery event by itself proves only delivery, not comprehension or attention. Public posts are discoverable by eligible viewers, not immediately broadcast as personal knowledge to all NPCs. Private rooms, private channels, locked devices, restricted groups and confidential disclosures enforce different access rules. An NPC who personally witnessed a private event may choose to reveal their own observation where applicable; nobody can read another's private messages by requesting a dialogue line. Physical/phone visibility must be evaluated by authoritative access policy; actor perception and dialogue consume only permitted payload. On membership changes, access to past group messages follows explicitly configured history visibility; leaving stops new messages and does not erase genuine prior knowledge.

### 1.3 Evidence and confidence

Represent each supporting/contradicting observation with root lineage. Reports repeated by multiple intermediaries that trace to the same originating observation are correlated, not independent corroboration. If lineage independence is unknown, conservatively avoid stacking evidence as independent. A rumor can be an authored misleading claim, a false conclusion from incomplete evidence, or a truthful disclosure; never manufacture arbitrary accusations by unconstrained text generation. Each false/uncertain proposition must have an eligible authored inference or claim variant and a traceable origin. Trust in immediate source, credibility of evidence, fidelity of relay, relevance and freshness influence confidence; relationship affection alone is not proof.

Proposed simple evidence rule: for each distinct root, keep maximum currently valid supporting strength a and contradicting strength b, each in [0,1], with absent evidence zero. Never sum relays. A root with both a and b at least the meaningful-evidence threshold is contested; retain both reports and contribute zero net evidence from that root until the conflict is resolved. Otherwise contribute s=max(0,a-b) and c=max(0,b-a). Combine independent root contributions with bounded saturation: S=1-product(1-s_i), C=1-product(1-c_i). Each root contributes to at most one polarity. A meaningful contested root flags the belief disputed regardless of net score; adjudicate it from new evidence or supersession, never from relay counts. Use prior belief from the same underlying evidence only once; initial priors have separate provenance or are neutral. Proposed confidence representation signed evidence balance S-C in [-1,1], with support and contradiction retained separately; no forced certainty from equal conflicting evidence. Candidate UI classification: unknown when no evidence; suspected when weak/ambiguous; believed when sufficiently supported; disputed when meaningful opposing evidence remains; corrected when a previous belief is revised; stale when present-tense validity expires. Proposed initial thresholds 0.35 for meaningful evidence and 0.65 for strong evidence; disputed takes precedence over confident when both sides meet the meaningful threshold or a contested root remains. An opposing-evidence-only proposition is contradicted when opposition is strong, or otherwise suspected false; do not conflate it with unknown. Corrected is a historical transition flag in addition to current belief status. Confidence is a mechanical heuristic, not probability calibration. These thresholds are not universal personality or romance gates. When a credible correction arrives, recompute from valid roots; retain original assertion and correction as separate history. Never reverse all consequences automatically: feelings, choices and breaches that already occurred remain actual events.

Example: A witnesses the player with B at a cafe. A tells C and D, who both tell E. E has one underlying witness root, not three independent sightings. A separate timestamped public photo may supply a distinct root only if genuinely independently captured; if it is A's same photo, reuse the root. The photo can establish co-presence at a past time, not romantic intent. If E previously believed a date was confirmed, a correction can update that belief while preserving any actions already taken.

### 1.4 Recall, retention and adaptation

Working memory maintains current activity context and open dialogue slots. Episodic memory stores meaningful personal events. Emotional/social memory are indexed views of episodic records and associated emotion/bond evidence, not duplicated event copies. Semantic memory summarizes stable learned facts and recurring preferences, with provenance. Commitments reference authoritative active obligation records. A memory stores retention priority and recall strength separately from credibility; forgotten information is not suddenly false. Proposed salience factors: novelty, personal relevance, emotional magnitude, goal relevance, relationship importance, recency and unresolved commitments. Recall may happen on topic, encounter, place, scheduled reflection or explicit conversation cue. A remembered event may prompt new appraisal once per meaningful trigger; use cooldown/deduplication to avoid repeated stat effects.

Proposed ordinary episodic recall strength half-life 14 simulated days, configurable by character and significance; protected high-value events, unresolved promises and significant corrections are never lost merely because the cache fills. Use bounded active cache (reuse prior 128-entry proposal), deterministic priority eviction, compact summaries and durable indexed archive. A recall query may return only owner-permitted knowledge. Archive truth and complete replay records remain separate from lossy character memory; summaries cannot create new claims or erase causal history. Recollection is eligible only if retained/accessible or a permitted cue restores it. Do not transfer private runtime beliefs or relationships to a fresh unrelated world. Continuation retains the same world records. The global profile may preserve player discoveries/unlocks but must not grant NPC omniscience.

### 1.5 Social information and secrets

Each share is a real decision with audience, subject, expected benefit/risk, privacy terms, contact permissions, reliability and personal relevance. Sharing can support friendship, seek advice, express concern, coordinate plans, reveal a secret or intentionally mislead when authored and character-eligible. Distinguish absolute access restrictions from social confidentiality: a character cannot obtain inaccessible data; a known confidence can be disclosed in breach of a promise if their independently selected behavior allows it, with recorded consequences and no silent mutation of agreement. Contact blocks and hard channel restrictions cannot be overridden by utility. No direct access to other actors' beliefs unless they express them.

Bound propagation via one delivered message/utterance per actual send, lineage-aware deduplication, per-topic/share-target cooldown and finite eligible audience; do not automatically forward in response to receipt. Proposed initial same-root same-recipient repeat cooldown 1 simulated day, bypass only for a genuinely material update or explicit player inquiry when valid. Relays may express uncertainty, omit details or use authored variants; preserve what was actually conveyed, root lineage and any distortion. No invisible rumor wave or repeated appraisal loop. Distinguish an author's generated private secret from public discovered evidence; exposing it requires a valid disclosure or observation action.

## 2. Mechanical conversations — FEAT-000007 and FEAT-000016

### 2.1 Content model

Use authored conversation fragments and larger authored Ink scenes, selected mechanically. No runtime LLM, free typing or generated dialogue. The simulation chooses the communicative intent, then selects text that expresses it. The same conversation contract serves walk-up encounters, phone messages, calls, group chats, invites, confrontations and personal milestones. Character profiles specify vocabulary, sentence style, directness, humor, preferred emojis, verbosity, topics, boundaries and authored variations; not free-form prompts. Presentation assets do not own logic.

A fragment defines stable ID, content version, speakers/recipient role compatibility, channel, topic, intent, required knowledge/observations, relationship/commitment requirements, emotional context, time/place eligibility, privacy, cooldown, repetition group, localized text and typed safe slots, valid response intents, allowable effect commands, completion/interrupt behavior, and fallback. Authored longer scenes add explicit entry, exit, state, branch conditions and resume checkpoints. Text uses grammatical authored variants and localization-safe placeholders for verified visible names, places, times and other allowed values. Never insert arbitrary untrusted code or hidden truth from global state. Semantic intent and effect contracts remain stable across localized text. Mods use declarative conditions and restricted validated narrative commands; compilation/effect sandbox details belong to the future technical design, not claimed implemented here.

### 2.2 Intent library and selection

Initial intent families: greet, check in, share update, inquire, answer, clarify, disclose, express uncertainty, withhold, flirt, compliment, joke, offer help, request support, invite, accept, decline, counteroffer, reschedule, cancel, remind, apologize, set boundary, confront, correct, negotiate agreement, withdraw agreement, conclude. Intents may be reused across channels with distinct permitted text and effects. Every conversational turn runs:
1. Identify eligible speakers, recipients, topic and context using actor-local knowledge.
2. Select intent based on the brain's goals, emotions, needs and social relationships; player input supplies player intent directly.
3. Filter text variants for channel, character voice, audience, perceived facts, timing and prior-use limits. Use deterministic seeded selection among eligible variations; prefer character-specific authored text then compatible shared text.
4. Revalidate intent and visibility at commitment; render exact chosen authored line; apply only permitted speech/communication effects and log actual content.
5. Deliver permitted observations and let the recipient independently interpret and select an eligible response. Speaking does not automatically satisfy a proposal, establish truth, or change a relationship agreement.
6. Close, pause, resume, defer or transition the conversation using explicit state. Silence and nonresponse are valid outcomes.

An utterance may have different consequences for each group participant. If no valid text exists, use a compatible neutral fallback, truthful uncertainty or silence; never fabricate facts or incompatible romance. Repetition avoidance uses last-used line/intent/topic records, authored variation pools, cooldown and conversation context. Do not suppress required emergency notices or actual corrections just because text repeats. Mark content gaps for future authors without trapping runtime. Bound ordinary autonomous turn bursts (proposed 4 consecutive turns before reevaluation) and impose positive simulated-time gaps or external state changes on subsequent cycles; finite scene paths or valid end states prevent message storms.

### 2.3 Player response choices

Ordinarily display 3–5 meaningful choices, no typing. Candidate choices must represent distinct available intents, not cosmetic duplicates or multiple versions of a forced agreement. Context might allow honest explanation, clarification, boundary-setting, apology, joke, decline, defer or end. Don't invent five responses if fewer are valid: show actual choices and an appropriate exit/wait when the context permits. No required romance, promise, confession or other major decision is auto-selected. Choice labels should reasonably convey the utterance/action and material commitments; do not hide a major agreement in a vague label. Exact phrase can differ in an authored full line if intent and consequence remain faithful.

When a menu is open, state policy may pause consequential time or offer an explicit resume/defer choice; revalidate the chosen action against the current state before committing. If a message is no longer applicable, refresh choices and explain changed visible circumstances rather than executing a stale choice. During skips, optional routine auto-replies follow the player's selected policy; major decisions remain pending, expire naturally, or pause according to the time settings. Never silently agree on behalf of player. NPC autonomy does not wait indefinitely for the player; independent actions may continue and invitations expire.

### 2.4 Channels, delivery and conversation state

| Channel | Distinctive rules |
| --- | --- |
| In person | Presence, attention, private/public setting, movement and interruption |
| Direct messages | Independent sending, delivery, reading and replying; actual NPC-NPC threads |
| Group chat | Explicit membership, per-member delivery/read states, audience-dependent reactions, history access policy |
| Calls | Incoming/ringing, accept/decline/miss, active connection, interruption/end; no automatic acceptance |
| Public social story | Publication, audience, view, reaction, optional expiry; viewer knowledge derives from actual access |
| Authored longer scene | Entry predicates, validated turns, explicit exit/resume state and world-time interaction |

Message states: composed, sent, pending delivery, delivered, read/viewed (per recipient), failed/expired where appropriate, and replied-to link; delivery and read are separate, response is optional. Store immutable actual sent text and rendered substitutions; edits/retractions are separate events with their audience semantics, not retroactive erasure of recipients' memories. Record actual timestamps in simulated time, visibility, sender/recipients, content and semantic claim/intent references. Typing/read/last-seen indicators are observable cues generated by actual relevant activity and privacy settings, not claims that an NPC will respond. A simulated phone is an in-game UI/service; no actual external network or accounts.

Respect contact blocks, mute/notification settings, unavailable time and character preferences. Mute controls attention/notification, not automatic erasure of already delivered content; block governs permitted new contact, with actual channel semantics. Distinguish unread, deliberately left unanswered, missed opportunity, reply delayed by work/sleep and explicit refusal; sender knows only observable cues. A sender may have expectations and feel hurt, but cannot infer a recipient's private motive as fact. Scheduled deliveries use stable IDs, positive time where needed and deterministic ordering; resume/reload cannot double-send or double-award. NPCs can independently initiate/respond to direct/group conversations; no player proxy. Hidden threads remain inaccessible in live play. Post-conclusion review uses actual journal records and delivery/read histories, not AI-reconstructed dialogue.

### 2.5 Example: five meaningful authored choices

Incoming NPC message: "You said you'd be home for dinner. Are you still coming?"
Possible options, only when valid: (1) "I'm on my way." [commit to feasible travel]; (2) "I won't make it. I'm sorry." [cancel/apologize]; (3) "Can we move it to eight?" [counteroffer, requires independent acceptance]; (4) "I need some time alone tonight." [decline/set boundary]; (5) "I'll get back to you shortly." [defer, no implicit promise to attend]. If travel is impossible or the window has passed, remove the first option. Actual message text is recorded. Recipient's reply depends on her context, not a fixed good/bad score. Do not expose knowledge she does not have through menu labels or narrator feedback.

## 3. Activities and goals — FEAT-000004 and FEAT-000012

### 3.1 Shared activity library

Every player/NPC activity is a reusable definition, with optional authored variations and character-specific preferences.

| Family | Example activities |
| --- | --- |
| Personal needs | Sleep, nap, eat, hygiene, rest, solitude |
| Household | Cook, clean, shop for supplies, decorate, shared meals |
| Employment | Work scheduled shift, accept available extra shift, apply for eligible role, finish tasks |
| Leisure | Beach, swimming where permitted, games, reading, exercise, art, music |
| Social | Meet friend, group outing, invite, help, celebration, conversation |
| Romance | Mutually accepted dates, affectionate interactions, discuss expectations, negotiate boundaries |
| Personal progress | Practice hobby, study, complete creative work, save for personal purchase, explore interest |
| Community | Local events, volunteer, competitions, visit business |
| Travel and errands | Move between actual locations, purchase, collect, deliver, return home |
| Recovery | Reschedule, substitute venue, take space, repair conflict, seek support |

Definition fields: stable ID/version, category/tags, actor roles and number/capability requirements, participants, location types and access, availability/weather/time window, travel requirements, needed resources/money and costs, duration, interruptibility/checkpoints, safety/boundary gates, explicit consent/acceptance requirements, reservation policy, needs/skill/goal effects, economic transaction policy, social event outcomes, success/partial/failure variants, cooldown, narrative/presentation hooks. Use one shared definition with context-specific parameterization rather than hard-coded character copies. Asset absence cannot create unauthorized simulation actions. No forced grinding or rarity-linked better rewards.

### 3.2 Scheduling and reservations

The continuous calendar is authoritative. A routine suggests preferences and expected activity windows; a commitment is a concrete agreement or responsibility; a reservation is an exclusive or capacity-limited allocation for an interval. A plan is an intention until accepted. Actors, rooms/furniture, business service capacity, equipment and inventory are reserved where required; support shared resources with explicit capacity. Use half-open intervals [start,end) so adjacent reservations may touch without overlap. Distinguish proposed/held/confirmed/released/expired reservations. Pending invites may hold bounded provisional capacity but must not lock another actor without their acceptance; expire holds, release atomically. Stable ordering and deterministic conflict resolution prevent double-booking. No indefinite reservation or circular wait; reject conflicting set atomically and offer reschedule or alternative. No hold on money/items beyond explicitly defined deposit/escrow policy.

Travel has real duration and availability; include departure buffer, destination access and arrival check. If weather, closing time, resources, participant withdrawal or path changes invalidate activity, handle delay, partial completion, relocation, cancel or reschedule; do not teleport or charge for services never provided. Presence/consent revalidated at material checkpoints. Joint activities require actual willingness of participants; accept/decline/counter individually and honor withdrawal. Availability of optional participants may permit smaller-group continuation only if activity and consent terms support it. Player routine automation never chooses major commitments, intimacy or purchases outside the chosen policy. Skipped time processes due events, expiration, travel, needs and consequences with the same causal contract.

Lifecycle: available -> proposed -> accepted/reserved -> traveling/preparing -> active -> completed / partially completed / interrupted / failed / canceled. Release resources exactly once. Define meaningful progress checkpoints; no reward for action considered but not performed. Ongoing needs update with elapsed time; one-time costs/rewards use unique transaction IDs. Partial outcome uses explicit authored proration/settlement rules for each activity, not arbitrary payment. A cancellation may incur only disclosed valid penalty/deposit terms. Cross-midnight activities and reservations preserve absolute simulated timestamps. At chapter end, resolve/persist active actions and commitments if continuing, not forcibly reset.

### 3.3 Proposed initial activity durations (simulated time)

These are balance starting ranges, not fixed narrative gates or actual measured play times. Travel time is additional unless explicitly included.

| Activity | Proposed duration |
| --- | --- |
| Short message / quick interaction | 1–5 minutes |
| Quick snack / basic care | 5–20 minutes |
| Meal | 20–60 minutes |
| Errand | 15–60 minutes plus travel |
| Hobby / exercise | 30–120 minutes |
| Shared meal / meetup | 30–120 minutes |
| Date / outing | 60–180 minutes |
| Local event | 60–240 minutes |
| Work shift | 3–8 hours |
| Nap | 20–90 minutes |
| Sleep | 6–9 hours, context/needs adjusted |

Conversation inside an ongoing activity may be a compatible sub-action, not double-charge time or occupy a conflicting resource. Nonblocking phone message interactions use positive logical processing time or a defined instantaneous event with no infinite chain; avoid forcing minutes of player-visible waiting. Exact calendar speeds and presentation pause rules remain downstream time/UX design.

### 3.4 Personal goals and progress

Goal templates are authored reusable intent definitions, distinct from activities and quests. A goal instance has owner, type, motivation/priority, target condition, eligibility, deadline/recurrence, progress measure, dependencies, allowed alternatives, blocker reason, last progress event and state. States: inactive, pursuing, blocked, completed, abandoned, superseded; a recurring goal creates a new occurrence with unique ID when appropriate. Goals can be self-chosen, generated circumstances, responsibilities or player-chosen objectives. No requirement to romance the player. Other women may date or pursue interests without player. Avoid assigning every character all goals: relevant goals selected from templates with individual preferences and opportunities.

Four scopes match the earlier brain design: immediate needs; routine obligations; short-term personal/social ambitions; long-term goals. Examples: recover rest, make scheduled shift, learn a recipe, save for a hobby purchase, make a friend, prepare for a local competition, resolve a disagreement, complete an art project. Some are objective progress (funds saved or practice milestones); some are relational opportunities (seek connection), not guaranteed outcomes. Goals cannot require another character to accept a romance or disclose a secret. The character can invite, pursue compatibility, respect refusal and choose alternatives; another person's consent is not a resource to acquire. Completion requires actual qualifying evidence or conditions, not arbitrary increments. A goal can progress via different valid activities; one event can satisfy distinct goal criteria where meaningful, but credit each goal/event once. Track meaningful milestones rather than grind counters wherever possible. A blocked goal records reason, alternatives and next eligible reevaluation; no repeated zero-time retry.

### 3.5 Brain integration and independent lives

The brain considers activity candidates according to need, goal/obligation, emotion/relationship, practical suitability and preferences (reuse prior utility blend and urgency tiers; do not introduce competing scores). Goals suggest candidates; activity coordinator validates resources, travel, participants and availability; knowledge filters what an actor can plausibly propose; hidden feasibility failures return only safe reasons. Recent experiences update preferences/skill and appraisal, with bounded adaptation. A woman may prioritize personal projects over dating or decline a group invitation. Seasonal opportunities, business hours, finances and weather alter availability. If a goal is blocked, use prior bounded planning (depth 3, cap 32 expansions as proposals), alternatives, defer or abandon; no exhaustive search of all possible futures. Critical needs and commitments remain considered outside ordinary candidate cap. Distant rendering cannot alter decision cadence or social/economic outcomes. Background work only batches behavior when causal equivalence is preserved.

### 3.6 Economy and household boundaries

An activity may consume or produce money, items, skill, needs recovery, observable experiences and relationship evidence, but it must send effects to the authoritative owner. Work pays for validated completed or explicitly prorated work; business/household ledger records matching transaction references. No duplicate wage/reward, negative unauthorized balances or item duplication; a permitted debt/credit model would need separate explicit economy design. Prices, wages, inventory rules, business staffing and room layouts remain later detailed world specifications. Avoid financial deadlock by ensuring feasible basic recovery options or valid alternatives, not silently generating money. Shared chores, meals and room changes are actual activities with capacity, privacy, agreements and timing; not generic global satisfaction increments. Phone games reuse the same activity/goal/reward contract, remain optional and use fictional bounded rewards only.

### 3.7 Integrated scenario: a summer festival

Character 04 plans to attend a local event and invites 07, who has a work shift. 07 counteroffers a later time; 04 accepts, records the new agreement and reserves only feasible resources. 02 independently attends earlier with a friend. Rain closes the original outdoor venue; the event owner commits a changed location/time or cancellation and sends notices. Only recipients who observe/read the notice know it. 07 is still working and misses the notice until her break. Her brain weighs work obligations, travel and personal goal; she can message 04, reschedule or decline. 04 may feel disappointed or relieved depending on her expectations. The pair's reliability evidence derives from actual actions, available information and agreement terms; no automatic neglect penalty for weather or a message she could not see. The player may join, continue an unrelated hobby, or skip to the next opportunity. All actual communications, activities, costs, changes and observations are recorded. Post-conclusion review reveals the real chain; it cannot invent what might have happened under a different choice.

## 4. Cross-system interfaces and continuity

| Trigger | Knowledge/conversation | Activity/goal and intelligence |
| --- | --- | --- |
| Arrival | Establish eligible initial observations/contacts | Instantiate selected actor state, valid bed/location, generated goals |
| Invitation | Actual utterance, recipient may learn proposal | Independent acceptance, reservation, commitment only when valid |
| Misunderstanding | Claim with lineage, uncertain belief | Appraisal and eligible clarification, no forced state change |
| Unread message | Delivery, no automatic reading | Sender may infer only permitted cues; expiry or independent plans |
| Changed venue | Valid notice/observation | Revalidate travel/reservations and alternatives |
| Withdrawal | Actual communication or authoritative withdrawal event | Immediately stop applicable authorization and release reservations |
| Day 90 | Review only after explicit playthrough conclusion | Continuing worlds preserve goals, promises, time and pending messages |
| Save/reload | Preserve actual text, channel state, evidence roots, memory index | Preserve active action, progress, reservations, IDs and random streams |
| New summer | New world knowledge and history | New generated conditions; permitted global discoveries/templates persist separately |

Player-facing journal, calendar, phone and optional guidance show only permitted information. Post-game causal review has privileged read-only access after explicit conclusion, not access for autonomous NPC decision-making. Keep the actual journal sufficient to reproduce the facts and actual utterances. Long-world archival/retention size policies and final save schema are not settled. Preserve accessible snapshots or fail transparently if content versions unavailable; do not invent missing text during review.

## 5. Planned verification scenarios

These scenario IDs extend the earlier CI-01–24 on paper, not independent test obligations or executed results. Map to existing Lydite LLLN-AI-001, LLLN-EMO-001, LLLN-REL-001, LLLN-TIME-001, LLLN-PHONE-001, LLLN-REPLAY-001, LLLN-MOD-001, LLLN-GEN-001 and LLLN-GAME-001 as applicable.

| ID | Expected result |
| --- | --- |
| MCA-01 | Private event produces no observation for ineligible actor; public post not automatically known to all. |
| MCA-02 | Delivered unread message does not grant full content knowledge; explicitly permitted preview may grant only preview facts. |
| MCA-03 | Three relays from one witness count as one root, no confidence inflation. |
| MCA-04 | Independent conflicting evidence yields disputed state; correction updates belief without rewriting events. |
| MCA-05 | Old location observation becomes stale; historical event remains accessible to permitted owner. |
| MCA-06 | Forgetting/summarization preserves active agreements and protected significant memory history. |
| MCA-07 | Confidential known information can be deliberately disclosed with consequences; inaccessible channel cannot be read. |
| MCA-08 | Share cooldown and lineage prevent autonomous rumor storms; material correction remains eligible. |
| MCA-09 | Player choices are meaningful and valid; fewer than 3 shown if fewer eligible; no fabricated options. |
| MCA-10 | Stale response cannot accept expired invitation; visible explanation and refreshed options. |
| MCA-11 | NPC-NPC private conversation uses independent intent and reply; no player visibility until proper reveal/review. |
| MCA-12 | Group membership and per-member read states enforced; leaving preserves only legitimately learned prior knowledge. |
| MCA-13 | Text variants respect knowledge, character profile, locale and intent; missing variant falls back safely. |
| MCA-14 | Saved/resumed conversation emits actual message and effects once; no repeated reward or promise. |
| MCA-15 | No runtime LLM or arbitrary code in content; invalid typed slot/command rejected. |
| MCA-16 | Major player response remains pending/expired or pauses on skip; no forced agreement. |
| MCA-17 | Conflicting participant/resource reservations rejected atomically; expired hold releases. |
| MCA-18 | Travel, weather or closure invalidates activity gracefully; no teleport, double booking or unprovided-service charge. |
| MCA-19 | Withdrawal stops applicable activity permission; valid settlement and reservation release exactly once. |
| MCA-20 | Partial activity progress/pay follows declared rule; no duplicate ledger transaction on retry. |
| MCA-21 | Goals advance only from actual qualifying evidence, recurring goals have distinct occurrence IDs. |
| MCA-22 | Blocked goal finds valid alternative or defers/abandons; no zero-time loop or forced consent. |
| MCA-23 | Identical input policies and seed yield same consequential timeline on normal/accelerated time and any camera position. |
| MCA-24 | New world starts separate; continuation retains active goals, promises, messages and knowledge. |
| MCA-25 | Linked twins retain separate memories, conversations, goals and independent consent. |
| MCA-26 | Growing installed library does not instantiate inactive characters; candidate/recall/turn bounds preserve mandatory events. |
| MCA-27 | Post-conclusion review contains actual recorded private dialogue, lineage and causes; live gameplay cannot query privileged records. |
| MCA-28 | Phone game and other optional rewards credited once; core progress not blocked by minigame avoidance. |

## 6. Design audit and unresolved decisions

Intent review: preserves mechanical-first autonomy, 3–5 context replies, no typing, NPC-to-NPC privacy, independent character goals, 13 official women and community templates, all relationship structures, continuous time, rarity neutrality and review boundary. No new game systems are mandatory prerequisites beyond existing scope.

Consistency review: objective fact vs utterance vs belief vs recall; source deduplication; confidentiality vs technical access; expired belief vs false belief; dialogue intent vs accepted commitment; player control vs NPC autonomy; activity proposal vs reservation; actual duration and settlement; goal progress vs arbitrary grind; bounded work vs consequential event fidelity. The prior 5-minute logical decision cadence remains camera-independent; no separate background choice algorithm. Existing canonical records and feature IDs are preserved.

Numerical assumptions are proposed: evidence thresholds, ordinary memory half-life, 128-entry active cache, repeat cooldown, turn bursts and activity duration ranges. Final rules require balance/design approval and later empirical validation. Open: full topic/line corpus, 13 actual voices and biographies, complete action catalog and world map, detailed economy/household rules, localization/asset standards, actual Ink and save contracts, phone application UX, precise time scales, long-world storage retention and performance. No game source, asset, executable test or workflow changes. No claimed test pass or hardware benchmark.
