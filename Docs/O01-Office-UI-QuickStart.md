# O01 — Runtime uGUI Office Shell (five navigation pages)

## Implemented
- One runtime-built screen-space Canvas with CanvasScaler (1600x900 reference).
- Five pages: OVERVIEW, STOCK MARKET, NEWS INTELLIGENCE, TECH COLLECTION,
  MISSIONS. All navigation buttons are functional.
- Overview reads current T09 asset values, T10 favor/policy, T07 collection
  and T06 mission counters.
- Stock page uses a Unity UI InputField and BUY / SELL buttons wired to the
  **existing** validated T09StockMarket Buy/Sell functions.
- News page shows the latest T10 policy and clearly marks random feed as a
  T11 placeholder (not fake news data).
- Collection page displays the three existing techs and which are unlocked
  in the current Play session.
- Missions page explains the existing single AI-sector demo and calls
  T06's existing START MISSION flow.
- Canvas is hidden during the T07 reward choice, actual T08.2 battle,
  room transition and T06 result view. The existing OnGUI handles those
  phases and is kept unchanged.
- No manual scene GameObject setup needed; Canvas and EventSystem are created
  at runtime using Unity's installed com.unity.ugui package. For existing
  EventSystem, the code adds a new Input System UI module only if missing.
- No scene YAML edits or new Office scene.

## Unity Test
1. Commit any local modifications, update feature/programming through Rider.
2. Open Battle_T03 and enter Play.
3. OFFICE now appears as a full-screen dark UI, not the old T06 OnGUI window.
4. Click all five sidebar items, confirm only one page at a time.
5. Verify OVERVIEW initial values: virtual assets $10,000.00, favor 50/100.
6. MARKET BUY 5 -> cash $9,500.00 / shares 5; SELL 2 -> 3 shares.
7. Check no overspending, overselling, or invalid quantity.
8. NEWS shows T11 placeholder, no random event expected yet.
9. COLLECTION shows three items and the in-session unlocked summary.
10. MISSIONS -> START MISSION -> T07 choice -> T08.2 rooms -> Boss.
11. Result -> RETURN TO OFFICE: Canvas returns, current price, favor,
    collection, wins/losses show the new values.
12. Confirm no red Console errors, no overlapping Office/Reward UI.

## Limitations / Follow-up
- This is **O01 functional navigation**, not B teammate's formal UI art.
- News content is a placeholder until T11; mission selection remains a
  single existing AI-sector mission, not multiple different assignments.
- Original T07 Reward, T06 Result and T08 battle HUD still use OnGUI.
- No disk persistence yet (T12).
- Runtime-generated default UI uses built-in LegacyRuntime.ttf font;
  official art assets and localized fonts can replace it in T13.
- Local Unity compilation and Play mode cannot be verified from GitHub;
  user should run acceptance tests.
