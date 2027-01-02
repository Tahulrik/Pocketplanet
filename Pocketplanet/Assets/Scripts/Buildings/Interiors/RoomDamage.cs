using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Buildings
{
	// Shares a building's missing health between its rooms.
	internal sealed class RoomDamage
	{
		const float Tolerance = .001f;
		readonly System.Random random;
		float[] losses = Array.Empty<float>();
		float capacity;

		public RoomDamage(int seed) => random = new System.Random(seed);

		public IReadOnlyList<float> Losses => losses;
		public float LossOf(int room) => losses[room];
		public DamageStage StageOf(int room) => BuildingDamage.StageFor(capacity - losses[room], capacity);

		public void Settle(int rooms, float health, float maxHealth)
		{
			if (rooms == 0)
				return;
			Refit(rooms, maxHealth / rooms);
			float missing = Mathf.Clamp(maxHealth - health, 0, maxHealth);
			float recorded = losses.Sum();
			if (missing > recorded + Tolerance)
				Land(missing - recorded);
			else if (missing < recorded)
				Heal(missing / recorded);
		}

		/// <summary>Takes over losses that were saved. Settling afterwards fits them to the building's health.</summary>
		public void Resume(float[] saved, float maxHealth)
		{
			if (saved.Length == 0)
				return;
			losses = saved;
			capacity = maxHealth / saved.Length;
		}

		void Refit(int rooms, float share)
		{
			if (losses.Length == rooms && Mathf.Approximately(capacity, share))
				return;
			capacity = share;
			Array.Resize(ref losses, rooms);
			for (int i = 0; i < rooms; i++)
				losses[i] = Mathf.Min(losses[i], capacity);
		}

		void Land(float amount)
		{
			int first = random.Next(losses.Length);
			for (int i = 0; i < losses.Length; i++)
			{
				int room = (first + i) % losses.Length;
				float taken = Mathf.Min(amount, capacity - losses[room]);
				losses[room] += taken;
				amount -= taken;
			}
		}

		void Heal(float remaining)
		{
			for (int i = 0; i < losses.Length; i++)
				losses[i] *= remaining;
		}
	}
}
