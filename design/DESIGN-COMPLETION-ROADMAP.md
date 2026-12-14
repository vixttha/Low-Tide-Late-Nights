# Low Tide, Late Nights — Design completion roadmap, Revision 3

December 14, 2026. Paper-design inventory and synchronization only. Baseline 6ceb9407a1fe0c722abd8ac4fd3c3243ac49049b. All 14 idea records (12 adopted, 2 rejected) and 22 feature records inspected at that revision; all feature lifecycle/implementation/testing statuses planned. All ten live heads inspected; recursive file inventories for seven auxiliary/game branches, Provenistem and A.R.C.H; empty template root/contents verified previously. No runtime, native validator, source qualification, release or advanced testing. No new ideas/features, implementation authorization or new product scope. [Decision register](DESIGN-DECISIONS.md) remains canonical for owner decisions; roadmap is sequencing guidance, not a new approval gate.

## Reserved component
Owner requested the LTLN Reusable Character Template v0.0.0.1 as a separate reusable LTLN-native component, developed together with the game later. Actual reserved branch [LTLN-Reusable-character-template-v0.0.0.1](https://github.com/vixttha/Low-Tide-Late-Nights/tree/LTLN-Reusable-character-template-v0.0.0.1), root 38eda2ea9d38615a007ec090e2cd9b234403f74a, empty Git tree 4b825dc642cb6eb9a060e54bf8d69288fbee4904, no parents or files. Version label is a reservation, not a release. Leave branch empty until explicit development authorization. [Paper standard](CHARACTER-DESIGN-STANDARD.md) and [blank sheet](CHARACTER-DESIGN-TEMPLATE.md) remain in Provenistem. Future shared contract/schema, package format, reusable definitions, validation and creator documentation belong to the component; authoritative simulation, runtime loader integration and state mutation belong to game. Same declarative interface for official/community characters; no duplicate game brain, no new repository or universal BNAI product. Co-develop versioned compatible contracts, fixtures and runtime consuming them later; version pins and distribution strategy still to design. Do not treat branch dependency as an installed package. Official unpublished content remains protected under LLLN-LIC-001, not put on public template branch. No protected workspace authorized yet.

## Baseline inventory at audit
| Branch | Role / observed scope |
| --- | --- |
| main | Two files README and MIT LICENSE, no game implementation. |
| Provenistem | Canonical planning library, 14 ideas / 22 features, 10 existing design documents before this roadmap. |
| A.R.C.H | Existing v0.0.1.2 observation and coordination; nine recorded before refresh, ten live. |
| LTLN-Reusable-character-template-v0.0.0.1 | Empty independent root, reserved only. |
| Brand-Identity | 20 files, branding workspace, not game production assets. |
| Code-Stack | 32 files, technology review workspace; exact compatibility not yet established. |
| Lydite-Test-Vault | 34 files, existing planning contracts; 126 paper cases across designs not executed. |
| Veraphify | 14 files, verification workspace; no new qualification. |
| readme-hq | 35 files, documentation workspace; no new release or public game README. |
| milestone-1-foundation | 40 files including premature code and CI, frozen/withdrawn, PR #1 closed and unmerged, formal retirement pending nine-category dependency clearance. |

No open PRs. Branch roles above are descriptive project planning, not new A.R.C.H lifecycle classifications or workspace decisions. A.R.C.H must observe the resulting Provenistem tip after publication; its own observed head is necessarily the pre-publication parent. Preserve prior observation history.

## What is established on paper
- Locked 10 original categories, 40 reconciliation answers, 72 dispositions, 13 official templates, 5–8 featured per world, 1–3 present, independent optional twins, rarity selection probability only, adult tasteful content.
- Detailed drafts: brain, emotions, relationships, memory, conversations, activities/goals, cast generation, calendar, household, town/economy, phone, games, progression, endings and post-game review. These fifteen system descriptions overlap 10 detailed canonical features and partial others; not fifteen implemented or fully approved features.
- Reusable 20-part authoring template and shared field contract completed at paper level; zero completed individual official sheets.
- Visual direction (48x48 world tile, pixel/anime interaction, modular wardrobe) confirmed; asset resolutions/counts proposed. Licensing policy resolved (MIT reusable engine, reserved official content, creator-selected mods, third-party terms); release legal review and clearance remain.
- Detailed draft counts by feature: 10 detailed (002,004,005,006,007,010,012,016,017,019), 9 partial (001,003,008,009,015,018,020,021,022), 1 template complete/roster incomplete (014), 1 verification plan (011), 1 deferred representative slice (013). No numeric overall percent inferred.

## Remaining paper design — all 22 features
| Feature | Remaining specific deliverable |
| --- | --- |
| FEAT-000001 | Module/service interfaces, event ordering at simultaneous timestamp, command/effect ownership, deterministic RNG, recovery and performance budgets. |
| FEAT-000002 | Exact season/calendar pacing, pause/skip UX and tuning; chapter boundary integration with event priority. |
| FEAT-000003 | Condition grammar/operators/types, knowledge scope, diagnostics, recursion/complexity and authoring examples. |
| FEAT-000004 | Full shared need/goal/action catalog, trait mapping, work/rest tuning and feasible action coverage; no new brain per woman. |
| FEAT-000005 | Final belief/memory fields, retention and source evidence tuning, sample gossip corpus; privacy/observation rules. |
| FEAT-000006 | Final relationship/appraisal parameter ranges and authored milestone/repair content; consistency with individual boundaries. |
| FEAT-000007 | Message/call/social UX, notification policies, content/locale and visibility coverage. |
| FEAT-000008 | Save/profile schema, atomic checkpoints, migrations, missing mods, archive/retention/branch recovery policy. |
| FEAT-000009 | Paper package/API contract, manifest/version compatibility, security and fallback design. Executable schema/validator/importer co-developed later, not required now. |
| FEAT-000010 | Cast weights and circumstance tables tied to actual sheets, initial history/arrival/housing validation, onboarding settings. |
| FEAT-000011 | Trace 126 existing paper cases to requirements, design future public runner test strategy, bounded acceptance criteria; no execution/qualification. |
| FEAT-000012 | Full activity/job/business/item/event catalog, household arrangements, resource balance and optional scope decisions O04–06. |
| FEAT-000013 | Select representative future gameplay slice and acceptance once full design is stable; no prototype now. |
| FEAT-000014 | 13 completed private creative sheets (260 sections), roster balance and twin invariants; asset briefs, no production. |
| FEAT-000015 | Presentation bridge commands/views, asset IDs/cache/budget/format/fallback and renderer integration. |
| FEAT-000016 | Authoring conventions, scene/storylet corpus plan, personal milestones, dialogue coverage/localization, outcome composition. |
| FEAT-000017 | App navigation layouts and minigame rules/rewards and NPC play, O07 resolution, first release app scope. |
| FEAT-000018 | Walk-to-interaction transitions, portraits/group stage layouts, choice/interrupt behavior, accessibility. |
| FEAT-000019 | Player identity O01, onboarding, settings, progression and save/review UI, ending screens and accessibility. |
| FEAT-000020 | Town identity/map and residence architecture/layout O02/O03, actual tile geometry on paper, paths and privacy. |
| FEAT-000021 | Art bible, animation/wardrobe standards, environmental presentation, music/voice/sound design O09 and production estimates. |
| FEAT-000022 | Supported stack/platform version review, offline packaging, dependency notices and mod distribution, free/paid and release scope O11; legal activation later. |

## Decision packages still open (eleven, not another questionnaire)
O01 player identity; O02 town; O03 residence; O04 optional player business ownership; O05 health scope; O06 debt/credit; O07 phone game catalog/rewards; O08 official roster; O09 audio/voice; O11 distribution/first release; O12 optional graphical editor. O10 resolved policy with legal release prerequisites. Do not reopen the 40 votes or 72 question dispositions; no new owner votes recorded by this audit.

## Recommended order (paper only; revised owner direction)

A. Cohesive creative foundation: [setting and gameplay reconciliation](COHESIVE-CREATIVE-DIRECTION.md). Use [Creative Foundation Repair](CREATIVE-FOUNDATION-REPAIR.md): real-state fictional-town candidates, emotional atmosphere, residence premise, local/visitor origins, player role, meaningful gameplay. No Carolina assumption. Do not begin isolated individual character sheets.
B. Design town and residence spatial relationships together with concrete activities/jobs/items/events and a small recurring gameplay library. Walk through example days, weeks and seasonal transitions; iterate setting and ensemble-level role needs. Resolve O01–O07 where relevant, propose rather than assume. No new scope or actual asset production.
C. Once setting, residence and playable experience form a coherent reviewed foundation, design original ensemble collectively, then 13 individual sheets in authorized protected workspace. Explicit cultural identity fields and compatibility; no racial stereotypes, quotas or mechanical ethnicity effects; no premature names.
D. Complete visual, audio, UI and technical paper contracts using the actual setting/content dependencies; research compatible stack, no code/testing. Retain O09/O11/O12 choices.
E. Assemble master GDD referencing authoritative designs, review all 22 features and 126 planned scenarios, future representative validation scope and development roadmap. Development and reserved template branch remain frozen until explicit authorization.

This sequence replaces the earlier "women next" recommendation, not the locked cast or any prior decision. Iterate A–B together; creative foundation review before C is a design dependency, not a new bureaucratic gate. No arbitrary overall percent.


Nine paper repairs are documented; refine state/town/residence/playable life before individual sheets. Proposed pace and asset scope require later tuning. No development.
