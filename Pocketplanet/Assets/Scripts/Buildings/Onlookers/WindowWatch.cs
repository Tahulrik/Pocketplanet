using System.Collections.Generic;
using System.Linq;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	/// <summary>Lets somebody who is at home open a window now and then and look out.</summary>
	[DisallowMultipleComponent]
	internal sealed class WindowWatch : MonoBehaviour
	{
		const float ShortestPause = 8f;
		const float LongestPause = 30f;

		Building_Normal_Residence home;
		SpriteRenderer facade;
		WindowLights lights;
		WindowMood mood;
		Daylight daylight;
		OpenWindow open;
		GameObject onlooker;
		Sprite art;
		Rect window;
		float nextLook;

		public static void Follow(Building_Normal_Residence home)
		{
			if (!home.TryGetComponent<WindowLights>(out var lights))
				return;
			var watch = home.gameObject.AddComponent<WindowWatch>();
			watch.home = home;
			watch.facade = home.Facade;
			watch.lights = lights;
			watch.mood = home.GetComponent<WindowMood>();
			watch.daylight = Daylight.For(PlanetHost.Active);
			watch.Rest();
		}

		void Update()
		{
			if (open != null)
				Attend();
			else if (Time.time >= nextLook && facade.isVisible)
				LookOut();
		}

		void Attend()
		{
			if (!IsPeaceful || facade.sprite != art)
				Destroy(open.gameObject);
			else if (!IsHome(onlooker) || !IsUnshuttered(window))
				open.Leave();
		}

		void LookOut()
		{
			Rest();
			if (!IsPeaceful)
				return;
			var people = home.PeopleInside.Where(IsHome).ToArray();
			var windows = UsableWindows().ToArray();
			if (people.Length == 0 || windows.Length == 0)
				return;
			onlooker = people[Random.Range(0, people.Length)];
			art = facade.sprite;
			int index = windows[Random.Range(0, windows.Length)];
			window = FacadeMap.For(art.name).Windows[index];
			open = OpenWindow.Create(facade, window, onlooker, lights.IsLit(index), home.GetComponent<RowDepthStyle>());
		}

		void Rest() => nextLook = Time.time + Random.Range(ShortestPause, LongestPause);

		bool IsPeaceful => home.Ready && !home.IsOnFire && !home.IsUnderWork && HouseInterior.Observed != home;

		bool IsHome(GameObject person) =>
			person != null && home.Inhabitants.Contains(person) && home.PeopleInside.Contains(person);

		bool IsUnshuttered(Rect opening) => mood == null || mood.IsOpen(opening);

		IEnumerable<int> UsableWindows()
		{
			bool day = daylight.IsDay(home.transform.position);
			var all = FacadeMap.For(facade.sprite.name)?.Windows ?? System.Array.Empty<Rect>();
			for (int i = 0; i < all.Count; i++)
				if ((day || lights.IsLit(i)) && IsUnshuttered(all[i]) && home.Openings.GetWindow(i) == WindowState.Intact)
					yield return i;
		}
	}
}
