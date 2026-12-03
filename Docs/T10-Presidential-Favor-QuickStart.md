# T10 — Presidential Favor & Political Risk MVP

## Scope

The fictional president's favor gauge is now integrated with T06/T09.

- Starting favor: **50/100**.
- Mission success: **+15** favor.
- Mission failure: **-15** favor.
- Values always clamped between 0 and 100.
- At favor **100**: fictional presidential policy shock, *additional* -20%
  virtual AI share-price adjustment; favor resets to 50.
- At favor **0**: fictional industry crisis, *additional* -35% share-price
  adjustment; favor resets to 50.
- A normal mission price adjustment is still applied first (+10% for
  success, -10% for failure). Then a policy shock may apply after it.
- All prices are virtual amounts; no real stock-market data.
- Current favor, risk status and event message appear in Office.
- Settlement panel shows favor change, trigger, event count and final price.
- When an extreme event triggers, it is counted once and the favor resets;
  the same result cannot trigger again in OnGUI repaint.
- Values persist while Play is active; disk saving is still reserved for T12.

## Example scenarios

| Starting favor | Result | Favor afterward | Policy |
|---|---|---|---|
| 50 | Win | 65 | none |
| 65 | Win | 80 | none |
| 80 | Win | 95 | none |
| 95 | Win | 50 | Trigger 100, AI price ×0.80 |
| 50 | Loss | 35 | none |
| 35 | Loss | 20 | none |
| 20 | Loss | 5 | none |
| 5 | Loss | 50 | Trigger 0, AI price ×0.65 |

For example, with price 100 and favor 95, a win first increases price
to 110, then policy shock reduces 110 to 88. The next mission begins with
favor reset to 50.

## Unity test

1. Save/commit local scene edits. In Rider, update branch
   `feature/programming` (merge rather than force-push).
2. Unity open `Battle_T03`, wait for compilation and inspect Console.
3. Play: Office shows favor 50/100 and STABLE.
4. Complete one mission: price +10%, favor 65/100. Return to Office.
5. Repeat wins to 80, 95, then 100: policy shock occurs once,
   favor resets to 50 and price drops an additional 20%.
6. Fresh Play: four losses from 50 -> 35 -> 20 -> 5 -> 0
   trigger the -35% industry crisis and reset to 50.
7. Buy or sell in OFFICE and verify the stock holdings and cash
   persist; policy only changes share price, not share count/cash.
8. Verify T07 chip, T08.2 doors, Boss victory and failure still work.
9. Check no red Console errors.

## Current limitations

- T11 random news is not implemented yet; T10 policy text is a
  deterministic settlement notice, not a randomly drawn news card.
- T12 disk saving is not implemented yet.
- Office and result UI still use temporary OnGUI layout, to be replaced in T13.
- This commit is **not tested in the user's Unity Editor**. Confirm actual
  behavior before marking T10 as complete.
