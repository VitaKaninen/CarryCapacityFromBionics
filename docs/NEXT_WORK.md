# Next work

Read first; update as you go (each decision + why, ruled out + why, before long work). Current state only: replace entries,
don't add session reports. Older sessions: `git log -p -- docs/NEXT_WORK.md`.

## Task in progress
None. Last work (2026-12-16, pushed + deployed): DMS + Synthriada support (`b09e2ac`), Bionic Pawns muscles 45/70/70/95 →
15/25/25/35 (`4544b53`; the old values had used the animal ×100 formula). Sheet and mod agree on every row (user).

## Next step
- Sync ADSAP2 defaults to the sheet once the user revises it.
- User, after uploading: paste the About.xml description into the Workshop page (3 mods added to the list, CE question added).

## Open questions
- **EBF (`V1024.EBFramework`, ws 1665403571) support, requested by a user; not started, awaiting user's go.**
  `StatPart_MissingBodyParts.cs` calls `part.def.GetMaxHealth(pawn)` twice (damage loop + `PartLossFactor`). EBF logs a
  "violates the EBF protocol" warning for that call and returns the unmodified max HP, so damage on HP-boosted parts is
  under-counted. Fix: when EBF is active call `EBF.EBFEndpoints:GetMaxHealthWithEBF(BodyPartRecord, Pawn, bool useCache = true)`
  by reflection/delegate (their README suggests a Harmony reverse patch; our DLL has no Harmony), else vanilla.
Not installed, so never checked against their source defs: SoS2, VOID, original BOR.

## Decisions (user) and why
- The Google Sheet is the source of truth for values. Rules + rounding: `ADDING_A_MOD.md`.
- Animal bonuses = % of the animal's base capacity (body size × 35), through the pack flag (vanilla or Caravan Packs), no
  capacity-granting C#. Quadrupeds: 20% per leg. No missing-part penalty for animals.
- The sheet's missing-part kg column need not sum to parents: the mod uses the Weight % only.
- Penalty + missing-part toggles were renamed to `TogglePenalty<key>` so every player gets the new OFF defaults (XE freezes
  saved defaults).
- Bionic Pawns keys were not renamed: installs that already ran it keep the old muscle values in Advanced
  (`XML_EXTENSIONS.md`); user told to use "Reset this section".
- Standing read permission for the RimWorld install and workshop 294100 (in folder `CLAUDE.md`).
- `loadAfter` must list every packageId LoadFolders gates on (except `MSE2.Core`, used only to disable): NeoP defines parts
  in its Patches/, which run in load order.
- Kenshi Fauna 1.6 fork (ws 3535797656) keeps packageId `EL.KenshiFauna`, so ADSAP2's Kenshi parts load.
- Some shared keys have per-file defaults (EPOE vs EPOE-Forked; FSF ABE 40 vs VBE 25 Archotech Spine): the pairs can't run
  together, so no conflict.
- Combat Extended = declared incompatible (`incompatibleWith` + FAQ, 2026-12-24), not supported: its `MassUtility.Capacity`
  postfix replaces any non-zero result with its own `CarryWeight` stat (base 40), ignoring `VEF_MassCarryCapacity` and
  `CarryCapacityBonus`. Read in CE source, not tested. Support would mean targeting `CarryWeight`.
- Niilo's QoL (ws 2633406344) audited 2026-12-24: compatible, it only reads `MassUtility.Capacity`.

## Deliberate, don't "fix"
Typed-in B for Fray (165–176) and native-VEF rows (271–274, 329, 334, 335); ×100 in the two animal sections; animal
reference rows for other mods' variants; Totemic Arm 0.75 = average of 3 defs; EPOE-Forked Adv. Bionic Spine 1.25 / 25 kg
(its def) vs original EPOE 1.35 / 30 kg, on one shared key.

## Ruled out
- Auto-scan of mod files (user 2026-11-08): support stays a hand-curated list; part efficiency / tech tier only informed the
  values, they are never stored or patched.
- Per-part weights + tech multipliers for Easy mode: Easy = one scale % over the defaults (`REDESIGN_PLAN.md`).
- A section toggle that remembers the rows' earlier state (user rejected it).
