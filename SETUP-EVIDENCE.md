# Initial setup evidence

Observed 2026-12-18 during the authorized initialization using GitHub repository operations.

- Repository identity: `vixttha/Low-Tide-Late-Nights`, provider ID `1494910811`, public; actual push permission available.
- BNAI reference: v0.0.0.7.4 at `07e904cde9ea4f727c9b48c854cc8c79aeaddfdb`, includes integrated AIBCR-001. No upstream files or distribution copied.
- Preflight enumerated all ten existing branch refs. The intended `Character-Art-Bible` ref and conflicting prefixes were absent. Existing roots and relevant identity entrypoints were inspected; no matching canonical art-bible installation was observed.
- Existing empty-tree reservation commit `38eda2ea9d38615a007ec090e2cd9b234403f74a` was selected as the starting point, with no unrelated files or adopter data. It is the already-existing blank reusable-template reservation, not a copy of template contents. Its branch remains independent and untouched.
- New branch creation readback: `Character-Art-Bible` pointed at `38eda2ea9d38615a007ec090e2cd9b234403f74a` and its root listing contained zero files; commit metadata identified the empty tree `4b825dc642cb6eb9a060e54bf8d69288fbee4904`.
- Main observed: `09d1fe796df3ae08262967dd46e540c91a785e3c`. Catalog design reference observed at `893c0d343faadca523a7c3c221861784fe886214`. Neither is an authorized write target.
- The selected workspace is original, project-local documentation and JSON. No production asset, protected character biography, executable game implementation, registered skill, model binding, runner workflow, or qualification is asserted.

## Verification boundary

This record captures pre-publication observations, not a fabricated receipt for the commit that contains it. Resolve the actual canonical branch SHA externally and perform the [installation verification](WORKFLOW.md#installation-verification) on the resulting commit; compare other refs to preflight. No formal adopter/behavioral qualification is authorized. Do not count this record as proof of post-commit checks; retain actual provider readback separately.

## Actual setup verification

Verified installation commit: [`e3def16ffbc600c740e5a6414eb4043bb72900cc`](https://github.com/vixttha/Low-Tide-Late-Nights/commit/e3def16ffbc600c740e5a6414eb4043bb72900cc). Tree: `e9fbce7a49876d332bd946d1b4c8b8443f682945`.

The following checks were actually run using the authorized GitHub connector and in-memory JSON/content comparisons after the non-force expected-head publication:

| Pass | Actual result |
|---|---|
| 1 — Ref & isolation | PASS: canonical branch pointed to the exact candidate; all ten pre-existing branch names and SHA values matched the preflight inventory. |
| 2 — Content & bindings | PASS: seven expected regular files, no extras; all contents matched the prepared source at the exact candidate; both JSON files parsed; installation IDs and every entrypoint matched. |
| 3 — Scope & lifecycle | PASS: branch-agent identity, repository ID, canonical branch and public visibility matched; selected L1/L2, optional layers omitted; zero official assets, zero completed character packages, zero accepted creative approvals, no further creative authorization in setup state. |

| Verified path | Git blob SHA |
|---|---|
| `AGENTS.md` | `f5ee72fe08135020ba6c17beb5c24e146bf7c482` |
| `ART-BIBLE.md` | `a55838b68459873f00ce3e0c208539af119e7013` |
| `README.md` | `7d42eee3e3d1b6e283193a442a096c77da27f299` |
| `SETUP-EVIDENCE.md` | `21c25ac89590ebd573d3a3ea656dc6789fb02584` |
| `WORKFLOW.md` | `ee81f85de139f5ff5c770bee370a2de617af5cef` |
| `install-manifest.json` | `a08ecc631018f0140f426dafcc5301ff02c0993e` |
| `state.json` | `8b272d631c8a87d62bc537295e5d823ab9545644` |

These checks establish the initialized documentation workspace and actual readback, not behavioral conformance, formal qualification, fresh-session testing, CI or artwork validation. No runner was needed or executed for the documentation-only setup. This evidence-only follow-up preserves the verified installation tree in history; externally resolve its own commit and verify that only this receipt changed.
