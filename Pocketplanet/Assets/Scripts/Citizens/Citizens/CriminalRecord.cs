using System.Collections.Generic;
using Buildings;
using Citizens.Actions;
using Saving;
using UnityEngine;

namespace Citizens
{
	internal sealed class CriminalRecord
	{
		readonly List<CriminalHideout> sources = new();
		float nextCrime = Time.time + Random.Range(5f, 20f);
		internal bool LastWasMafia { get; private set; }

		internal bool Robber { get; private set; }
		internal bool Mafia { get; private set; }
		internal string Title => Robber && Mafia ? "Robber and mafia" : Mafia ? "Mafia" : "Robber";

		internal void Join(CriminalHideout site)
		{
			sources.RemoveAll(one => !one.Active);
			if (!sources.Contains(site))
				sources.Add(site);
			Mafia |= site.IsFamily;
			Robber |= !site.IsFamily;
		}

		// Moving or finishing a shift doesn't clear the recruiting hideout.
		internal void Serve(Citizen_Civilian person)
		{
			Robber = sources.Exists(site => site.Active && !site.IsFamily);
			Mafia = sources.Exists(site => site.Active && site.IsFamily);
			if (!Mafia && !Robber)
				person.Crime = null;
			nextCrime = Time.time + 60f;
		}

		internal ResidentOffence Plan(Citizen_Civilian person)
		{
			if (Time.time < nextCrime || GodMode.ProtectCity || !Fright.InStreet(person))
				return null;
			LastWasMafia = Mafia && (!Robber || !LastWasMafia);
			var action = ResidentOffence.Find(person, LastWasMafia);
			nextCrime = Time.time + (action == null ? 15f : 120f);
			return action;
		}

		internal void Save(SavedValues to, SavedLinks links)
		{
			to.Set("robber", Robber);
			to.Set("mafia", Mafia);
			to.Set("crimeWait", Mathf.Max(0, nextCrime - Time.time));
			to.Set("lastMafia", LastWasMafia);
			int index = 0;
			foreach (var site in sources)
				if (site.Active)
					links.Refer(to, $"hideout{index++}", site.Place);
			to.Set("hideouts", index);
		}

		internal static void Restore(Citizen_Civilian person, SavedValues from, SavedLinks links)
		{
			if (from.Flag("robber") || from.Flag("mafia"))
			{
				var record = person.Crime ??= new CriminalRecord();
				record.Robber |= from.Flag("robber");
				record.Mafia |= from.Flag("mafia");
				record.nextCrime = Time.time + from.Number("crimeWait");
				record.LastWasMafia = from.Flag("lastMafia");
				for (int i = 0; i < from.Whole("hideouts"); i++)
					if (links.Find<Building_Normal>(from, $"hideout{i}")?.Hideout is { } site)
						record.Join(site);
			}
			if (person.HomeBuilding is Building_Normal_Residence home)
				home.Hideout?.Recruit(person);
		}
	}
}
