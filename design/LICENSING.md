# Low Tide, Late Nights — Engine and Content Rights Design, Revision 1

**Planning decision LLLN-LIC-001 — 2026-12-13.** The owner requested resolution of the outstanding licensing design. This records the selected product policy under that delegation; the precise limited-use clauses below are a proposed release text, not an executed legal instrument or a claim that each clause was separately approved. IDEA-000011 / O10 is resolved at the product-policy level. No development, release, public content publication, new repository, change to the main LICENSE or amendment of previously granted rights is authorized. Legal review and actual rights clearance remain release prerequisites, not additional game-design questionnaires.

## 1. Rights architecture

| Material | Chosen treatment | Distribution |
| --- | --- | --- |
| Original reusable engine source, simulation, runtime APIs, public schemas, generic mod tools and API documentation | MIT; preserve copyright and license notices | Public engine source and permitted compiled distributions |
| Official character artwork and animation, portraits/sprites, writing/dialogue, authored biographies/events, official content data, original music and sound, distinctive creative world art and branding | Proprietary, rights reserved to the extent owned and legally protectable; limited-use permission for lawful gameplay and mod interoperability | Separate official content package; keep master assets and unreleased creative source outside publicly forkable engine trees |
| Community-authored character packages and mods | Creator retains rights in original material; explicit creator-selected license; no forced MIT or CC, no automatic transfer | Independently distributed compatible packages with license and attribution metadata |
| Third-party dependencies/assets | Actual upstream license or signed permission controls; preserve notices and obligations | Only when rights cover intended distribution/use |
| Public design records already distributed and installed BNAI branches | Existing applicable rights and notices remain; no retroactive relicense or blanket ownership claim | Historical source retained; future publication must clearly identify scope |

MIT is an open-source license; users may fork, modify, redistribute and sell covered engine code, provided they comply with its notice conditions. Official creative material is not automatically open source merely because an MIT engine loads it. This does not give the project ownership over community work or abstract ideas/mechanics. CC BY-SA is not selected for official content; it permits commercial sharing and adaptation under its terms and is not compatible with the desired exclusive control. CC BY-NC-ND also permits some redistribution and is not selected. No restriction is imposed on exercising existing MIT rights.

The public GitHub repository permits viewing/forking under GitHub's terms, including public branches. A distinct license notice cannot undo valid permissions already granted or copies already made. Do not place protected master art, full unpublished scripts or other proprietary material in any public branch without an explicit publication decision and verified rights. Use public paper design abstractions, stable template IDs, generic examples and placeholder references; keep sensitive creative details in a private owner-controlled workspace when authorized. No private workspace has been created by this decision.

## 2. Proposed official content license text (for legal review; not in force)

**Low Tide, Late Nights Official Content — Limited Use License, proposed revision 1.** Copyright notices will identify actual rights holders using their approved public attribution; reserve rights only where owned or licensed for this purpose.

Scope: explicitly identified official creative files in an authorized official-content package, including human-authored art, story/dialogue, audiovisual assets and authored character content. Excludes MIT engine materials, third-party components under their own notices, independent community content, and rights already granted. Applicable law and non-waivable rights prevail.

Grant: a person who lawfully obtains the official package may install, execute and use it for personal entertainment, make necessary local backup copies, and create personal local modifications. They may create and share original compatible mods that reference official template IDs, public APIs or metadata without copying protected official files or falsely implying endorsement. They may publish ordinary gameplay screenshots, clips, reviews, streams and commentary, including incidental monetization of those presentations, where not a substitute for the official content and subject to third-party rights.

Reserved: no general permission to redistribute official asset files, scripts, dialogue corpora, full content packs or their protected adaptations; to sell or sublicense official material separately; to extract and republish standalone asset collections; or to use official marks in a misleading way. Obtain separate written permission for uses beyond the grant unless independently permitted by applicable law. No promise of monopoly over ideas, generic archetypes, facts, game mechanics or independently created material. No restriction on statutory fair use or other non-waivable exceptions, or on MIT-covered code.

No ownership transfer to players or mod authors. A future release text should specify applicable warranty and liability terms, termination and cure where lawful, jurisdiction/consumer-law treatment and holder identity following legal review; no blanket enforceability claim is made here. Pricing, storefront, paid mods marketplace and official commercial release model are not decided by this document.

## 3. Community content and modding rules

- Authors choose explicit terms for their original contributions and keep applicable rights; permissive, copyleft or proprietary licenses may be supported when compatible with actual use. A package with absent, ambiguous or incompatible redistribution rights is not accepted into an official bundle or marketplace. Do not infer a public-download license or assume that a mod's code license covers its assets.
- For user-installed local mods, require manifest metadata identifying creator/attribution, version, source, license identifier or included custom terms, dependencies and any official-content requirement. The loader checks declared structure and safe content, not legal ownership. Do not promise legal clearance from metadata alone.
- Community mods can use the common schema and independently created characters, art, stories and mechanics. A mod can refer to installed official resources by stable IDs; it must not include extracted official material absent permission. Keep original and derivative material distinguished; no mandatory assignment, automatic ownership transfer or blanket project redistribution right.
- If the project later hosts or bundles mods, obtain explicit rights for hosting/distribution, update handling, attribution, reporting/takedown and any commercial use. No hosting service, paid mod marketplace, contribution license agreement or policy of forced free mods is authorized here.
- A contributor to engine code must have rights to contribute under MIT. A contributor to official content needs a separate written agreement granting the required publication, adaptation and commercial rights or assignment if expressly agreed. Do not conflate contributor rights with community-mod rights.
- Keep trademark/brand use honest: compatibility identification allowed where lawful, no impersonation or false endorsement. Trademark registration is not claimed.

## 4. Asset provenance and AI-assisted work

For each official or bundled third-party asset or authored content unit, maintain a rights record with stable ID, actual creator/rightsholder, source/version, license or permission reference, allowed uses/distribution, attribution requirements, any AI tool and applicable terms, and evidence of meaningful human authorship and editing where relevant. Avoid collecting unnecessary personal identity in public metadata; retain required agreement evidence privately. Unknown rights block publication of that item, not planning the game. Do not claim exclusive copyright in machine-generated material solely because a prompt produced it. Protect human-authored contributions to the extent permitted; maintain human creative revisions and record source permissions. Verify model/service terms, third-party inputs, voices, likenesses, fonts and music independently.

## 5. Future packaging and review (paper requirements only)

- Engine distribution carries its unchanged MIT license and clearly scoped API documentation. Official content ships separately with its own scoped license and content manifest; third-party notices remain alongside relevant items. A separately packaged combined game must preserve engine users' MIT rights.
- Keep future release files logically separate: engine/, official-content/, community sample templates, and third-party notices. These are logical names, not created directories or executable work. Use an explicit rights manifest to distinguish source/data/art/writing/brand and prevent accidental relicensing by repository default.
- Review every shipped dependency at the chosen version (including Godot, .NET, Ink, SQLite and libraries), assets, fonts and tools; comply with required notices and license conditions. A stack selection or license identifier alone is not proof.
- Planned release checks: exact path-to-license mapping; no official masters in public MIT tree; every shipped file has appropriate rights and attribution; third-party notices complete; mod metadata explicit; no engine restrictions conflicting with MIT; historical grants preserved; no false copyright/AI authorship or legal approval claims. Check actual package only after development authorization.
- Before activation, obtain appropriate intellectual-property/consumer-license review of the proposed text, complete asset rights clearance, finalize real distribution model, publish scoped notices and receive any required publication approval. No actual license activation, change to main or legal opinion is asserted.

## 6. Source basis (checked 2026-12-13)

- Open Source Initiative, MIT License: https://opensource.org/license/mit
- Godot license and compliance: https://godotengine.org/license/ and https://docs.godotengine.org/en/stable/about/complying_with_licenses.html
- GitHub repository licensing and public-fork rules: https://docs.github.com/en/repositories/managing-your-repositorys-settings-and-features/customizing-your-repository/licensing-a-repository and https://docs.github.com/en/site-policy/github-terms/github-terms-of-service
- Creative Commons FAQ (permitted use and irrevocability): https://creativecommons.org/faq/
- US Copyright Office copyright fundamentals and human authorship: https://copyright.gov/help/faq/faq-general.html and https://copyright.gov/newsnet/2025/1060.html
- Existing project MIT LICENSE: main at 09d1fe796df3ae08262967dd46e540c91a785e3c. Existing catalog source: 20e12cee897625f01921e0ed17835bee389513a4.

## 7. Status

Selected product architecture: MIT engine + separately reserved official content under limited-use release terms + creator-controlled community mods + item-specific third-party rights. Design complete for O10. Proposed text pending legal review and release activation; no release or copyright registration performed. Previously distributed rights are not revoked. Existing planning-only freeze remains.
