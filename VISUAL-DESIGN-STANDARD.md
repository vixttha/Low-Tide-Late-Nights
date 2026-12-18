# Low Tide, Late Nights — Character Visual Design Standard

**Status:** established working paper standard under the owner's six-area design assignment (2026-12-18). The owner selected the combination **A + B + C + E**; the rules below are the artist's authored elaboration of that direction, not separate owner votes or approval of any official character or picture. No assets, final character identities, game code, production specifications or publication rights are established by this document.

## Artistic identity

A detailed, grounded anime ensemble living a coastal everyday life: expressive without cartoon anatomy, beautiful without interchangeable faces, stylish without dressing every person like a fashion model. Each design should communicate who the woman is when she is not talking to the player.

| Selected direction | Responsibility | Boundary |
|---|---|---|
| A — Cinematic anime | Mood, motivated lighting, composition and atmospheric depth | Atmosphere cannot conceal a face or change its identity. |
| B — Semi-realistic anime | Adult facial structure, believable anatomy and material behavior | Natural proportions, not photorealistic skin noise or exaggerated anatomy. |
| C — Premium visual novel | Clean readable linework, expressions, stable portraits and consistent rendering | No cloned base faces, excessive cleanup that erases individuality, or uniform posing. |
| E — Fashion-forward anime | Personal styling, garment construction, textiles and character-specific accessories | Wearable everyday clothing first; never fashion decoration unrelated to character, climate, activity or resources. |

If influences conflict, prioritize canon identity and believable anatomy, then readability and activity context, then expressive presentation and aesthetic polish. The direction applies to detailed anime interactions; pixel sprites translate the identity into a separate simplified visual language. Do not blend two renderers into one generic look or impose one shared facial/body mesh.

### Canonical identity versus visual state

| Category | Examples | Authoring boundary |
|---|---|---|
| Stable identity anchors | Face geometry and landmark relationships; adult proportions; default pigmentation, eyes, intrinsic hair properties; permanent marks if authored | Record once in established template; never silently alter between illustrations. |
| Authored allowed variation | Hairstyles, individual garment choices, accessories, makeup, facial expression range, gestures | Specify compatibility, context and same-person fallback. These choices do not change identity or confer a relationship. |
| Context-dependent state | Light, weather, wet hair/fabric, current outfit, tired or alert posture, visible emotional cue | Driven by actual appropriate circumstances; not a new gameplay system or proof of private emotion. |
| Explicit change over time | Haircut, intentional dye, changed appearance if authorized by later design | Preserve prior version; do not assume an appearance progression mechanic or silently change a canonical invariant, especially for twins. |

For each proposed character, record which anchors are necessary to recreate her, which are allowed to vary, and what distinguishes her without color, wardrobe or accessories. Do not rely on an image generator's seed, text label or color palette to preserve identity. A future art reference is evidence only after it actually exists and is reviewed.

## VDS-01 — Facial anatomy and individuality

**Design goal:** Faces remain distinct and believable even without hairstyle, color, makeup or signature accessories. Use original character construction, not one attractive facial template with different cosmetics.

### Construction
- Establish a proportional skull, jaw, chin, cheeks, forehead, temple and ear placement first. Describe the overall head shape, facial thirds relative to her own reference, and distinctive profile, not a universal beauty ratio.
- Define eye aperture, tilt, spacing, lid fold, brow shape/position and the relationship between brow, nose bridge and cheeks. Keep the eyeball seated in the socket; preserve perspective and consistent interpupillary placement.
- Describe bridge and tip of nose, nostril wings, nasal profile; mouth width, lip contours, philtrum, corner placement and relaxed jaw. Include ears and relative cheek/jaw shape where visible. Apply believable anatomy under stylization.
- Preserve small intentional asymmetries and age-appropriate features when relevant: a slight brow-height difference, uneven smile, freckles or a distinctive nose. Avoid random defects, ornamental scars, caricature and demographic templates.
- Render eyes expressively without making every adult look childlike. Do not treat youthfulness, body shape, ethnicity or conventional attractiveness as a quality score.

### Required record (existing parts 01, 02, 03, 16, 20)
Face construction and landmarks; neutral rest expression; frontal, three-quarter and profile reference intentions; stable distinct features; allowable expression distortions; paired-view notes; exceptions and rationale. State which landmarks separate a woman from lookalikes. Exact proportions are individually authored; no official face assets or measurements supplied here.

### Acceptance
1. Face-only comparison (hair/accessories hidden, neutral expression, same angle and neutral light; grayscale where feasible) must distinguish every non-twin design by structure, not hue. Compare front and profile before accepting similarity.
2. Turnaround check: eye, brow, nose, mouth, chin and ear relationships remain plausible in every viewpoint; mirrored features remain on their correct anatomical side.
3. Expression check: smiling, surprise, speech and fatigue alter muscles and lids rather than replacing the jaw, nose, eye shape or face itself.
4. Identical twins 12A/12B are the deliberate exception to face differentiation. Share identical facial features, and same hair color and length; use distinct styling, wardrobe, gestures and contextual choice without changing the shared facial anatomy. Same hair length does not require same hairstyle. When their common appearance prevents identification, use context or accessible name information rather than forcing invented visual differences.

**Reject:** identical non-twin face constructions with different hair, inconsistent nose/eye spacing, lip/jaw changes across outfits, over-smoothed doll faces, exaggerated childlike features in an adult cast, or prejudicial assumptions from facial features.

## VDS-02 — Body proportions and diversity

**Design goal:** Each adult has a coherent human body, stable scale, recognizable silhouette and natural movement; no single idealized fashion-body template.

### Construction
- Establish adult age context, authored height, head-to-body relationship, shoulder and hip widths, rib cage and pelvis shapes, torso and limb lengths, joint landmarks, hands/feet, body composition and posture. Record relative landmarks or head-unit guides for that person, not a mandatory head-count, height range or weight ideal for the whole cast.
- Support tall, short, slender, fuller-figured, muscular, soft, broad, narrow and other naturally occurring proportion combinations. These are possibilities, not quotas, exclusive buckets or chosen character allocations. Two people can have similar builds and still have distinct faces, interests and style.
- Build shapes from skeleton and masses; place joints at plausible bends, align limb lengths front/side, keep perspective consistent; balances and center of mass must support standing, walking, seated and activity poses.
- Preserve individual silhouette beneath garments; clothing adds volume, drape, compression or structure rather than making the underlying woman a different body. Hands, ankles and neck should fit the person and action. Normal asymmetry and individual posture are valid.
- Depict more than one adult age impression and body type across the ensemble, without fabricating ages or assigning roles, ethnicity, morality, rarity or romantic availability from appearance. Age-related features should be individualized and not caricatured.

### Required record (parts 01, 02, 15, 16, 20)
Height and proportional reference goals; body construction; an age-appropriate neutral dressed full-body view; side/back intentions; silhouette and posture anchors; range-of-motion constraints and garment fit; shared motion compatibility or bespoke adjustments. Add relative height comparison with same ground line and consistent scale after ensemble creation. No default body measurements, asset sizes or character identities are approved.

### Acceptance
1. Neutral silhouettes without hair color or distinctive accessories communicate realistic variation; no rule requires all women's silhouettes to be unique when body similarities are intentional. Their overall identity (face plus body plus contextual styling) must remain recoverable.
2. Standing, seated, walking and work poses preserve limb lengths and body mass; feet, knees, elbows, wrists and hands are plausible. A figure leaning on a railing has convincing contact and balance.
3. Fit comparison between loose, tailored and layered everyday wear keeps underlying proportions consistent. Non-twin similarity is reviewed as ensemble contrast, not body-quality ranking.
4. Scale translation: preserve relative stature and key silhouette cues in pixel gameplay as practicable within shared tile geometry; no arbitrary stretching, no new collision rules, no requirement to expose body detail at sprite scale.

**Reject:** impossible joints, ungrounded pose, inconsistent body size across views, same-body reskins, sexualized camera deformation, or exaggerated anatomy that breaks the selected aesthetic.

## VDS-03 — Hair, eyes and skin rendering

**Design goal:** Rich, recognizable natural variation, with deliberate anime stylization and physically plausible response to light and weather.

### Hair
- Define hairline, growth direction, part, length, texture/curl pattern, volume, characteristic silhouette and intrinsic base palette. Account for scalp where appropriate; construct large hair masses before smaller locks or selective flyaways.
- Respect texture and construction when tied, braided, covered, windblown or wet. Length, density and origin of strands must support the chosen style; ponytails/braids cannot consume impossible amounts of hair. Do not draw transparent hair through garments or shoulders.
- Use broad coherent highlights following strand flow, broken by texture; avoid individually rendered noodle-like strands, uniform plastic gloss or excessive strands obscuring face landmarks.
- For twins preserve same base color and length per existing rule; texture/other shared features follow their authored reference, not an invented mandatory trait. Distinct hairstyles can coexist with shared invariants.

### Eyes
- Specify iris base color and optional pattern, shape, lid thickness, lash treatment and brows. Reflections agree with light source, iris/pupil align to gaze, perspective affects visible iris shape and lid occlusion.
- Prioritize anatomically grounded expression and readable gaze. Catchlights serve lighting, not a fixed glowing eye effect, and need not be identical indoors/outdoors. Avoid identical iris stamps, uncontrolled eye-size shifts, unnatural glassiness or makeup accidentally becoming identity.

### Skin
- Define individual neutral-light base swatches, undertone and shadow/highlight behavior. Establish depth through plane changes, restrained color shifts and selective subtle texture rather than airbrushed wax, noise or overdrawn pores.
- Adult skin permits individual freckles, moles, scars, texture and age cues when intentionally designed. Mark location and permanence; keep them consistent when visible, and respect concealment by clothing or lighting. No demographic inference from skin color or hair texture; identity is separately authored.
- Use neutral daylight for color reference. Under warm sun, cool shade, overcast sky, night lighting or interior lamps, shift apparent color consistently with illumination; do not replace the authored base pigmentation or lighten/darken it selectively as an aesthetic preference.
- Weather effects, makeup and temporarily visible changes belong to variant/state records only if supported and appropriate; do not invent mechanical status or tell the player private facts merely through pigmentation.

### Required record (parts 02, 03, 15, 16, 20)
Neutral-light palette references for hair, eyes and skin; material notes; permanent distinguishing features; default and valid hair/appearance variants; context-specific changes and fallbacks; non-color identity cue. Record actual swatches on the future protected character sheet, not in this generic public standard. Use one authoritative base palette, not duplicate per outfit.

### Acceptance
1. Neutral/daylight, shade and warm-interior comparisons retain appearance identity; lighting changes apparent color but not base records.
2. Hair variants follow construction and do not hide wrong anatomy; eye reflections and gaze agree with scene.
3. Permanent marks remain on correct locations; no accidental mutation across portraits, outfits or lighting.
4. Grayscale/small-scale readability supports recognition without relying only on hue. Pixel palettes simplify material and value; no requirement to reproduce tiny freckles or individual strands.

**Reject:** skin bleaching or color drift, unstable eye color, misplaced permanent marks, impossible hair geometry, oily/plastic highlights everywhere, or fetishized demographic shorthand.

## VDS-04 — Clothing and fashion construction

**Design goal:** A personal clothing language, not one compulsory outfit or a random collection of glamorous costumes.

### Design each wardrobe from lived context
- Derive signature style from independently authored preferences, work/activity, climate, budget, comfort, care habits, practical needs and personal taste. Start with recurring silhouettes, preferred fit, palette relationships, textiles and accessories; vary combinations. Do not infer income, personality or culture from a single garment or use stereotypes.
- Define garment shape, fit and ease, neckline/collar/waist placement, openings/fasteners, seams/edges, layering/occlusion and material. Include correct thickness, fabric weight and how it responds to bending, wind, moisture or support; make closure paths plausible. Use intentional accessories rather than random decorative clutter.
- Design directly on the person's shape. Garments should not erase wider or narrower bodies; no clothing item can be assumed universally compatible merely because a layer name matches.
- Context categories follow Part 15: ordinary everyday, work, exercise, beach, rest/sleep, social/formal and weather/season as relevant. Provide practical modest fallback. Include seasonal layering without assuming final calendar or clothing simulation mechanics. Not all women require every special category; document justified inapplicability and feasible alternatives.
- Respect the existing tasteful, character-dependent fan-service direction and adult non-explicit scope. Attractive swimwear, eveningwear or recreational wear may be appropriate to wearer and setting; no accidental nudity, explicit poses, compulsory revealing outfit or camera emphasis that overrides individual agency.
- Preserve meaningful repetition of favorite and ordinary garments; an ensemble may share brands/style motifs/neutral colors without becoming visually homogeneous. Coordinated twin outfits may occur where compatible and chosen but are not compulsory or evidence of mutual consent.

### Modular representation
Describe base/body reference, garment identity, category, compatible fit/pose and layer order, coverage, material, palette, relevant activity/weather context, accessory interactions and same-person fallback. Hair, outerwear, bag straps, shoes, hands or seating may require specific layer masks or complete authored variants. Choose complete portraits where modular compositing would compromise quality. No runtime layering mechanism, fixed outfit count, outfit-based rarity benefit, actual clothing inventory or renderer is specified here.

### Required record (parts 02, 03, 08, 10, 13, 15, 16, 20)
Personal style brief; signature motifs and ordinary garments; context category map with rationale; garment construction notes and compatibility; stable identity versus variant; safe fallback; intended portrait/pixel correspondence. Keep clothing choice governed by existing autonomous context and preference, not by visual authoring alone.

### Acceptance
1. Garment logic check: a top has real seams/opening, sleeve follows shoulder and elbow, pocket/fastener placement makes sense, skirt/trouser structure respects posture, layered items occlude in the right order. Shoes and bag have appropriate support.
2. Compatibility check: neutral, sitting and activity poses; outerwear and hair; accessory over garment; work and adverse-weather alternatives where appropriate. Invalid fit or coverage fails; choose compatible complete outfit or fallback.
3. Style check: different outfits still look like they belong to the same person; compare everyday, work and social appearance without relying on one costume. Each has the same minimum quality standard regardless of rarity.
4. Context check: selected garments suit the actual world circumstances, preference and availability. No wardrobe assumptions make a character appear in a world where she is unselected.

**Reject:** fused clothes/body, impossible seams or closures, inconsistent pockets, missing clothing due to layer gaps, identical fantasy outfits on unrelated women, over-designed fashion unrelated to routine, or outfits selected solely to satisfy another character.

## VDS-05 — Linework, shading and lighting

**Design goal:** Cohesive premium anime readability with grounded cinematic illumination and purposeful detail, not a glossy filter or painterly noise.

### Line language
- Use deliberate clear contour, selective internal construction lines and controlled edges. Vary weight with overlap, shadow, material and depth; lighter/softer lines on subtle facial planes, stronger separation where forms overlap. No uniform thick outline on every detail, duplicate edges, jagged stray marks or razor-sharp detail at every depth.
- Give expressions, eyes, hair silhouette, clothing seams and hands sufficient clarity. Design line rhythm before adding texture. Preserve distinctive proportions instead of hiding construction behind rendering.
- A group interaction uses the same line language, detail hierarchy and anatomical conventions for all people. Do not render rare characters at higher quality than ordinary ones.

### Shading and material
- Use a restrained, legible value hierarchy: clear light/shadow families, deliberate core/occlusion shadows only where forms justify them, controlled transitions for skin/soft fabric, firmer boundaries on structured materials when appropriate. A balanced cel/soft hybrid is the working preference, not a prescribed shader or numeric ratio.
- Distinguish skin, hair, cotton/linen, denim, knit, rainwear, leather and metal using edge softness, highlight shape, folds and texture in context. Selectively emphasize face and hands; avoid excessive gloss, random bloom, pore noise, ornamental grain, smeared gradients or repeated surface pattern on all materials.
- Avoid over-dark shading that conceals face identity; do not treat hue as the sole separator between touching garments. Control shadow and reflected light coherently rather than exaggerating every feature.

### Lighting
- Neutral reference light establishes canon appearance. Scene lighting may use warm sun, overcast/rain, cool shade, twilight, lamps or night contexts; align key direction, contact/cast shadows and catchlights across characters and environment.
- Use cinematic framing and contrast to communicate moment or weather, not glamorize every ordinary encounter. Avoid ambient effects that erase facial features, flatten skin differences, or misrepresent actual time/weather. Night should be legible without unnaturally glowing skin/eyes. No final grade, lighting shader, monitor profile, game time or export format is promised.
- Keep anime portraits and pixel world consistent in time, weather and basic palette identity while adapting shading granularity independently. Pixel silhouettes and contrast take precedence over importing portrait details or anti-aliasing. Existing 48×48 base world tile is not the sprite canvas; 48×96 sprite and 1024×1536 portrait remain proposals, not newly approved export sizes.

### Required record (parts 02, 03, 15, 16, 20)
Canonical lighting/reference intent; line hierarchy and material treatment; per-identity swatches; example scene light families as paper briefs; portrait framing/scale intent, pixel simplification notes; approved and unsupported variant conditions. Production technique, exact renderer, frame rate, dimensions, compression, palette budget, asset count and memory budget remain later decisions.

### Acceptance
1. Value/grayscale read: face, pose and key garment structure remain clear; no decorative detail competes with focal expression.
2. Light direction across face, hair, garment and other person in scene is coherent; contact shadows occur where contact exists; material highlights not interchangeable.
3. Neutral versus environment lighting retains intrinsic palette and identity. Check group consistency under shared scene light, not independently lit portraits pasted together.
4. Sprite at intended viewing scale preserves key silhouette, hairstyle/clothing motif and readable pose; do not silently import finer portrait information. Different rendering systems must depict the same actor, outfit and allowed expression context.

**Reject:** generic shiny AI finish, inconsistent line weights unrelated to depth, contradictory shadows, mismatched group lighting, overprocessed skin, indistinguishable garments or hidden identity under grading.

## VDS-06 — Expressions, posing and body language

**Design goal:** People who appear to be thinking, moving and living independently, not models posing for a camera.

### Expressions
- Start with relaxed neutral reference. Specify how eyes/lids, brows, cheeks, mouth/jaw and head orientation interact in that person's expressions without changing stable landmarks. Design subtle, moderate and strong variants where meaningful; mixed emotions, fatigue, masking, guardedness and ambiguous cues are possible.
- Cover shared existing tags by compatible expressions and contextual fallback: neutral, attentive, smile, happy, laugh, excited, playful, sad, upset, angry, disappointed, embarrassed, nervous, afraid, surprised and suspicious as applicable. One drawing can serve multiple tags; no mandated one-to-one count.
- Expressions are observable cues, not emotion meters, automatic mind reading, consent or romance indicators. Context, personality, familiarity and actual relationship circumstances influence presentation. A smile might be politeness or joy, not permission. Do not display private truth or secret history as a visual certainty.

### Posing and motion
- Construct pose with action line, believable weight transfer, head/shoulder/pelvis relationship, contact, balance, foot placement and natural hands. Gaze and gesture should target intended person, object or task. Avoid identical neutral fashion stances; give relaxed poses and ordinary gestures.
- Plan ordinary standing, sitting, walking, interacting and resting coverage, plus character-specific gestures where personality and activity justify them. Specify when gesture is common, restrained, context-dependent or rare rather than a permanent theatrical quirk.
- Distinguish posture and gestures from facial expression so an individual can smile while guarded, be distracted while seated, or mask frustration. A pose does not certify feeling, consent or intent. Conserve shared motion when compatible and write bespoke exceptions only for genuine character/fit differences.
- Twin styles, gestures and body language can contrast without changing shared facial identity. Independent actions/expressions must remain independent, not synchronized by a linked template.
- Use framing suited to ordinary conversation, activity, group interaction and respectful personal space. Tasteful character-dependent presentation stays within adult, non-explicit boundaries. Avoid forced suggestive pose, unmotivated voyeuristic angles or body parts dominating ordinary dialogue.
- Provide equivalent visual or textual ways to communicate observable cues where needed; reduced-motion fallback must preserve same-person identity and context without new gameplay knowledge.

### Required record (parts 04, 11, 12, 13, 14, 16, 17, 20)
Neutral and expressive anchor notes; shared-tag mapping with visible-cue rationale; standing/seated/walking/interaction/rest coverage; gesture/posture/gaze vocabulary; masking/mixed-state handling; same-person fallback; accessibility notes; context-specific boundaries. Do not change mood/relationship mechanics or require a unique animation for every tag.

### Acceptance
1. Neutral-to-expression check: apparent face identity and landmarks remain stable; visible expression muscles and gaze support described cue rather than world omniscience.
2. Gesture/action check: hands, props, contact, balance and gaze are convincing; pose supports actual activity.
3. Context check: reaction is plausible for the character and current event; a cue alone cannot grant knowledge, imply consent or force romance.
4. Group and reduced-motion check: distinct body language, consistent scale/light, individual gaze and space; shared fallback preserves identity and visibility boundaries. No particular frame count or renderer is declared tested.

**Reject:** cloned facial expressions across the cast, anatomically impossible hands, levitating objects, perpetual smile, forced suggestive poses, incoherent gaze, identical twin behavior, or visible private knowledge unsupported by context.

## Integration with the existing 20-part character template

This standard supplements existing [character design standard](https://github.com/vixttha/Low-Tide-Late-Nights/blob/893c0d343faadca523a7c3c221861784fe886214/design/CHARACTER-DESIGN-STANDARD.md) and [authoring sheet](https://github.com/vixttha/Low-Tide-Late-Nights/blob/893c0d343faadca523a7c3c221861784fe886214/design/CHARACTER-DESIGN-TEMPLATE.md); it adds no creative headings, schemas or data fields that duplicate canonical ownership. Store detailed visual design in the authorized protected individual sheet, referencing other canonical sections instead of copying identity, height, style or palette repeatedly.

| Visual area | Canonical record locations | Cross-format consequence |
|---|---|---|
| VDS-01 | 01, 02, 03, 16, 20 | Face identity across neutral and expression variants; pixel cues where visible. |
| VDS-02 | 01, 02, 15, 16, 20 | Scale/silhouette, fit and motion compatibility. |
| VDS-03 | 02, 03, 15, 16, 20 | Consistent canonical base colors, material cues and hair variants. |
| VDS-04 | 02, 03, 08, 10, 13, 15, 16, 20 | Same actual compatible outfit in portrait and sprite, or explicit safe fallback. |
| VDS-05 | 02, 03, 15, 16, 20 | Distinct rendering languages under consistent scene circumstances. |
| VDS-06 | 04, 11, 12, 13, 14, 16, 17, 20 | Observable context-aware reactions, shared motions and expressive fallback. |

Use the same creative quality and shared contract for all 13 official packages (including 12A/12B); active world roster 5–8, linked twins neither/either/both, no identifiable absent member or world-actor image, no quality/content advantage due to rarity. Do not assign the 13 identities, body categories, ethnicities, weights or names in this document. Community packages use compatible requirements while keeping artistic and licensing agency; do not mandate reproducing official artwork.

## Operational visual review — no image generation yet

In protected authorized work, prepare a paper visual brief first, then canonical views (front, profile, three-quarter and rear as needed; full dressed figure), neutral palette, silhouette comparison, expression notes, wardrobe map, group/light consistency and portrait-to-sprite mapping. These are review deliverables for future asset work, not required assets before individual paper design or automatic authorization to produce images. Shared variants where plausible avoid an unbounded wardrobe × pose × emotion asset matrix.

Review the complete ensemble at common scale and lighting. A future identity comparison across thirteen official designs has 78 unordered pairs: 77 non-twin comparisons must review distinguishing evidence and one twin comparison must preserve intentional identity invariants. Similar traits are allowed and no arbitrary statistical score is prescribed. Use a grayscale and simplified silhouette view alongside ordinary colored presentation; accessibility needs not met by color alone. A distinct face does not require making the ensemble artificially diverse by arbitrary quotas.

### Acceptance record for each paper package (future)
- Link its stable template ID, exact design revision, relevant visual record sections and allowed variation/fallback.
- Check each applicable VDS requirement: **Pass / Needs revision / Not applicable with reason / Not yet tested**. Paper pass means specified and internally consistent; visual pass requires inspection of actual reviewed images. Missing critical identity anchors cannot be marked Pass.
- Reject critical identity drift, adult/rights boundary breaches, implausible anatomy, incompatible clothing or false approval; repair before locking. Document other findings and remaining dependencies; do not treat quality as a subjective numeric beauty ranking.
- Record reviewer, revisions and evidence; any AI-assisted references require actual provenance, compatible permissions and meaningful creative judgment/revisions. No copied characters, existing proprietary designs, or unlicensed reference assets. Protected artwork, biographies and original creative content remain outside public branches.
- Separate paper-complete from owner-approved identity and production/rights clearance. Human review before canonical art or individual identity lock. Source/design decisions never establish successful visual production by themselves.

## Source and scope

Author-selected project requirements: [confirmed C5/C7 and decision register](https://github.com/vixttha/Low-Tide-Late-Nights/blob/893c0d343faadca523a7c3c221861784fe886214/design/DESIGN-DECISIONS.md), [FEAT-000014](https://github.com/vixttha/Low-Tide-Late-Nights/blob/893c0d343faadca523a7c3c221861784fe886214/features/records/FEAT-000014.json), [FEAT-000015](https://github.com/vixttha/Low-Tide-Late-Nights/blob/893c0d343faadca523a7c3c221861784fe886214/features/records/FEAT-000015.json), [FEAT-000018](https://github.com/vixttha/Low-Tide-Late-Nights/blob/893c0d343faadca523a7c3c221861784fe886214/features/records/FEAT-000018.json), [FEAT-000021](https://github.com/vixttha/Low-Tide-Late-Nights/blob/893c0d343faadca523a7c3c221861784fe886214/features/records/FEAT-000021.json), [rights design](https://github.com/vixttha/Low-Tide-Late-Nights/blob/893c0d343faadca523a7c3c221861784fe886214/design/LICENSING.md). All read at observed Provenistem revision `893c0d343faadca523a7c3c221861784fe886214`. A + B + C + E comes from the owner's direction in the art design conversation; assignment is to establish these six general rules. No external images or research claims are needed for this authored standard. Exact final art settings, per-character visuals, protected workspace, cast diversity composition and actual asset tests are deferred. The standard's artist-construction decisions are working design rules, not claims of individual owner votes.
