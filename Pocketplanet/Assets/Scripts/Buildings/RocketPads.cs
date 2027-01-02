using PocketPlanet.Planet;

namespace Buildings
{
	internal sealed class RocketPads
	{
		readonly Building silo;
		readonly RocketModel[] models = new RocketModel[SiloSlots.Capacity];

		public RocketYard Yard { get; }

		public RocketPads(Building silo, SiloSlots slots)
		{
			this.silo = silo;
			Yard = new RocketYard(slots);
		}

		public bool TryStart()
		{
			if (!Yard.TryStart(out int slot))
				return false;
			Raise(slot);
			return true;
		}

		public void Resume(int slot, float progress)
		{
			if (Yard.TryResume(slot, progress))
				Raise(slot);
		}

		void Raise(int slot) =>
			models[slot] = new RocketModel(silo.Facade, silo.GetComponent<RowDepthStyle>(), slot);

		// Returns true when at least one rocket was finished by this step.
		public bool Advance(float seconds)
		{
			bool finished = Yard.Advance(seconds);
			for (int slot = 0; slot < models.Length; slot++)
				if (models[slot] != null)
					models[slot].Show(Yard.ProgressAt(slot).Value);
			return finished;
		}

		public bool TryTake(out RocketModel rocket)
		{
			rocket = null;
			if (!Yard.TryTake(out int slot))
				return false;
			rocket = models[slot];
			models[slot] = null;
			return true;
		}
	}
}
