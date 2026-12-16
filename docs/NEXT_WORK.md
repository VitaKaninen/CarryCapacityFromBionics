# Next work — handoff

## Session 2026-12-16 (latest; start here)
**User asked:** difficulty of supporting DMS, DMS II, Synthriada → build all 3 without the neurochord →
Google Sheet rows → are the sheet's B/F formulas consistent → fix Bionic Pawns muscles, check the sheet.

**Done (pushed + deployed):**
- `b09e2ac` DMS + Synthriada, 9 rows (facts: `SUPPORTED_MODS.md`).
- `4544b53` Bionic Pawns muscles 45/70/70/95 → 15/25/25/35 (had used the animal ×100 formula).
- Sheet audit: all values matched the mod before the muscle change; efficiencies compared with every installed
  source mod. Not installed, so unchecked: SoS2, VOID, original BOR.

**Asked last, unanswered:** change the mod to 25 kg for both
- EPOE-Forked Adv. Bionic Spine (now 30; its source efficiency is 1.25, sheet had 1.35; original EPOE is
  really 1.35, keep its 30), and
- II Extra Adv. Bionic Arm (RBSE), L + R (now 20; sheet 1.3, RBSE's own arm 1.5; II's own final Manipulation is +0.4)?

**Sheet fixes given to the user (theirs to make; row numbers as of this date):** F91:F99 ← copy F115;
C156 1.25 → 1.35 (value stays 7); C160 1.35 → 1.25; C270 1.3 → 1.5 if they agree.

**Deliberate, don't "fix":** typed-in B for Fray (165–176) and native-VEF rows (271–274, 329, 334, 335);
×100 in the two animal sections; animal reference rows for other mods' variants; Totemic Arm 0.75 = average of 3 defs.

**Known:** installs that already ran Bionic Pawns keep the old muscle values in Advanced (XE saves defaults,
see `XML_EXTENSIONS.md`); keys were not renamed, user told to use "Reset this section".
User must paste the About.xml description into the Workshop page after uploading (3 mods added to the list).

# Earlier: session 2026-11-08

## User's asks
1. Add support for **A Dog Said... Animal Prosthetics 2** (ADSAP2, `SamBucher.ADogSaidAnimalProsthetics2`,
   ws 3238353862) incl. its EPOE-Forked/MSE2 subparts and Kenshi Fauna parts; skip organs and wings.
   Facts + verified mechanics: `docs/SUPPORTED_MODS.md` (planned section).
2. **Settings redesign** — design as built is in `docs/REDESIGN_PLAN.md` (main box, Easy/Advanced,
   penalty blocks, examples). Superseded early idea: per-part weights + tech multipliers (dropped:
   Easy = one scale % over the defaults).

## Decisions made (user)
- Animal bonuses = % of the animal's base capacity (body size × 35); support goes through the pack
  flag (vanilla or Caravan Packs), no capacity-granting C#. Quadrupeds: 20% per leg.
- No missing-part penalty for animals.
- The Google Sheet is the source of truth for values. Value rules + rounding: `docs/ADDING_A_MOD.md`
  (penalties = `−(1 − eff) × weight × 35`, user 2026-11-08; smaller penalties wanted).
- Sheet's missing-part kg column need not sum to parents (user): the mod uses the Weight % only.
- **No auto-scan of mod files** (user 2026-11-08): support stays a hand-curated list of mods.
  Part efficiency / tech tier only informed the chosen values; they are never stored or patched.
- Standing read permission for the RimWorld install and workshop 294100 (in folder `CLAUDE.md`).

## Done this session
- ADSAP2 + Caravan Packs research; game IL verified (`MassUtility.Capacity` returns 0 for non-pack
  animals; `Pawn.BodySize` = life-stage factor × race base size, no cap).
- Sheet audited against every source def's `partEfficiency` (user fixed it), then 143 defaults in
  25 patch files synced to it; Sewn-In Bag → `NeoP_NativeVEF` (author's 15). Deployed.
  Tested in game by user (peg leg, prosthetic, menu values). Shared keys now have per-file defaults (EPOE vs EPOE-Forked, FSF ABE 40
  vs VBE 25 Archotech Spine); the pairs can't run together, so no conflict.
- CLAUDE.md split into `docs/`.
- Scan of all 320 patched hediffs vs source defs (simple-mode blockers): 64 non-replacement implants
  (no efficiency, torso), 6 replacement parts with default efficiency 1.0, 6 II modular parts with no
  fixed body part, torso/waist parts, 5 multi-part parts, 3 with no tech level; VOID + SoS2 not
  installed, so unchecked. Rerun: scratch scripts are gone; re-derive from `docs/ADDING_A_MOD.md` step 8.

## Answered
- Kenshi Fauna 1.6 fork (ws 3535797656) keeps packageId `EL.KenshiFauna`, so ADSAP2's Kenshi parts load.
- `loadAfter` must list every packageId LoadFolders gates on (except `MSE2.Core`, used only to disable):
  NeoP defines parts in its Patches/, which run in load order.

## Session 2 (2026-11-08, handoff at 343k tokens)
Built over 3 rounds, each deployed + pushed (last commit 897d7f5): Easy/Advanced mode (scale %,
patch time), one top box (custom radio, options left / data right, extra % moved in, ExtraCapacity
folder removed), prosthetic-penalty + missing-part global checkboxes with blocks inside sections
(missing parts inside Core Implants), penalty/missing rows default on, MedP penalty-only section,
starting mode from saved values, table tooltips, all pack animals on hover.

## Session 3 (2026-11-08, handoff at ~330k tokens) — settings menu polish, rounds 4–7
User asked (from in-game screenshots), all built, deployed and pushed (last 580f6af), **none of
rounds 4–7 seen in game yet**:
- DecideMode patch failure fixed (XE `AddMod` via reflection); two approved C# comments added.
- Radio button clickable; click-away unfocuses text boxes (`Setting_UnfocusOnClick`).
- Section hide checkboxes removed; each section starts with `Setting_SectionToggle`
  ("Disable all" ticked / "Enable all" unticked, sets every row toggle, no memory — user
  rejected the remembering version). Penalty and missing-part blocks: always visible, line above
  the title, own toggle; their rows default OFF in Advanced; Easy keeps the main-box checkboxes.
- Main box = aligned rows (option left, data right); data blocks share one width
  (`DataColumn.Width`), right-aligned; "(hover for details)" = gray line above the data in Easy,
  right end of "Pack animals:" in Advanced; hover list = pack animals only, no corpses.
- One prosthesis example per mod in Easy when penalties are on; "Disabled" lined up with boxes.
- Round 8: section toggle drawn like the row checkboxes (CheckboxLabeled, 22 px); missing-parts
  toggle moved below the cap row (cap row now its own SplitColumn `CCFB_MissingPartsCap`).
- Stale `1.6/ExtraCapacity` in the game copy recycled (user allowed deletions).
**Asked last, unanswered:** rename the penalty/missing-part toggle keys so every player gets the
new OFF defaults? (XE freezes saved defaults; renaming drops saved values for those rows.)
Buttons offered: "Keep keys as is" / "Rename the keys". The user's own saved file still has those
rows ON.
**Still open:** About.xml description doesn't mention Easy/Advanced (user edits descriptions).

- Round 9: section toggle deliberately offset (+12 x, −4 y; user: lean into it); About.xml got a
  short Settings block. User asked to re-explain the key-rename question (re-explained, unanswered).

## Round 10 (2026-11-08)
- User chose to rename: penalty + missing-part toggles are now `TogglePenalty<key>` (see CLAUDE.md).
- ADSAP2 built (29 rows, `1.6/Mods/ADSAP2`, `CCFB_AnimalImplant`, `unit` arg kg|pct threaded
  through ImplantCore/RowMenu/ModeOffset/ScaledOffset). Values = sheet rows given to the user
  (user: good enough to start, may change after reviewing the sheet). Not tested in game.
- Approved comments added. Animal rows for shared parts (peg leg etc.) replace the human kg on
  animals; full sheet block (rows 322–343) given to the user.

- Round 11: user tested prosthetics in game (fine). Sheet rows 322–344 checked; menu reordered to
  them; section toggle back to row-checkbox position with the unit header on its row; animal picker +
  box hover added. Not seen in game.

User tests every deployed change in game right away; rounds 4–11 and ADSAP2 on pack animals are
confirmed working. The "not seen in game" notes above are outdated.

## Next steps
1. Sync ADSAP2 defaults to the sheet once the user revises it.
