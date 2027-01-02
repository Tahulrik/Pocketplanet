# First-time tips

Ulrik, 2027-01-02: small tutorial tips. The first time something happens the game pauses, the camera zooms in on it, and a short text says what the player can do about it. If the player already has the answer, the text explains the situation and adds a compliment instead. No wording is shared between tips. Without holding the player's hand too much.

| Tip | Moment | Camera | Already handled when |
| --- | --- | --- | --- |
| Layers | The player has just placed their second building on the surface. The bank and homes the city starts itself do not count | The new site | They have swiped between layers before |
| Crime | The first robber or mobster | Them | A police station stands or is being built |
| Blockzilla | He has come out of the sea | Him | A military base |
| Meteor | A meteor is 15 units above the ground | It | A missile silo with a launcher |
| Fainting | Anybody but a criminal faints outside | Them | A hospital |
| Fire | A building burns | It | A fire station |
| Utilities | 2 minutes of play in which a power or a water plant was neither standing nor being built | The bank. The icons show only what is missing | Never: with both plants there is no such moment |
| Shop | The player's first shop or restaurant is finished | It | A factory makes its goods and reaches it. Any factory for a general store |
| Factory | The first factory is finished, 3 seconds later so that people can be hired | It | No workplace is without an employee, except where the player closed the work slots |
| Hero | Blockman or Blockwoman takes off for the first time | Them | The player has found out who it is |
| Villain | Block Luthor is out in costume for the first time | Him | The city has a hero |
| Hideout | The first criminal den or family hideout appears | Its building | A police station in range with Dispatch at level 3 |
| Guest | The first special guest from a resort is outside | Them | An attraction takes visitors |
| Character | The first special character who brings their own home is out: Doctor Who, a circus artist or an explorer from the alien ship. Not Count Blockula, whose mansion the player builds | Them | Never: there is nothing to prepare |

The guest tip came last ("Final element i would want is when the first guest appears"). Special characters have a tip apart from resort guests: "It should be the difference between special resort guests, and special characters doctor who, but there are also others". The three before them were added later that day, after Ulrik: "I could imagine first time blockman is on screen, or block luthor perhaps. Perhaps the new criminal dens". The hero tip never says who it is.

## How it works

- The icons carry no cross or plus (Ulrik: they "dont make much sense for the most part").
- `FirstTips` (on the `GameHandler`) holds the kinds that were seen and a list of moments that wait. It shows a moment as soon as nothing is in the way: no loading, no open screen (`CityInterior.IsOpen`), nothing being placed, moved or picked, no finger on the glass, the camera at rest, the game not paused. At least 2 seconds lie between two tips.
- A `TipMoment` knows its subject, when it can be shown (`IsReady`) and whether it is still going on. One that is over is dropped and the kind stays unseen, so the next one gets the tip.
- `TipWatch` makes the moments from events that exist, plus `Citizen_Criminal.Arrived` and the finished building in `Building_ConstructionSite.Finished`.
- `TipDialog` sits at the bottom, and at the left on a wide screen so that the middle stays free. It is a modal screen like the character editor: it counts as `CityInterior.IsOpen`, sets `Time.timeScale` to 0 and puts the old pace back in `OnDestroy`, and hides the HUD with `CityHudVisibility`. In the layers tip the HUD stays, and two fingers show the swipe while the layers really change. The layer from before comes back at the end. "Got it", Escape or Android's back closes it. A kind counts as seen once its tip is closed.
- `CameraController.ShowPlace` clears other motion and moves in unscaled time, also up to a meteor above the height limit. People get a close-up, since they are small. Closing the tip brings the camera back to the usual distance, and from a meteor down to the ground where it lands. It uses `overviewFloor` so that the closing round menu (`ReleaseSelectionFrame`) doesn't stop it.
- A station counts as the answer wherever it stands. The camera switches to the layer of what it shows.
- Shops need a factory and factories need a worker, as the texts say, since [the rules](2027-01-02-supplies-and-factory-workers-design.md) changed on the same day.
- `TipsPart` saves what was seen, how many buildings the player placed, whether the player has swiped, and the time spent without utilities. A city from before this has seen nothing.
- Tips stay off when Play Mode was started by a script or a test. Those switch the component on when they need it.
