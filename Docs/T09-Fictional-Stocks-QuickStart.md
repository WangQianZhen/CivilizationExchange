# T09 — Fictional stock exchange MVP

## Purpose
A simple trading mechanic for the satire game Civilization Exchange,
integrated into the current `Battle_T03` T06 OFFICE -> mission -> result loop.

## Rules
- Fictional company: **Aether Dynamics** (not an actual public stock symbol).
- Initial cash: **$10,000.00** virtual game money.
- Initial share price: **$100.00** virtual game money.
- Quantity must be a positive whole number.
- BUY subtracts price × quantity from cash and increases holdings.
- SELL decreases holdings and credits cash.
- Cannot overspend cash, sell unowned shares, or use negative/zero quantities.
- Portfolio/net worth = cash + held shares × current price.
- Mission SUCCESS: share price × **1.10**; FAILED: price × **0.90**.
- Share price rounded to two decimal places; lowest possible price $0.01.
- Mission outcomes apply **once**, at result transition, not on each GUI repaint.
- Price, cash and owned shares persist **across runs during one Play session**,
  but reset when exiting Play mode. Saving to disk is T12.

## Test in Unity
1. Commit any local scene edits, update `feature/programming` branch in Rider.
2. Open `Assets/Scenes/Battle_T03.unity`; wait for scripts to compile.
3. Press Play; the OFFICE UI should show company, cash, price and holdings.
4. Enter quantity `5`, BUY: cash becomes $9,500.00, shares become 5,
   portfolio is still $10,000.00.
5. Enter quantity `2`, SELL: cash becomes $9,700.00, shares become 3.
6. Try BUY `99999`, SELL `99999`, `0`, `-1`, or text:
   should not change balances.
7. START MISSION -> T07 chip -> T08 room route -> boss SUCCESS.
   Price increases from $100.00 to $110.00, three shares worth $330.00,
   cash remains $9,700.00, net worth becomes $10,030.00.
8. RETURN TO OFFICE; verify assets persist; repeat with a FAILED run:
   current price decreases by 10% (e.g. $110 -> $99).
9. No Console red errors.

## Scope
This version does not change T08.2 physical door logic, does not add T10 favor,
T11 news, or T12 file saving. No real-world stock market integration.
The stock UI is temporary Unity OnGUI, not B teammate art/UI.

GitHub source was committed, but local Unity Editor behavior is not verified.
