using Buildings;

/// <summary>Every tip in both versions. No two tips may share a phrase, also not in their compliments.</summary>
internal static class TipTexts
{
	internal static Tip For(TipKind kind, TipAnswers city, bool handled) => kind switch
	{
		TipKind.Layers => new Tip("There is more behind this street", handled
			? "Sliding two fingers up or down leads to the front, middle and back layer, and you have tried it already. Look at you go!"
			: "Your planet has three layers to build on. Swipe up or down with two fingers to step from one to the next."),
		TipKind.Crime => Answered("Sticky fingers", "Police", handled,
			"This crook is up to no good, and nobody is stopping them. Build a police station, and officers will chase criminals down.",
			"Crime has found its way here. Your police station sends somebody after every thief close enough. Phew, good thing you sorted that out early!"),
		TipKind.Blockzilla => Answered("Blockzilla!", "Military", handled,
			"He flattens one house after another until something drives him off. Soldiers from a military base can take him on.",
			"The big guy wants to trample your homes, which is exactly what your military base is for. What a relief that you saw him coming!"),
		TipKind.Meteor => Answered("Look up!", "Military", handled,
			"A rock from space is about to hit the ground, and it will hurt. With a missile silo and a launcher inside, you can shoot the next one out of the sky.",
			"Falling meteors wreck whatever they land on. The launcher in your silo fires at them on its own, so well done for thinking ahead. That could have been nasty!"),
		TipKind.Fainting => Answered("Somebody fainted", "Hospital", handled,
			"People who get hurt too badly collapse. They wake up by themselves after a long while, but paramedics from a hospital help them much sooner.",
			"This poor soul ran out of health and needs care. Lucky for them, you thought of a hospital before anyone had to ask!"),
		TipKind.Fire => Answered("Fire!", "Fire", handled,
			"Flames keep eating at a building until only rubble is left. A fire station has crews who put them out.",
			"Left alone, this blaze would burn the whole place down. Breathe out, you planned for a fire station before the first spark!"),
		TipKind.Shop => Answered("Open for business", "Office", handled,
			"Shelves don't fill themselves. Supplies for shops are produced in factories, so place one nearby and pick the product this city needs.",
			"What is sold here starts out in a factory, and you already have one of those. Clever, that is the supply chain done!"),
		TipKind.Factory => Answered("Hands wanted", "Office", handled,
			"Buildings that offer jobs only function while people work in them. If positions stay empty, more homes bring more residents.",
			"Without workers, a city full of fine buildings does nothing at all. No workplace of yours stands empty, so you clearly know how this works."),
		TipKind.Hero => new Tip("Is it a bird?", handled
			? "You followed a resident into their disguise, so this secret is yours already. Sharp eyes! Whoever wears the cape returns to everyday life once the danger is gone."
			: "One of your residents leads a double life. They slip into a costume when disaster strikes, and change back afterwards. Who could it be?", "Hero"),
		TipKind.Villain => Answered("Block Luthor", "Hero", handled,
			"This villain attacks jets, tanks and police officers, and his lair keeps him in business. Only a costumed hero can beat him, and those show up where everyone is very happy.",
			"He is out to ruin your hero's day, and the two will settle it in a duel. Luckily somebody brave already lives here, or nobody could stand up to him!"),
		TipKind.Hideout => Answered("A secret address", "Police", handled,
			"Criminals have taken over a room, and the people who live or work in there join them. Give police within range a level 3 Dispatch room, then tap this building and pay 1 point to clear it out.",
			"Crooks are recruiting behind this door. Your police have the level 3 Dispatch room that a raid takes, so select the building and send them in. Excellent preparation!"),
		TipKind.Guest => Answered("A famous face", "Attraction", handled,
			"Your guest suite has its first celebrity, who stays for a few minutes. Every one of them has a different effect on town, so tap them and pick Info. Attractions would keep them around longer.",
			"A star has checked in at your resort! Most bring a talent and a few cause trouble, which Info tells you when you tap them. Your attractions give them a reason to stay longer. What a wonderful host!"),
		TipKind.Character => new Tip("No reservation needed", "Some special characters never book a hotel. They turn up on their own and bring the place they live in, be it a circus tent, a time machine or a flying saucer. What they do is unlike anybody else, and their Info explains it."),
		_ => Utilities(city.HasPlant(UtilityKind.Power), city.HasPlant(UtilityKind.Water))
	};

	static Tip Answered(string title, string sign, bool handled, string missing, string present) =>
		new(title, handled ? present : missing, sign);

	static Tip Utilities(bool power, bool water) => new(
		power ? "The taps are dry" : water ? "Who turned off the lights?" : "Nothing is connected",
		(power ? "Your bank has electricity but no water."
			: water ? "Your bank has water but no electricity."
			: "Your bank has neither power nor water.")
		+ " Hardly any building works properly without both, so add "
		+ (power ? "a water plant." : water ? "a power plant." : "a power plant and a water plant."),
		power ? new[] { "Water" } : water ? new[] { "Power" } : new[] { "Power", "Water" });
}
