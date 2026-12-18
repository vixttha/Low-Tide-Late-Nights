# Character Visual Design Standard — paper review

Assignment date: 2026-12-18. BNAI reference `07e904cde9ea4f727c9b48c854cc8c79aeaddfdb`; art-bible baseline `a407dbf0f6cb2bb8c0ba50d97d32a3b1f9deb323`; canonical design records observed at `893c0d343faadca523a7c3c221861784fe886214`.

Scope: establish six public-safe art direction areas after owner-selected A + B + C + E. One agent, Head → Worker → Validate → Internal Auditor → Head. This is same-agent paper review, not an independent visual audit, runtime test or qualification.

## Pass 1 — Requirements and source compatibility

| Review responsibility | Result | Evidence in standard |
|---|---|---|
| Facial anatomy and individuality | Paper pass | VDS-01: named construction landmarks, invariants vs expression; twin exception. |
| Body proportions and diversity | Paper pass | VDS-02: scale, believable anatomy, pose, body diversity without a quality ranking. |
| Hair, eyes and skin rendering | Paper pass | VDS-03: base palette/materials, variants, contextual light, natural variation. |
| Clothing and fashion construction | Paper pass | VDS-04: garment construction, independent personal style, layered compatibility and safe fallback. |
| Linework, shading and lighting | Paper pass | VDS-05: style hierarchy, value, coherent scene lights and material/scale translation. |
| Expressions, posing and body language | Paper pass | VDS-06: visible cues, neutral identity, weight/contact, shared fallback and no private truth/automatic consent. |

Reconciled C5 and C7, FEAT-000014/015/018/021, reusable character standard and template, and LLLN-LIC-001. No new template parts, body quotas, names, official art, production art size/animation count approval or mechanical requirements. Existing 48×48 world tile distinct from proposed 48×96 sprite and 1024×1536 portrait. Confirmed 13 official packages with optional twins, active 5–8 and rarity probability only. Public-safe generic standard; protected authored character material remains private, workspace not yet established.

## Pass 2 — Adversarial paper cases

Each hypothetical case below was compared manually with the corresponding requirement. "Accept conditionally" means the paper scenario is compatible, not that any actual character or artwork passed. "Reject" is the expected correct disposition for the failing design scenario: the standard provides an actionable rejection reason. No drawings, assets, code or executable tests were created.

| Case | Hypothetical input | Paper disposition | Rule | Rationale |
|---|---|---|---|---|
| V01 | Two unrelated adults have identical neutral facial structure but different hair and makeup. | Reject | VDS-01 | Strip color/hair/accessories; distinct structure required for non-twin designs. |
| V02 | Illustrated twins share a face and intrinsic hair color/length, but wear different hairstyles and act independently; one may be absent. | Accept conditionally | VDS-01 / 03 / 06 | Preserves deliberate twin invariants and independent actor behavior; actual visuals remain untested. |
| V03 | A taller woman's casual illustration has long limbs; seated illustration shortens her limbs and torso for a fashionable pose. | Reject | VDS-02 / 06 | Preserve anatomy, ground/support relationship, and relative proportions; perspective is not an excuse for structural drift. |
| V04 | Two adults have similar builds but distinct facial structures, styling, body language and motivations. | Accept conditionally | VDS-01 / 02 / 06 | Body shapes may overlap; no quota or body-quality hierarchy, assess total identity. |
| V05 | A woman is depicted in cool shade and warm interior light using different apparent colors derived from the same intrinsic palette. | Accept conditionally | VDS-03 / 05 | Neutral base anchor remains canonical; scene light, not race or identity changes, affects apparent color. |
| V06 | A permanent cheek mark moves sides and eye geometry/iris color change between expressions, without any authored change. | Reject | VDS-01 / 03 / 06 | Landmarks and permanent mark location cannot drift; distinguish actual anatomical sides from screen coordinates. |
| V07 | Rainwear overlays hairstyle and seated pose, leaving a clipping or missing-clothing gap. | Reject | VDS-04 | Use compatible hair/outerwear/pose or an authored complete safe fallback; never missing coverage. |
| V08 | Two women independently favor some of the same garment styles or palette colors; each has contextual outfit choices. | Accept conditionally | VDS-04 | Individual wardrobe language is not mandatory unique items, quotas, or rarity-based asset allocation. |
| V09 | Two characters in the same group illustration have unrelated key-light directions and exaggerated identical gloss on all materials. | Reject | VDS-05 | Apply scene-motivated lighting and consistent material distinctions; no gloss/filter substitution for construction. |
| V10 | A simplified sprite omits tiny freckles while retaining silhouette, hairstyle and compatible clothing; detailed portrait preserves the mark. | Accept conditionally | VDS-03 / 05 | Same identity translated at scale; exact export-size proposals remain open, not asserted tested. |
| V11 | A polite smile is displayed as proof of attraction, agreement or hidden thoughts; character assumes a suggestive pose regardless of task. | Reject | VDS-04 / 06 | Visible cues never confer consent or private knowledge; posture/clothes follow actual context and personal boundaries. |
| V12 | A character uses a compatible shared attentive portrait and resting animation with reduced-motion alternative, rather than unique assets for every emotional label. | Accept conditionally | VDS-06 | Coverage through compatible same-person shared/variant mapping permitted; no asset quotas or runtime claim. |
| V13 | Rare character templates receive more elaborate body/facial construction, exclusive quality tiers, and better wardrobe coverage solely because of rarity. | Reject | cross-area | One quality standard; content proportional to character context, not selection weight. |
| V14 | The artist submits unpublished official art and a full original character biography to the public planning branch. | Reject | cross-area | Rights and publication limitations preserved; only generic public-safe design standard is authorized. |

All fourteen scenarios have a determinate paper disposition and actionable rationale. The six areas each specify a design goal, construction, existing record locations, acceptance examples and rejection examples. Reconciled cross-area cases: non-twin face uniqueness is not mandatory unique body shape, twins' face invariant overrides the non-twin comparison; same hair length does not imply same hairstyle; appearance under light is distinct from pigmentation; wardrobe/pose compatibility outranks compositing; observable cues do not imply privileged facts; pixel simplification is not identity substitution. Checked 13 × 12 / 2 = 78 unordered pairs, one twin pair and 77 non-twin comparisons, planned once actual designs exist.

## Pass 3 — Scope and readback plan

Before publication: compare all branch refs to this preflight, inspect proposed changed paths and JSON; verify links/identity/state, no protected creative content or other branch effect. After the guarded non-force ref update: inspect exact remote commit and all files; compare refs again. Record only observed results in a follow-up receipt anchored to the exact candidate. This paper review does not claim that future publication has occurred.

## Remaining matters

- Final artistic identity requires visual samples/actual artwork and owner review in a suitable protected workspace.
- Final ensemble assignments, individual faces and bodies, palettes, garments, expression references, asset counts/resolutions, animation rates, and production tests are not yet decided.
- No independent artist review, executable/CI test, legal clearance or qualification claimed or required for this documentation-only assignment.
- Next recommended work: ensemble-level diversity and character contrast against the latest canonical setting and simulation design; not automatic permission to create official assets or identities.

## Actual post-publication verification

Verified documentation candidate [`f6a2066fd861a9af74c6feaf11067de13991b25f`](https://github.com/vixttha/Low-Tide-Late-Nights/commit/f6a2066fd861a9af74c6feaf11067de13991b25f) with tree `5acdef7b84437f021c1d172f75ef013829552ea7`.

| Check | Actual result |
|---|---|
| 1 — Design completeness | PASS at paper level: six required named areas, each containing a design goal, required record, acceptance and rejection criteria; mapped to existing template parts and source feature records. |
| 2 — Review and structural checks | PASS at paper level: fourteen hypothetical cases reviewed without creating assets; checked six section IDs, case count, 78/77 comparison arithmetic, 18 local link occurrences, 13 pinned design-source link occurrences, JSON parsing, entrypoint and ownership matching, installation identity, direction selection and zero completed individual packages/assets. |
| 3 — Repository integrity | PASS: exact candidate parent and tree verified, all nine regular files matched prepared source and blob identity before and after guarded non-force ref update; eight intentional changed paths (six modified, two added); historical setup evidence unchanged; all ten other branch refs preserved including main at `09d1fe796df3ae08262967dd46e540c91a785e3c`. |

| Verified candidate path | Blob SHA |
|---|---|
| `AGENTS.md` | `e8bad10a078e37639bbdee7b27d4dbee070d53e2` |
| `ART-BIBLE.md` | `59b9d4f3a3d680b958bc3b16454d2ef49e610fd6` |
| `README.md` | `b948bcdef2e9a4fe7931cedfa55f0578f12e19d0` |
| `SETUP-EVIDENCE.md` | `0c2f5831a59763921b8e19404747a98af2696743` |
| `VISUAL-DESIGN-STANDARD.md` | `1ccdd023ddbf49ec534f4aec82d9b28b47d3a814` |
| `VISUAL-STANDARD-REVIEW.md` | `3c576242aef554190f9a2f83bca680b7bdc09321` |
| `WORKFLOW.md` | `1dc0e7f1b4fa132725d7e492ad2f1cb658341493` |
| `install-manifest.json` | `24a43cdbf5da67fa41e7f483510eaaf39cf828d8` |
| `state.json` | `a19d4413767785160a42585b16cb4f6fa24670dd` |

Checks used GitHub connector reads plus in-memory structural/content comparisons and same-agent manual paper review. Actual images, independent artistic review, game execution, CI, formal qualification and legal clearance were not performed. No runner needed for documentation-only scope. This evidence-only follow-up changes only the review record; verify its actual ref externally after write.
