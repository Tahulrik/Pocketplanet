using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	internal sealed class ParkFront
	{
		readonly ParkBuilding park;
		readonly SpriteRenderer[] displays = new SpriteRenderer[3];
		readonly BigWheel wheel;
		readonly LevelPart[] tracks;
		readonly SpriteRenderer rails;

		internal ParkFront(ParkBuilding park)
		{
			this.park = park;
			wheel = park.GetComponentInChildren<BigWheel>(true);
			tracks = park.GetComponentsInChildren<LevelPart>(true);
			rails = Add("Tracks", -1);
			for (int i = 0; i < displays.Length; i++)
			{
				displays[i] = Add("Exhibit " + i, 1);
				displays[i].gameObject.AddComponent<ExhibitDisplay>();
			}
		}

		SpriteRenderer Add(string name, int order)
		{
			var wall = park.Facade;
			var part = new GameObject(name).AddComponent<SpriteRenderer>();
			part.gameObject.layer = wall.gameObject.layer;
			part.transform.SetParent(wall.transform, false);
			part.sortingLayerID = wall.sortingLayerID;
			part.sortingOrder = wall.sortingOrder + order;
			part.sharedMaterial = wall.sharedMaterial;
			if (park.TryGetComponent<RowDepthStyle>(out var style))
				style.SetBaseColor(part, Color.white);
			return part;
		}

		internal void Arrange(ParkPlan plan, int level)
		{
			bool coaster = false, turning = false;
			int count = 0;
			for (int i = 0; i < plan.Featured; i++)
			{
				coaster |= plan[i] == Exhibit.Coaster;
				turning |= plan[i] == Exhibit.FerrisWheel;
				if (plan[i] != Exhibit.Empty && plan[i] != Exhibit.Coaster)
					count++;
			}
			if (wheel)
				wheel.gameObject.SetActive(turning);
			int trackLevel = Mathf.Max(2, level);
			foreach (var track in tracks)
				track.gameObject.SetActive(coaster && track.Level == trackLevel);
			rails.sprite = coaster ? Resources.Load<Sprite>("Parks/Track" + trackLevel) : null;

			int place = turning ? 1 : 0;
			for (int i = 0; i < plan.Featured; i++)
			{
				if (plan[i] is Exhibit.Empty or Exhibit.Coaster or Exhibit.FerrisWheel)
					continue;
				var display = displays[place];
				display.gameObject.SetActive(true);
				display.GetComponent<ExhibitDisplay>().Set(park, plan[i]);
				Place(display.transform, place++, count);
			}
			for (int i = 0; i < displays.Length; i++)
				displays[i].gameObject.SetActive(i < place && !(i == 0 && turning));
		}

		void Place(Transform item, int index, int count)
		{
			bool zoo = park is Zoo;
			float left = zoo ? -.69f : -.67f;
			float right = zoo ? .21f : .43f;
			float space = (zoo ? .79f : .64f) / Mathf.Max(1, count - 1);
			float x = index == 0 ? left : right + (index - .5f) * space;
			item.localPosition = new Vector3(x, .03f);
			item.localScale = Vector3.one * ((index == 0 ? zoo ? .62f : .78f : space) / .84f);
		}
	}
}
