# Blockman and Blockwoman

Each hero is an existing resident. The city can have one man who becomes Blockman and one woman who becomes Blockwoman. The **Blockman** card in God mode's Events drawer chooses a resident for an available role. Dropping it with no eligible resident costs nothing.

- **Earn a hero** by reaching 20 ready buildings, 80 average happiness and 75 average wealth on seven different days. Fourteen qualifying days earn both roles. The days can be spread out. One successful check counts for the day.
- **Residents keep their roles** across saves, including roles granted with the card. The city fills earned vacancies when an eligible resident is available. The card adds no qualifying days.
- **Skipped days count.** *Next bank day* in the debug menu lets the city count once more.
- **Cheats don't count.** Days with God mode, Protect city, fixed happiness or fixed wealth do not count.

## Discovering an identity

A fire, incoming meteor, Blockzilla, hostile UFO or active zombie can call a hero into action. A resident free to respond looks for the nearest empty building on the same land. If all suitable buildings are occupied, they use the nearest one, even if another hero is changing there. They wait for a safe building if none is available. The resident takes two seconds to change clothes inside after entering. If the building becomes unsafe, the hero has to find another one. After the danger passes the hero resumes civilian life.

Follow a civilian through the change to see both names on both forms. Tapping the flying hero alone keeps the secret. Saves retain the discovery. The name editor changes only the civilian name.

The thresholds are in `Assets/Scripts/Hero/HeroRules.cs`. `HeroArrival` checks the city, `HeroProgress` counts the days and `HeroPart` saves progress. The resident record stores the role and discovery.
