# Low Tide, Late Nights — design reconciliation and mechanical systems

Planning only. No game implementation, asset production, runtime benchmark, release or qualification is authorized. Original catalog revision: e9473359461bc627af9406256f5e20cb0d8eae20. Canonical idea and feature IDs are retained; historical rejected alternatives remain unchanged. The owner's current requirements supersede old fixed five-character and four-slot premises.

## Baseline
- LLLN-LAW-001 Rarity Neutrality: selection probability only, not quality, worth or content.
- LLLN-PRINCIPLE-002 One World Many Outcomes: one interconnected simulation, not disconnected routes; millions of meaningful possibilities are a goal, not a measured result.
- 13 official adult women: 01 ambitious, 02 social, 03 intellectual, 04 athletic, 05 creative, 06 independent, 07 caretaker, 08 mysterious, 09 troublemaker, 10 perfectionist, 11 free spirit, 12A protective/calculated twin, 12B expressive/mischievous twin. No names retained. FEAT-000014 contains the locked 20-part standard.
- Unlimited compatible template library in principle; instantiate only selected characters. Draw 5–8, 1–3 initially present, remaining 2–7 arrive later. Both/either/neither twins, reusable linked-character rules; departures do not spawn unselected women.
- Continuous 90-day chapter, meaningful personal conclusion, conditional continuation, fresh worlds separate; selected progression, discoveries, templates and unlocks persist across summers. Returning preferences influence ordinary selection, no guarantees.
- Pixel-art topdown 48x48 tiles; detailed realistic-proportion anime portraits during conversations; varied body types, signature style, modular wardrobe, autonomous outfits, tasteful fan service, all adults, no nudity or explicit sexual content.
- Godot 4 .NET presentation, in-process pure C# simulation, Ink, SQLite, declarative JSON; exact compatible versions subject to Code Stack review. No LLM, cloud AI or mandatory network in gameplay.
- MIT engine remains; official art/writing/content reserved under proposed limited-use terms; community creators choose explicit licenses, third-party rights remain separate. See [LLLN-LIC-001](LICENSING.md); release text and actual rights clearance pending. No CC-BY-SA grant.

## Eight interconnected systems (proposed detailed design)
| System | Owns | Connects to |
| --- | --- | --- |
| Mechanical NPC brains | FEAT-000004 | 000001–000003, 000005–000007, 000012 |
| Dynamic emotional system | FEAT-000006 | 000004–000005, 000018 |
| Relationship webs | FEAT-000006 | 000005, 000007, 000008, 000016 |
| Speedrunning and relaxed gameplay | FEAT-000002 | 000004, 000012, 000019 |
| Simulated smartphone OS | FEAT-000017 | 000007, 000012, 000019 |
| Mechanical conversations | FEAT-000016 | 000005–000007, 000018 |
| Post-game analysis | FEAT-000019 | 000008, 000005–000007 |
| Phone games | FEAT-000017 | 000012, 000004, 000007 |

1. NPC brain: immutable template + independent runtime state; needs, traits, moods, memories, knowledge, goals, relationships and opportunities. Recommended utility scoring over eligible actions, state-machine execution, bounded planning only when useful. Respect obligations, time, travel, reservations and interruption; commit validated effects, update memory/knowledge, reevaluate only at meaningful boundaries. Nearby detailed, background efficient. Do not run brains for unselected templates.
2. Emotions: common extensible library (happiness, anger, sadness, joy, jealousy, loneliness, fear, resentment, pride, relief, hope, embarrassment, suspicion and more). Record cause, intensity, target, interpretation, expression, duration and decay. Mixed emotions can coexist; stable traits distinct from mood, emotions, beliefs and long-term bonds. The same event may produce different reactions. Do not treat feelings as a universal romance score.
3. Relationships: directed graph, separate explicit mutual agreements, individual attraction/preferences/boundaries, autonomous NPC relationships. Exclusive, secret, consensual multi-romance, platonic/solo are derived configurations with independent transitions and possible endings. A character may change willingness with history but can refuse; consent is not purchasable or guaranteed. Support friendship, conflict, estrangement, breakup, repair and continued independence.
4. Pacing: continuous simulated calendar, adjustable speeds, pause, sleep, optional skips to next meaningful event. Focused and relaxed play share underlying rules. Skipped periods still resolve important events, communications, needs and promises. Day 90 offers conclusion or coherent continuation; full hidden-information review only after explicit conclusion. Distinguish active playtime from simulated time; optional goals and completion records.
5. Phone: reusable simulated shell, app lifecycle, contacts, navigation, notifications, accessibility, messaging, calls, group chats, stories, calendar, maps, weather, wallet, notes, tasks, settings and games. All apps consume authoritative time/state; no actual network stack. Per-participant access, delivery/read timing, muting/blocking and contextual consequences.
6. Dialogue: authored fragments and Ink scenes; eligibility by speaker knowledge, personality, relationship, history, time and context, choose intent and text variation; ordinary player responses 3–5 contextual choices without free typing. NPCs initiate private/group/direct conversations without player. Log actual text and validated effects; avoid repeated/inconsistent dialogue; no generative runtime.
7. Replay: record actual events, decisions, text, participants, information transfers and causally linked consequences. Post-conclusion timeline, private conversation review, relationship changes, optional decision trace and outcomes. Show what happened, not fabricated alternate histories. Preserve privacy during continuing play; no deterministic counterfactual claims.
8. Phone games: optional fictional puzzles, arcade, strategy or competitive tournaments; reusable app interface, local scores and NPC participation/skill; bounded fictional rewards, one authoritative transaction per achievement. No real-money payments or gambling. Skip or avoid without blocking core experience.

## Open design choices (recommendations, not locked numbers)
Population probabilities 25/35/25/15 for 5/6/7/8, conditional twin weight 1.25, contextual arrival windows and capacity-aware modular residence. Proposed dates May 25–June 15, adjustable time scale, activity duration defaults, private/shared rooms, autonomy and shared expenses. Sprite 48x96 canvas, 1024x1536 portrait, 16 expression tags, six-frame directional walking are starting proposals only. Round 9 C/C/C/C/C is a recommended interpretation, not a separate recorded owner vote. Final numerical rules, scheduling, economy, emotional mechanics, relationship dimensions, asset standards and mod security remain paper design work; official content policy is specified in LLLN-LIC-001.

## Tooling
Code Stack and Lydite are independent workspaces; they do not become game dependencies. Public GitHub-hosted runners only for approved execution. Accidental milestone-1-foundation PR #1 is closed/unmerged; branch preserved, withdrawn and frozen in A.R.C.H; native retirement gate pending. Do not resume implementation.

## Detailed character intelligence

[Character Intelligence Design, Revision 1](CHARACTER-INTELLIGENCE.md) specifies the three interconnected brain, emotion and relationship responsibilities, worked examples and planned verification cases. It is a paper specification; tuning defaults remain proposed.

## Memory, conversations, activities and goals

[Memory, Conversation, Activity and Goal Design, Revision 1](MEMORY-CONVERSATION-ACTIVITIES.md) expands the remaining character foundations, preserving the character intelligence specification and linking 28 planned scenarios to existing Lydite contracts. Numerical defaults are proposals.

## Consolidated design decisions

[Design Decision Register, Revision 7](DESIGN-DECISIONS.md) preserves the confirmed categories and 40 reconciliation answers, resolves the redundant 72-question questionnaire into decisions versus design work, and maps all 22 features to remaining deliverables. Read before proposing further questions. No change to implementation or testing status.

## World simulation

[World Simulation Design, Revision 2](WORLD-SIMULATION.md) specifies generation, time, household and town/economy contracts, with proposed balancing and 24 planned cases. See [Decision Register, Revision 7](DESIGN-DECISIONS.md) for outstanding creative decisions. All implementation statuses remain planned.

## Player experience and replayability

[Player Experience and Replayability Design, Revision 1](PLAYER-EXPERIENCE-REPLAY.md) expands smartphone OS, phone games, progression, endings/continuation and actual post-game causal analysis using verified technical documentation and developer/research references. All new parameters remain proposals; O07 open, O10 policy resolved. 30 planned scenarios only.

## Reusable character design

[Reusable Character Design Standard](CHARACTER-DESIGN-STANDARD.md), [blank authoring sheet](CHARACTER-DESIGN-TEMPLATE.md) and [generic paper review](CHARACTER-TEMPLATE-REVIEW.md) preserve the exact 20-part contract and map it to shared simulation, narrative, asset and mod responsibilities. Template complete on paper; 13 official designs remain open (O08). No runtime schema/loader or assets created.

## Component workspace and remaining design

The owner reserved an empty independent [LTLN Reusable Character Template v0.0.0.1 branch](https://github.com/vixttha/Low-Tide-Late-Nights/tree/LTLN-Reusable-character-template-v0.0.0.1). Paper definitions stay here; game and template will be co-developed only after explicit authorization. [Design completion roadmap](DESIGN-COMPLETION-ROADMAP.md) reconciles the complete catalog and remaining paper work.


## Cohesive creative direction

[Creative direction reconciliation](COHESIVE-CREATIVE-DIRECTION.md) establishes owner-directed priority: warm town, culture/geography, residence and playable life with ensemble fit before individual official women. Prior archetype labels are placeholders, not final character concepts. Existing mechanical systems remain shared. Explicit identity fields are proposed within the 20-part sheet; setting and demographic details remain open. No development authorization.


## Nine creative-foundation corrections

[Repair](CREATIVE-FOUNDATION-REPAIR.md) is current paper refinement for setting, residence, gameplay, ensemble, identity, strict absence, pacing and art scope. All mechanics and roster IDs remain; no state locked, no game development.
