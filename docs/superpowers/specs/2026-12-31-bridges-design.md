# Bridges

First half of step 8 of [getting around](2026-12-31-getting-around-notes.md). Status: Ulrik asked for it on 2026-12-31: "Please add the bridges. A bridge is for vehicles, but can be upgraded with pedestrian access. different skins should be used depending on the length of the bridge". Being built.

## Decided by Ulrik

- A bridge is for vehicles.
- An upgrade opens it to people on foot. This changes "nobody walks across the sea": people cross where a bridge has a walkway, and nowhere else.
- A new bridge gets a random look, and the player can upgrade it into any other (Ulrik, later on 2026-12-31: "the bridges should be able to be upgraded into any look. Just let it be randomized initially"). This replaced his first rule that the length decides.
- From earlier rules: new construction is blue with a crane, an upgrade is green, takes time, is permanent and asks first.

## Steps

1. The bridge with its looks, and the walkway. This document.
2. Residents who own a car drive across, also without the walkway. Until then only the factory's delivery van uses the road. Ulrik has been asked.

## My calls

- **Placing:** drop the card on a sea, or just beside one, in any layer. The bridge snaps from shore to shore. One bridge per sea. It takes no land, so harbors and beaches keep their place. It belongs to every layer: always in front, never shaded or shrunk.
- **Looks:** beam, arch and suspension bridge, each at every length. Seas on 300 generated planets are 4.4 to 8.6 wide. On shorter seas the arch and the towers are lower, so they keep their proportions.
- **Random look:** drawn before the card is picked up (`BridgeKinds.Upcoming`), so the held card, the shadow, the building site and the bridge all show the same one.
- **Changing the look:** 1 point and 6 seconds (`BridgeUpgrade.LookCost`), as often as the player likes. It changes nothing else: the walkway stays and traffic goes on. While the question is open, the bridge shows the new look.
- **Road:** it continues the road that is drawn on land in front of buildings, in the same colours and at the same depth. A railing runs where the pavement would be. The walkway replaces the railing's place with the light pavement people walk on, and moves a lower railing behind them.
- **Price:** 3 points, the walkway 2 more and 12 seconds of work (6 per point). The bridge stays up meanwhile.
- **Bridges don't burn.** Without a walkway no fire crew could reach one. They take damage from meteors and Blockzilla, show it, and can be repaired.
- **A bridge without health left** breaks and stays (2027-01-01, see `2027-01-01-roads-and-bridges-condition-design.md`). Only the player removes one.
- **A bridge that breaks or is removed** puts everyone on it ashore, stunned for a few seconds like people flung from a building. Nobody ends up in the sea.
- The city never builds one itself. No power needed. No inside.
- Ships pass under it. Trains and harbors keep working beside it. People take whichever way is quickest.

## How it gets made

- **`Seas`** (Planet, pure): the stretch of sea at an arc, or within 0.6 of its shore, as an `ArcRange`. Narrower than 1 is a puddle, as in `LandMap`. The range ends 0.01 inside the water. What a bridge reserves is half a sample shorter at each end, because a building on the shore may lean that far over the water.
- **Placement:** `PlacementRuleKind.Spanning` (unused so far) now means this. `Footprint.AcrossSea`; `PlacementValidator` takes the sea as the range and needs it free in every row. Refusals `NoSea` ("Needs a sea to cross") and `AlreadyBridged` ("There is a bridge here already"). `SpanningRule`, which needs a width known beforehand, and `maxSpan` go.
- **`IStandsAcrossLayers`** (marker, like `IShapesItsGround`): `PlanetOccupant` reserves a row but skips the row scale, shade, foundation and row picking, and puts it just in front of the planet (order -1, people are at 0 and up). A construction site for such a building gets the marker too. The held card and `PlacementShadow` skip the row scale as well.
- **`LandMap.AddCrossing` / `RemoveCrossing`**: a crossing's samples stop being sea, then lands are found again. There are two maps: `Reach.Land` for people, opened by a finished walkway, and `Reach.Roads` for vehicles, opened by every bridge that stands. Continents keep their own numbers (`ContinentAt`), so a walkway takes nothing away from stations that are joined by train, ship or plane, and no tunnel is dug under a bridged sea.
- **`Bridge : Building`**: its look, picture, walkway, two `Crossing`s. It opens them while it is `Ready` and closes them, on the same `LandMap`, when it is disabled or destroyed. When it is destroyed with an open walkway, people on it are moved to the nearest shore with a `StunAction`. Someone flying is left alone.
- **`BridgeArt`**: paints a bridge as a `Sprite` at 100 pixels per unit, from a function of (distance along, height) bent around the rim, like `PisteArt`. Up to about 1080 by 430 pixels, painted in 20 to 90 ms on a desktop. Every look, walkway and damage stage of the widest sea together would take about 25 MB; measure both on a phone. Cached by kind, span, walkway and damage stage, so dragging and damage don't paint every frame. Kind is stored on the bridge. Three kinds: `BeamDesign`, `ArchDesign`, `SuspensionDesign` behind one interface.
- **`BridgeCover`**: the tarps along the deck, blue for new and green for an upgrade or a repair, bent around the rim. `Building.RaiseCover(purpose)` returns the ordinary `WorkScaffold` and `Bridge` overrides it, so `BuildingRepair` needs no special case. A new bridge goes through the normal construction site, whose own picture is hidden.
- **The walkway work** is the shared `UpgradeWork`. `IWorkCover` lets it and `BuildingRepair` use the bridge's own tarps.
- **Road on land:** `RoadMap` ends the road at the shore of a bridged sea instead of at the beach, so the two meet.
- **Depth:** bridge order -1 at z .05, the van in front of it at z 0, ships behind it at z .1.
- **Tapping:** the picture's box is mostly sky and sea, so `WorldPicker` asks an `IShapedTarget` whether the point is on the bridge itself.
- **Collider:** one polygon along the deck. One, because `MeteorImpact` hits once per collider.
- Menu: `CardInfo` under Utilities. `BridgeActions` for the upgrade. Info tells kind, length, and who may cross.

## Approaches

1. **Open the sea in the land map** (chosen). One place, and everything that asks about reach follows.
2. A transit network with the bridge as a ride. People would vanish from the street and wait for a timetable, and seats make no sense on a walkway.
3. A fixed-width building like the old `SpanningRule`. Seas differ in width, so it would hang short or bury itself in land.

## Checks

- Edit Mode: the sea at an arc, across arc zero, near the shore, puddles, no sea; a second bridge refused, also from another layer; harbor on the shore still fits; crossing joins and parts lands, twice, with all seas crossed.
- Play Mode: nobody crosses before the walkway; an errand on foot after it; a bridge that falls with people on it; demolished during the walkway work.
- Watch: the three looks, the shadow, the building site, the upgrade, damage, tapping a building beside the bridge.

## Left out

Cars, other price per length, tolls, opening for ships.
