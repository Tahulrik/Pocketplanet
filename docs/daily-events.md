# Daily events and the mock bank

Open the bank and tap **Log in to mock bank** to see a statement and use its savings for events. Tap **Log out** to return to random events. No credentials or network connection are involved. A new city starts logged out. Older saves also start logged out and finish any news already queued.

The choice affects daily events. The [daily award](daily-award.md), the budget's effect on [residents](city-vitals.md) and wealth recovery still follow the existing ledger in both modes.

## How a day is scored

Each day played adds four points of severity. Positive and negative scores are kept separately. A neutral day could bring two small rises in wealth against one robbery.

| Base day | Positive | Negative | Random days per seven played | Logged in at a 6,000 kr. weekly budget |
| --- | ---: | ---: | ---: | --- |
| Good | +3 | −1 | 2 | At least +3,000 kr. left |
| Neutral | +2 | −2 | 3 | Between −3,000 and +3,000 kr., excluding both ends |
| Bad | +1 | −3 | 2 | At or below −3,000 kr. |

- A shuffled week in random mode allocates **+14 and −14**. The bank replaces that day's draw with a result based on savings. A week using the bank can lean either way.
- Savings are the weekly budget plus net transactions since Monday in the mock statement. The thresholds below scale with that budget. They do not use the account's closing balance, build points or city wealth.
- Each unspent side rolls into the next day played, even across weeks. The bank shows the mood of the combined allocation and the scores still available. For example, carrying −2 into a good day makes +3 and −3, a neutral day. Closing and reopening on the same day keeps the same plan and timer. Days away add no new event scores.
- Logging in or out before the first event replaces only the four new points. After an event, the allocation stays fixed and the new eligibility rules apply to the next draw. Switching never pays the award again.
- The first draw comes after about 20 seconds of active city play after bank news. Further draws come every 45 seconds. Interiors, pauses, background time, God mode and Protect city pause the timer. Bigger events get proportionally more chances in each draw. A failed event spends nothing and another eligible event gets a turn. A guest who foils an attack uses up that attack.

## Daily event table

All rows require enough score remaining on the matching side. “Any” means that no savings test applies. The city requirements apply in both modes. Each named weekly limit allows one success across all rows sharing that name, over the same seven played days.

| Event | Score | Random savings | Mock bank savings | City requirements and effect | Weekly limit |
| --- | ---: | --- | --- | --- | --- |
| Wealth gain | +1 | Any | Any | One ready building can rise one wealth level | — |
| Grant | +1 | Any | ≥ +600 kr. | Room for one build point | — |
| Shop upgrade | +2 | Any | ≥ +1,500 kr. | An open shop can upgrade for free | Upgrade |
| Hideout cleared | +2 | Any | ≥ +1,500 kr. | One active criminal den or family hideout in a ready building is cleared for free. With none available the event spends no score | — |
| City festival | +2 | Any | ≥ +1,500 kr. | Happiness and wealth both ≥ 40. Safe fireworks at an occupied home above ground, with no show already running | Festival |
| New home | +3 | Any | ≥ +3,000 kr. | Room to start a free small home | Home |
| Clean utility grant | +3 | Any | ≥ +3,000 kr. | Happiness and wealth both ≥ 60. A missing solar farm, wind farm or spring waterworks arrives or goes into reserve | Clean plant |
| Targeted shop upgrade | +3 | Any | ≥ +6,000 kr. | An eligible shop. Prioritizes missing food, then cars | Upgrade |
| Wealth loss | −1 | Any | Any | One ready building can fall one wealth level | — |
| Fee | −1 | Any | ≤ −600 kr. | At least one resident and one build point to spend | — |
| Robbery | −2 | Any | ≤ −1,500 kr. | A robber arrives at a home with a local victim or a reachable open shop | Attack |
| Extortion | −2 | Any | ≤ −2,400 kr. | A mafia member arrives at a home or restaurant with a reachable extortion target | Attack |
| Criminal den | −3 | Any | ≤ −4,500 kr. | At least five residents. A room in a home recruits all current and future residents as robbers | Hideout |
| Family hideout | −3 | Any | ≤ −6,000 kr. | At least five residents. A restaurant recruits all current and future workers into the mafia | Hideout |
| Demotion | −2 | Any | ≤ −3,000 kr. | At least five residents. A shop loses a level or a larger home downsizes | Decline |
| Meteor | −3 | Any | ≤ −3,000 kr. | At least five residents | Attack |
| Abandonment | −3 | Any | ≤ −18,000 kr. | At least five residents. A home or shop closes | Decline |

The festival and clean utility grant need residents. They give a thriving city extra chances at [fireworks](fireworks.md) and [clean plants](arrivals.md). Ordinary arrivals, fireworks, hero rewards, street incidents and other simulation events still have their own timing. They do not spend this daily score. Shop upgrades also lift one building's wealth. Demotion and abandonment lower wealth for a quarter and half of eligible buildings respectively.

## Crime and police

Robbery and extortion each bring a persistent offender into town. They can arrive without a hideout and use no housing places. The daily score pays for the arrival. Each offence uses the offender’s own ability.

A hideout occupies one room in a ready home or restaurant that is free of fire and has no other hideout. Rooms in a home are shared, so the den affects the entire household. A family hideout recruits employees, including relief workers. Customers and visitors are safe from recruitment. Recruits keep their identities and can commit crimes between errands. A person can be both a robber and a mafia member.

Each offender has **one crime per 24 hours of real time**, shared across robbery and extortion. The cooldown starts at the first hold-up or threat. An unsuccessful search costs nothing. Changing roles, finishing a sentence, speeding up play or advancing the mock statement cannot refresh a charge. Time offline counts. Open a citizen’s **Info** to see their roles and remaining cooldown. [Heroes](blockman.md) have three interventions before recharging.

Open the building’s **Info** to find the room. There are two ways to stop recruitment and remove protection.

- **Police special operation.** Upgrade Dispatch in a police station to level 3 (Radio room). Choose **Clear den** or **Clear hideout** on the affected building and confirm. The operation costs **1 build point** and requires a free crew in range. The game checks again at confirmation and only charges for a successful clearance.
- **Positive event.** A lucky break clears one eligible site without police or build points. It spends **+2 event points** on success. A draw with no eligible site leaves those points available for another event or carryover.

Police can arrest protected offenders. At release, each active recruiting site still protects its own role, even after a move or job change. An arriving criminal gets protection from a matching hideout at their base. Once protection ends, serving a sentence removes the corresponding role from a resident or sends an arriving criminal away. An interrupted sentence never reforms anyone.

## Event jingles

A successful event plays a short, centered jingle at the effects volume, even across the planet, underground or in orbit. The music softens briefly. A shower gets one jingle while the existing siren follows the incoming meteors. The same sound playing or waiting in the queue covers repeated triggers during a burst. Different alerts take turns, with overlapping tails when several arrive together.

An event plays its jingle when it takes effect, including a building granted in reserve. Failed draws and loading a save stay silent. A foiled attack plays the prevention cue. The robbery and extortion cues announce the arrival of the offender. Their later actions keep the local scene sounds.

| Family | Related events | What to listen for |
| --- | --- | --- |
| Money | Grant and fee, wealth gain and loss | Three notes rise on a gain and fall on a loss. Grants and fees use the brighter bells |
| Construction | Shop upgrade, targeted shop, home, clean plant and clean factory | A rising leap on wooden keys. Bigger grants add a ringing answer |
| Decline | Demotion, abandonment and a broken bridge | A falling version of the construction theme with a lower ending for a closure |
| Robbery | Robber, criminal den | Plucked strings tiptoe up a half step, pause and drop. The den repeats the phrase lower with a second bass accent |
| Extortion | Mafia, family hideout | A muted trumpet slides down over the same plucked strings. The hideout slows the phrase and adds a low string chord |
| Relief | Hideout cleared, attack foiled and UFO driven off | A quick wooden pickup resolves upward into a bell |
| Sky | Meteor, meteor shower, storm, birds, space debris and solar flare | A small rise and a sharp fall. Showers and flares have an extra echo |
| Celebrations | Festival, bad fireworks, attraction and circus | A bouncing opening with a falling ending for dangerous fireworks |
| Street | Zombie, severe outbreak and werewolf | A falling leap and a half-step back. The outbreak descends again |
| Visitors | Guests, troublesome guests, time traveler, friendly aliens and UFO raids | A high answering chime for friendly arrivals and a lower reply for trouble |
| Heroes and emergencies | Hero, robot, villain, monster, fire and missile | Short brass and wood calls. Heroes rise, threats fall and fire alternates between two notes |
| Rainbow | Rainbow | An ascending bell run |

The [jingle player](../Pocketplanet/Assets/Scripts/Audio/EventJingles.cs) uses [short mono clips](../Pocketplanet/Assets/Resources/Audio/Events). Daily clips use the name of the corresponding `BudgetEvent` with the prefix `Jingle`.

## Other events

The separate [happiness events](blockman.md) work in both modes. Entering happiness of 80 or higher can bring heroes or a giant robot hangar. Entering −80 or lower can bring Block Luthor’s lair or Blockzilla. These draws have no savings or wealth requirement.

In the editor, **Next bank day** advances the shared schedule. **Simulate** remains a separate developer shortcut for the original single transaction outcome and disables saving for that session.

Adjust scores, thresholds and limits in [EventRule](../Pocketplanet/Assets/Scripts/Banking/EventRule.cs), day allocations in [DailyEvents](../Pocketplanet/Assets/Scripts/Banking/DailyEvents.cs) and timing in [EventDelivery](../Pocketplanet/Assets/Scripts/Banking/EventDelivery.cs).
