# Supported and planned third-party mods
### Supported third-party mods (folder ↔ packageId)
- FSFABE — `FrozenSnowFox.AdvancedBionicsExpansion`
- FSFVBE — `FrozenSnowFox.VanillaBionicsExpansion`
- RBSE — `rah.rbse` **and** `rah.rbsehc`
- EPOE — `ykara.epoe` **and** `ykara.elstrages.epoe`
- EPOEForked — `vat.epoeforked`
- EPOEForkedRoyalty — `vat.epoeforkedroyalty` (+ Royalty)
- ArchotechExpanded — `teok25.archotechexpanded` **and** `teok25.archotechexpanded.prosthetics`
- AdvancedArchotechArm — `NightKosh.AdvancedArchotechArm`
- VOID — `RH2.Faction.VOID`
- SoS2 — `kentington.saveourship2`
- II (Integrated Implants) — `lts.I`, plus suffixed folders mirroring that mod's own conditional
  loading: `II_NoAEP` (needs Archotech Expanded Prosthetics ABSENT), `II_NoMSE2` (needs Medical
  System Expansion 2 ABSENT), and donor-mod extra-arm folders `II_EPOEForked`,
  `II_EPOEForkedRoyalty`, `II_FSFABE`, `II_FSFABE_Royalty`, `II_RBSE` (each needs lts.I + the
  donor mod (+DLC) + MSE2 absent). All inject into the single "Integrated Implants" section.
  Left/right extra-arm hediffs are separate defs sharing one settings key (menu shows one row).
  Implants the mod buffs natively via VEF_MassCarryCapacity (StrengthEnhancer, SkeletalBracing,
  LTS_ManipulationTail, HulkificationSurgery) are NOT patched normally (double-dip), but go
  through the **native-VEF override** `CCFB_ImplantNativeVEF` in `II_NativeVEF` /
  `II_NativeVEF_Anomaly` (gated lts.I (+Anomaly), no VEF gate) at the author's values 25/25/25/50.
  Fully skipped: ghoul claws (ghouls don't haul/caravan), venom tail (no carrying-relevant caps).
- YAPE (Yet Another Prosthetic Expansion - Core) — `MrKociak.YetAnotherProstheticExpansionModCore`.
  YAPE ships its own copies of SoS2's archotech parts (same defNames `SoSArchotechSpine`/`Skin`);
  `YAPE_NoSoS2` (gated YAPE + SoS2 ABSENT) patches those with the keys **shared** with the SoS2
  section, so exactly one folder ever patches them and one menu row renders.
- MedP (Medieval Prosthetics) — `NunahurAlShamikh.MedP`. Ambroisen tier is eff 1.0
  (natural-equivalent) → 0-value rows, default off.
- Astral (Astraltech Bionic Implants) — `AnthonyTherrien.AstraltechBionics`. Replacement parts
  (arm/leg/spine/pelvis/torso, eff 2.0–2.5) plus eff-1.0 booster implants valued from their
  Moving/Manipulation capMods (muscle-stimulator precedent). Organs/senses skipped.
- BionicPawns (Bionic Pawns) — `Xercaine.Spacer.Bionics` (1.6 only, so not in the `<v1.5>` block).
  One folder holds the base rows AND the FSF ABE (`XER_AdvancedBionic*`) / YAPE (`BIE_Ultratech*`)
  rows, so the menu keeps the sheet's order; those defs exist only when Bionic Pawns' own
  name-gated compat patches ran, and the HediffDef guard skips them otherwise (needs our
  `loadAfter` on it). Muscles are one torso implant (body-wide Moving/Manipulation), in kg (×35, not the animal ×100), valued
  from capMods; Archotech Spine eff 1.0 × 20% × tech 3 = 20 kg; skeletons (disease immunity only) are 0-value rows, default off. Organs/senses skipped.
  `CCFB_150_BionicPawnsFix.xml` repairs Bionic Pawns' own bug: 16 `options/li` in its
  `Defs/Hediffs_Local_Misc.xml` have the defName on a new line, and RimWorld uses the raw
  InnerText as the name → "Could not resolve cross-reference" with FSF ABE/VBE/YAPE active.
  One Replace per (name, MayRequire), gated on Bionic Pawns + that entry's own mods; the xpath
  only matches a still-wrapped entry and `success Always` keeps it silent once the author fixes it.
- NeoP (Neolithic Prosthetics) — `Uga.Booga`, plus suffixed folders mirroring its conditional
  loading: `NeoP_Odyssey` (Odyssey DLC), `NeoP_VAE` (Vanilla Animals Expanded),
  `NeoP_VAE_NoOdyssey` (VAE + Odyssey ABSENT), `NeoP_AlphaAnimals`. Variant defs share keys
  (BeaverTail/O_BeaverTail/AlphaBeaverTail; GorillaArm/OD_GorillaArm/OD_ArmGorilla;
  CharmOfPanda/OD_CharmOfPanda; KangarooLeg/O_KangarooLeg). SewnInBag (15), MuffaloSpine (50) and
  SyntheticMuffaloSpine (75) are native-VEF → `CCFB_ImplantNativeVEF` in `NeoP_NativeVEF`, defaults
  = author's values (SewnInBag's native 15 exists only in NeoP 1.6/1.7; 1.5 has only in-hands
  CarryingCapacity). Many NeoP parts (Tyranno arm, mantis hands, Gallimimus leg, muffalo spines,
  CharmOfPanda) are defined inside NeoP's `Patches/` files, not `Defs/` — a Defs-only scan misses them.
- IP (Industrial Prosthetics) — `Mey.Prosthetics`. 46 hediffs → 16 keys: the
  Combat/Labor/Construct/Social/Military variants of a tier share one key (L/R convention).

- ADSAP2 (A Dog Said... Animal Prosthetics 2) — `SamBucher.ADogSaidAnimalProsthetics2`, folder
  `1.6/Mods/ADSAP2`, `CCFB_AnimalImplant` rows (% of the animal's base, C# `StatPart_AnimalImplants`
  reads `AnimalCapacityExtension.percent` off the hediff def). Its EPOE-Forked / MSE2 / Kenshi Fauna
  parts are ADSAP2's own defs (gated by ADSAP2's LoadFolders), so the existence guard covers them.
  Values: sheet section "A Dog Said..." (Math ×100, not ×35). Every animal row ALWAYS puts the
  extension on its hediff (percent 0 when off), and on non-humanlike pawns the StatPart cancels
  that hediff's own offset on the stat, so animals never get a human kg value. Needed because
  ADSAP2 installs shared hediffs on animals (vanilla PegLeg/WoodenFoot/WoodenHand/PowerClaw,
  EPOE-Forked HookHand), which have their own animal rows; humans are untouched.
  Menu order = the sheet's row order. Section top: `Setting_AnimalPicker` (key `ADSAPExampleAnimal`,
  default Muffalo, pack animals only); each % box has a 0-height `Setting_AnimalTip` hover showing kg
  for that animal.
- YAPE - Animals — `MrKociak.YetAnotherProstheticExpansionModAnimals` (ws 2808876573), folder
  `1.6/Mods/YAPE_Animals`, keys `YAPEA*`, same `CCFB_AnimalImplant` + picker setup as ADSAP2.
  Rows: its 5 `BIE_Animal<Tier>_Leg` limbs (installs on Leg/InsectLeg/Shoulder, 20% per leg) plus
  4 human spines it lets animals take (vanilla BionicSpine, YAPE Adv./Ultratech, SoSArchotechSpine),
  which get animal rows so animals don't get the human kg. Jaws/tails/noses/ears skipped (no
  carrying). No native carry stats. Its DLL only toggles an Alpha Implants patch.
  Values: sheet section "YAPE - Animals" (rows 332–341, ×100); menu order = sheet order. With SoS2,
  SoSArchotechSpine is SoS2's (eff 1.25 → 75%), but the default stays 120 (sheet note only).
- Wolfein Race — `MelonDove.WolfeinRace` (ws 3473140562), folder `1.6/Mods/Wolfein`, keys `Wolfein*`.
  Rows: Metal Claw 0, Mechinal Arm 10, Mechinal Leg 17.5 (industrial, eff 1.0). Its 1.5 build has
  no Mechinal Arm (guard skips it). Skipped on purpose: both Heavy Gear Augmentations — they carry
  Ancot Library's `Ancot_ExtraCaravanCarryCapacity` (+6 / +3), which Ancot adds via a Harmony
  postfix on `MassUtility.Capacity` (halved when VEF is active); a CCFB row would stack on it, not
  replace it. Ears/tails: no carrying.
- Fray of the Fog — `notdvd.fraymod` (ws 3466051591; requires VEF). Folders `1.6/Mods/Fray` (FSF ABE
  absent) and `Fray_FSFABE` (ABE active: Fray's own ABE patch raises eff 1.45/1.55 → 1.90/2.10,
  spine 1.30/1.35 → 1.45/1.55). The ABE folder uses its own keys (`Fray*ABE`): XE stores every
  default at first launch, so a shared key would keep the non-ABE value forever (see
  `XML_EXTENSIONS.md`). A value a player edits in one set does not carry to the other. Base and `_Upgraded` (infused after 30 days) defs are
  separate rows; user set the values (math rounded so every infused row beats its base):
  arm 20/25 (ABE 30/35), leg 35/40 (50/55), spine 25/30 (30/35; Biotech-only defs, guard skips).
  Legs natively grant VEF_MassCarryCapacity 20 → `CCFB_ImplantNativeVEF` (override). Arm/spine
  native `CarryingCapacity` is in-hands only → normal rows. 1.5 can't AND two mods, so there
  `Fray_FSFABE` is gated on ABE alone and its `CCFB_Section` call sits in a
  `PatchOperationConditional` on Fray's arm def (no empty section without Fray). Skipped: organs,
  eyes, jaw, psymind; psyskin gland only lowers Moving.
- Beyond Our Reach — two mods with the same defNames, mutually incompatible; separate folders and keys
  (`BOR*` / `BORRedux*`) because Solar/Quasar efficiencies differ:
  - `1.6/Mods/BOR` — original `bambaryla.bor` (ws 3253594129, 1.5 + 1.6; not installed, read from GitHub
    `bambaryla-mods/RimworldBeyondOurReach` branch `1.6`; `main` is Redux-like code): eff Solar 1.875, Quasar 2.8125 →
    30/50/40, 45/75/60.
  - `1.6/Mods/BORRedux` — `bambaryla.bor.redux` (ws 3844019895, 1.7 only, `<v1.6>` block only): eff 1.56 / 2.34 →
    25/40/35, 35/60/50 (Quasar labelled Kwazaari).
  - Both: Tenebral 4.22 → 65/110/90, Umbral 6.33 → 100/165/135 (arm/leg/spine, tech 3; user: not too high).
  - Redux Tenebral parts inherit a `painOffset 0.01` stage → child `<stages Inherit="False">` copy first
    (see ADDING_A_MOD.md). The original's base has no stages.
  - Redux Umbral exoskeleton 135: `CCFB_UtilityStageImplant` (unit `kgUtilityStage`) patches only
    `stages/li[minSeverity="1.5"]` = utility form. Redux Umbral spine has no known way to get it; row kept (user).
  - Excluded (user): solar precision hand, organs, glands, combat/stat implants, exoskull, utility pod.
- Dead Man's Switch — `Aoba.DeadManSwitch.Core`, one packageId for two Workshop items: DMS (ws 3121742525,
  1.4–1.6) and DMS II (ws 3819799478, 1.7); never both. Folder `1.6/Mods/DMS`, keys `DMS*`, same defs in both:
  mechaneural (eff 1.15) and biosynthetic (1.25) arm 12.5 / leg 20 (tech 2).
  Excluded (user): `DMS_ProstheticSpine` (neurochord): a sub-brain that only slows tiring. Organs, eyes, filter,
  mech-only modifications also skipped.
  Its dependency Fortified Framework (`AOBA.Framework`) postfixes `MassUtility.Capacity` with its own stat
  `FFF_MassCarryCapacity` (additive, on apparel and mech upgrades; none of our rows): grep for that stat too
  when checking a DMS-family mod for double-dip.
- Dead Man's Switch - Synthriada — `Cephalopod.DeadManSwitch.Synthriada` (ws 3835512735, 1.7 only, `<v1.6>` block
  only; needs DMS II). Folder `1.6/Mods/DMSSynthriada`, keys `DMSSR*`, tech 3: heterogeneous (eff 1.4) arm 20 /
  leg 35; semi-autonomous (1.6) arm 25 / leg 40 / spine 35. The semi-autonomous parts' biogel comp never
  touches stages, so the bonus does not depend on the reservoir.

## Planned future support (per VitaKaninen, 2026-06)
- (built) YAPE - Animals (ws 2808876573) and A Dog Said... Animal Prosthetics 2 (ws 3238353862) —
  deferred animal wave (animal mass capacity = caravan capacity, worth doing; needs a per-leg
  weight convention for quadrupeds first).
  ADSAP2 scan (2026-11-08): packageId `SamBucher.ADogSaidAnimalProsthetics2`, supports 1.4–1.6
  (1.7 falls back to its `1.6/`). No native carry stats (no double-dip). Carrying-relevant
  hediffs ≈29: core `1.6/Defs` (Bionic/SimpleProsthetic Leg+Arm, BionicSpineAnimal eff 1.0,
  WoodenPaw/Hoof); `ModCompat/CommonSubparts` (paw/hoof/foot/toe/hand/finger/claw, gated
  `vat.epoeforked,mse2.core` = ANY); `ModCompat/MSE2` (forearm, internal support, RG foot claw);
  `ModCompat/EPOE-Forked` (SimpleSpineAnimal); `ModCompat/KenshiFauna` (`el.kenshifauna`: pincer,
  tremor leg). Wings folder is 1.4-only. EPOE-Forked patches lower some partEfficiency values
  (WoodenHoof 0.75→0.6). Values: body-size scaling (user decision 2026-11-08).
  **Blocker, verified by IL dump of 1.7.4995 Assembly-CSharp:** `MassUtility.Capacity` returns 0
  early unless `CanEverCarryAnything` (= adult non-subhuman ToolUser, else `packAnimal`). Both our
  transpiler and VEF's (same `Stloc_0` injection) sit after that return, so hediff statOffsets
  never reach non-pack animals (dogs). PUAH (Mehni, GitHub) then sees `WillBeOverEncumbered…` =
  true and falls back to a vanilla single-stack haul. Animal support for non-pack haulers needs new
  C# (e.g. a Capacity postfix for animals), not just XML.
  **Resolved by Caravan Packs** (`VFME.CaravanPacks`, ws 2255432128 up to 1.5 and fork ws 3609057140
  for 1.6 — same packageId, patch XML byte-identical, no DLL): it only adds
  `<packAnimal>true</packAnimal>` to species (Husky, LabradorRetriever, Thrumbo, Rhinoceros, bears,
  wolves…). That gives them vanilla capacity, so our bonus and PUAH inventory hauling work through
  the normal path, so no capacity-granting C# is needed. User decision 2026-11-08: no missing-part
  penalty for animals.
- EXCLUDED by decision (2026-06-10, not updated past RimWorld 1.5): Vanilla Archotech
  Implants (ws 2715093425, 1.3), [SMP] Simple Archotech Implants (ws 2462646185, 1.5),
  Cybernetic Organism and Neural Network (ws 2045064990, 1.4). If they ever update to 1.6,
  candidate hediffs + proposed values are in `.claude/new_mods_proposal.md`. Note for VAI:
  it defines `ArchotechSpine` — the same defName Archotech Expanded already patches — so its
  folder would need `IfModNotActive` on both teok25 packageIds.
