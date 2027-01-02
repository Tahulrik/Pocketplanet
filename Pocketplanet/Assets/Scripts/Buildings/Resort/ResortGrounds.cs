using System.Collections.Generic;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	// What a resort offers outdoors. Everything moves only while someone is inside the resort.
	public abstract class ResortGrounds : MonoBehaviour
	{
		protected const float Slack = 0.5f;
		readonly List<IMiniGuest> guests = new();
		readonly List<Sprite> painted = new();

		private protected Resort Owner { get; private set; }
		private protected RowDepthStyle Style { get; private set; }
		internal bool IsBuilt { get; private set; }
		internal abstract float StaySeconds(int outings);

		private protected abstract bool TryBuild(IPlanet planet);
		private protected abstract IMiniGuest Welcome(GameObject visitor);
		private protected abstract void Fit();
		private protected virtual void Run(float seconds) { }

		internal void Build(Resort owner)
		{
			Owner = owner;
			Style = owner.GetComponent<RowDepthStyle>();
			Building.OnDestroyed += Collapse;
			IsBuilt = TryBuild(PlanetHost.Active.Planet);
			if (IsBuilt)
				Fit();
		}

		private protected SpriteRenderer Add(string part, Sprite sprite, int order, Vector2 position) =>
			SlopePart.Add(transform, Style, part, sprite, order, position);

		private protected SpriteRenderer AddPainted(string part, Sprite sprite, int order)
		{
			painted.Add(sprite);
			return Add(part, sprite, order, Vector2.zero);
		}

		void OnDestroy()
		{
			Building.OnDestroyed -= Collapse;
			if (Style != null)
				foreach (var part in GetComponentsInChildren<SpriteRenderer>(true))
					Style.Forget(part);
			foreach (var sprite in painted)
			{
				Destroy(sprite.texture);
				Destroy(sprite);
			}
		}

		void Collapse(GameObject building)
		{
			if (building == Owner.gameObject)
				gameObject.SetActive(false);
		}

		void Update()
		{
			if (!IsBuilt)
				return;
			Fit();
			RemoveDeparted();
			if (Owner.PeopleInside.Count == 0 || !Owner.Open)
				return;
			WelcomeArrivals();
			Run(Time.deltaTime);
			foreach (var guest in guests)
				guest.Advance(Time.deltaTime);
		}

		void RemoveDeparted()
		{
			for (int i = guests.Count - 1; i >= 0; i--)
			{
				if (guests[i].Visitor != null && Owner.PeopleInside.Contains(guests[i].Visitor))
					continue;
				guests[i].Remove();
				guests.RemoveAt(i);
			}
		}

		void WelcomeArrivals()
		{
			foreach (var visitor in Owner.PeopleInside)
				if (visitor != null && !IsWelcomed(visitor))
					guests.Add(Welcome(visitor));
		}

		bool IsWelcomed(GameObject visitor)
		{
			foreach (var guest in guests)
				if (guest.Visitor == visitor)
					return true;
			return false;
		}
	}
}
