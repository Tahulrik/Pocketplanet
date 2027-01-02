# Blockman, Blockwoman and Block Luthor

Each hero is an existing resident. The city can have one man who becomes Blockman and one woman who becomes Blockwoman. The **Blockman** card in God mode's Events drawer chooses a resident for an available role. Dropping it with no eligible resident costs nothing.

- A city entering the high happiness range (80 or more) draws either the two hero roles or a giant robot hangar. A city entering the low range (−80 or less) draws either Block Luthor’s lair or Blockzilla. Both choices have equal odds. If one is unavailable, the other gets a turn. Leaving and re-entering the range allows another draw. The last range is saved.
- **Residents keep their roles** across saves, including roles granted with the card. The city fills earned vacancies when an eligible resident is available. The card earns nothing.
- **Cheats don't count.** Happiness earns nothing during God mode, Protect city, fixed happiness or fixed wealth.

## Special actions

Each hero has three interventions. Stopping a fire, zombie or meteor, driving off a UFO, defeating Blockzilla or winning a duel costs one use. A fight with several punches counts once for the winner. Block Luthor also has three uses, spending one per ray attack or duel won.

After the third use the resident waits 24 hours of real time to regain all three. Partial charges stay with the resident between appearances. The cooldown runs while the game is closed. Citizen **Info** displays charges for a known identity. [Criminal roles](daily-events.md#crime-and-police) have a separate, single-use allowance.

## Discovering an identity

A fire, incoming meteor, Blockzilla, hostile UFO or active zombie can call a hero into action. A resident free to respond looks for the nearest empty building on the same land. If all suitable buildings are occupied, they use the nearest one, even if another hero is changing there. They wait for a safe building if none is available. The resident takes two seconds to change clothes inside after entering. If the building becomes unsafe, the hero has to find another one. After the danger passes the hero resumes civilian life.

Follow a civilian through the change to see both names on both forms. Tapping the flying hero alone keeps the secret. Saves retain the discovery. The name editor changes only the civilian name.

## Block Luthor

One civilian takes the villain role when a lair stands in town. It can also be summoned from the God mode event menu. The lair stays until destroyed. It cannot be moved or demolished. Its owner follows the same eligibility, privacy and two-second change rules as a hero. The villain takes on one active hero, leaving any other hero free. With no hero out, he can shoot down deployed jets, wreck deployed tanks or stun officers on foot who are chasing criminals. Protect city suspends his attacks.

## Duels

The hero and Block Luthor each block the opening attack. They then take turns until one scores three hits. The colored squares show their scores. A blue guard absorbs the attack. Gold sparks indicate a hit and red sparks show a counter. Half of ordinary exchanges are blocked. Even opponents split the remaining outcomes equally. A hero scores on 32% of exchanges with Blockzilla, who scores on 18%. Blockzilla and the robot are evenly matched. A successful blow in a monster fight costs a fifth of the target’s full health.

On defeat the costume disappears. The original resident faints on reachable land and the medical service can take them to hospital. The resident survives and permanently retires from secret roles. Earned hero slots and an intact lair can choose other residents. The resident record saves retirement and outstanding care.

`Hero/HappinessEvents.cs` handles threshold crossings. `Hero/SecretIdentity.cs` and `Hero/HeroDuty.cs` handle transformations. `Hero/Clash.cs` resolves attacks. Run `AgentScripts/make-villain-art.py` for Block Luthor and the lair, and `AgentScripts/make-building-icons.py` for the event button.
