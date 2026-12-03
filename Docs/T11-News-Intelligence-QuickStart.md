# T11 / O04 — Random News Intelligence

## Feature
- Eight **fictional** pre-authored AI industry news stories, classified TECH,
  MARKET or POLITICS, with positive/negative stock and optional favor impacts.
- Exactly one random story is resolved per completed mission, after the
  normal T09 success/failure price change and T10 favor/policy settlement.
- Favor impact from news can itself cross T10's 0/100 threshold and trigger
  the established policy shock (then reset favor to 50).
- A completed-run-number guard prevents duplicate application. MARK AS READ
  only clears the notification, never applies a second impact.
- A history of up to 12 recent stories is held in Play-session memory; the
  seven newest entries are visible in the Office NEWS page.
- On RETURN TO OFFICE, the news page opens automatically when unread.
- Previous features remain unchanged: O01 Canvas navigation, T09 trading,
  T10 favor, T07 collectibles and T08.2 battle rooms.
- No permanent file saving (T12), real news provider, or actual financial data.

## Example stories
| Story | Category | Stock | Favor |
|---|---|---:|---:|
| AI CHIP BREAKTHROUGH | TECH | +8% | 0 |
| MODEL SAFETY REVIEW | TECH | -7% | 0 |
| AUTOMATION INVESTMENT WAVE | MARKET | +6% | 0 |
| SELLING PRESSURE | MARKET | -6% | 0 |
| PRESIDENT PRAISES AI | POLITICS | +3% | +5 |
| PUBLIC POLICY HEARING | POLITICS | -3% | -5 |
| INFRASTRUCTURE GRANT | POLITICS | +5% | +5 |
| EXPORT ORDERS DELAYED | MARKET | -5% | -5 |

## Unity acceptance
1. Update Rider feature/programming; open Battle_T03.
2. Play -> OFFICE -> NEWS: no news initially.
3. Complete a mission. Its normal mission stock/favor changes occur.
4. RETURN TO OFFICE -> automatically selects NEWS with latest run, title,
   category, description and numerical effects.
5. MARK AS READ changes the unread status, not stock or favor.
6. Switch to STOCK and back; no duplicate event or change in price.
7. Complete a second run; another headline appears and archive grows.
8. Test a politics article (+/-5 favor), and confirm no double application.
9. Check normal mission trading, favor, collectibles, boss and physical doors.
10. No red Console errors.

## Notes
A latest-news display and seven-entry archive use O01's runtime uGUI.
There is no separate news confirmation popup; after returning Office, the
user automatically lands on the news page. UI redesign is T13.
Unity Editor was not available to execute a local Play test.
