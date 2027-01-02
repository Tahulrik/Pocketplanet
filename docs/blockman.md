# Blockman and Blockwoman

Each hero is an existing resident. The city can have one man who becomes Blockman and one woman who becomes Blockwoman. The **Blockman** card in God mode's Events drawer chooses a resident for an available role. Dropping it with no eligible resident costs nothing.

- **Earn the heroes** by reaching an average happiness of 80. Nothing else is needed. Reaching it chooses one of the possible events at random, and the heroes are the only one so far. Both roles are earned at once, and stay earned when happiness falls again.
- **Residents keep their roles** across saves, including roles granted with the card. The city fills earned vacancies when an eligible resident is available. The card earns nothing.
- **Cheats don't count.** Happiness earns nothing during God mode, Protect city, fixed happiness or fixed wealth.

## Discovering an identity

A fire, incoming meteor, Blockzilla, hostile UFO or active zombie can call a hero into action. A resident free to respond looks for the nearest empty building on the same land. If all suitable buildings are occupied, they use the nearest one, even if another hero is changing there. They wait for a safe building if none is available. The resident takes two seconds to change clothes inside after entering. If the building becomes unsafe, the hero has to find another one. After the danger passes the hero resumes civilian life.

Follow a civilian through the change to see both names on both forms. Tapping the flying hero alone keeps the secret. Saves retain the discovery. The name editor changes only the civilian name.

The threshold is in `Assets/Scripts/Hero/HappinessEvents.cs`, which checks the city and chooses the event. Another event is a component that implements `IHappinessEvent`, added in `GameHandler`, and it has to save that it happened. One event is chosen for each city; whether a city can earn another one is not decided. `HeroArrival` brings the heroes and `HeroPart` saves that the heroes are earned. The resident record stores the role and discovery.
