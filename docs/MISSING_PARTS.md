## Missing body part penalty (C# feature, June 2026)

Optional penalty (OFF by default, master toggle): pawns lose mass carry capacity for missing
body parts and, scaled by lost HP, for damaged ones. Design spec: `.claude/missing_parts_roadmap.md`.

- **`Common/Assemblies/CarryCapacityMissingParts.dll`** — always loads (Common folder). Source:
  `Standalone/Source/CarryCapacityMissingParts/` (SDK-style csproj, net472, build with
  `dotnet build -c Release`; references `Krafs.Rimworld.Ref` + XmlExtensions.dll by absolute Workshop path;
  output goes straight to Common/Assemblies). **No Harmony** — pure StatPart injection.
- `MissingPartsBootstrap` (`[StaticConstructorOnStartup]`): reads XE settings once via
  `XmlExtensions.SettingsManager.TryGetSetting("Vita.CarryCapacityFromBionics", key)`
  (string values; compiled defaults MUST mirror the XML row defaults — XE only stores a key
  after the user saves the menu). Easy mode: the main box checkbox `ToggleSectionMissingParts`
  (default false) = every part at its compiled default, cap 100%. Advanced: each row's own toggle
  (default false). If any part is on, appends
  `StatPart_MissingBodyParts` to `VEF_MassCarryCapacity` and/or `CarryCapacityBonus`
  (GetNamedSilentFail — whichever exists). Master off = StatPart never injected = provably
  zero behavior change.
- Why StatPart works for both games: VEF and our Standalone assembly both transpile
  `MassUtility.Capacity` to return `GetStatValue(<their stat>)`, and StatParts run in
  `StatWorker.FinalizeValue` — after base + all implant statOffsets, before the minValue clamp.
  (A Capacity postfix was rejected: it would run twice — inside the StatWorker base-value call
  AND the outer call — double-dipping the penalty.)
- Rules implemented in `StatPart_MissingBodyParts`: all values are **percentages of the
  pawn's base capacity** (`BodySize × 35` kg — penalties scale with body size, i.e. children
  lose less in kg; user decision June 2026). Topmost visible missing part only
  (`GetMissingPartsCommonAncestors`, verified: BFS from core, skips subtrees under added parts —
  bionics/prosthetics count as present); damaged attached part contributes
  `pct × base × (1 − HP/maxHP)`; contributions grouped by limb root (highest TABLE ancestor
  or self) and each group capped at the root's value (mangled leg never worse than amputation).
  **Spine/Pelvis are one pair**: kept OUT of the weights map, handled separately — the WORSE
  of the two counts (max, not sum), one explanation line (`Missing spine+pelvis` when both).
  **Total reduction is capped** by the `MissingPartMaxReduction` setting (default 100% of
  base); negative finals are impossible (both stats have `minValue 0` — ours got it for this).
  **Part defs stay in the weights map even at 0** (unticked or zeroed): a limb root at 0
  caps its whole subtree at 0, so "Leg = 0" really disables the entire leg; the StatPart is
  only injected if at least one value is positive.
  Explanation lines (itemized per part + cap lines + "Raised to minimum") appear in the
  stat-breakdown dialog via `ExplanationPart`; that dialog is the only display surface (decided).
- **Max HP only through `PartMaxHealth.Get(part, pawn)`**, never `part.def.GetMaxHealth(pawn)`: with Elite Bionics Framework
  active the vanilla call logs a red "EBF protocol" error naming our namespace and ignores HP boosts. The helper binds
  `EBF.EBFEndpoints.GetMaxHealthWithEBF(BodyPartRecord, Pawn, bool)` by reflection, else vanilla.
- Settings: a "Missing body part penalties" block inside Core Implants, shown in Advanced mode
  when the main box checkbox is ticked (`1.6/MissingParts/Patches/CCFB_030_MissingParts.xml`, ungated,
  below `1.6/Ludeon/Core` in LoadFolders; it creates the Core section and inserts the block after
  the `CCFB_Core` rows; reset keys go to Core's button). First row = floor
  `MissingPartFloor` (default 0 kg, positive, no checkbox); then per-part
  `TogglePenaltyMissingPart<DefName>` (default false; renamed from `ToggleMissingPart…` so saved
  ON values from the old default were dropped) + `MissingPart<DefName>` kg rows via the menu-row-only PatchDef **`CCFB_PartRow`**
  (no hediff patch — all missing parts share one MissingBodyPart hediff def, which is why this
  feature is C#-only; CCFB_PartRow takes a 6th arg = the row tooltip; numeric uses XE
  `percent=true` — the STORED value is the plain percent number, e.g. "25", the field shows
  "25%". Numeric-label gotcha: XE gives the label exactly half the (width − padLeft) box;
  dropping padLeft bought room for "Reduce carry capacity by"). Values are positive percents.
  Defaults (VitaKaninen's June 2026 table; children of each limb sum EXACTLY to their parent,
  and a fully stripped body = exactly 100%): Spine/Pelvis 20 (ONE row/key
  `MissingPartSpinePelvis`), Leg 25 = Femur 12.5 + Tibia 5 + Foot 7.5; Toe 1 (5 toes < foot);
  Shoulder 15 = Clavicle 5 + Arm 10; Arm = Humerus 2.5 + Radius 2.5 + Hand 5;
  Hand = 5 × Finger 1. First row = `MissingPartMaxReduction` ("Cap reduction to this
  amount", default 100%). NOTE: keys `MissingPartFloor` and the old kg-value semantics are
  RETIRED — never reuse a key when its meaning changes (stale saved values would misparse).
  The section body opens with an explainer Text (inserted before the SplitColumn via
  `PatchOperationInsert`); every row has a tooltip (spine/pelvis explain why they matter
  for non-walking pawns: inventory + caravan weight pool).
