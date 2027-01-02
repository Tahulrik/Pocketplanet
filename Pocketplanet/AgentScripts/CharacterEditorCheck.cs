using System.Linq;
using PocketPlanet.Planet;
using System.Reflection;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

// Opens the character editor from the round menu in Play Mode, taps through it and takes pictures. Start a test level first.
public static class CharacterEditorCheck
{
	const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;

	public static async Task<string> Run()
	{
		if (!Application.isPlaying)
			return "Play Mode required";
		Citizens.Citizen_Civilian person = null;
		for (float end = Time.realtimeSinceStartup + 40f; person == null && Time.realtimeSinceStartup < end; await Wait(.3f))
			person = Object.FindObjectsByType<Citizens.Citizen_Civilian>().FirstOrDefault(one => !one.inBuilding && WorldPicker.IsPickable(one.gameObject));
		if (person == null)
			return "Nobody came out";
		var selection = Object.FindAnyObjectByType<WorldTapSelector>().Selection;
		BuildRowSelection.Active.Select(person.GetComponent<RowDepthStyle>()?.Row ?? BuildRowSelection.Active.Current);
		GameHandler.Instance.CameraController.FocusOn(person.transform);
		await Awaitable.WaitForSecondsAsync(1.5f);
		selection.Select(person.gameObject);
		await Awaitable.WaitForSecondsAsync(1f);
		await Shoot("menu");
		float zoom = Camera.main.orthographicSize;
		var place = Camera.main.transform.position;
		Press("Edit");
		await Wait(.3f);
		string log = $"{person.name}: open {CharacterEditor.IsOpen}, pace {Time.timeScale}\n";
		await Shoot("face");
		Object.FindAnyObjectByType<Slider>().value = 78;
		Press("Brows");
		await Wait(.1f);
		await Shoot("brows");
		Press("Brows_Bushy");
		Press("Mouth");
		await Wait(.1f);
		Press("Mouth_Grin");
		await Wait(.1f);
		await Shoot("old");
		Press("Hair");
		await Wait(.1f);
		await Shoot("hair");
		Press("Clothes");
		await Wait(.1f);
		Press("Clothers_Shirt_Skull");
		await Wait(.1f);
		await Shoot("clothes");
		Press("Extras");
		await Wait(.1f);
		Press("Accessories_Hat_TopHat");
		await Wait(.1f);
		await Shoot("extras");
		Object.FindAnyObjectByType<InputField>().text = "Grandpa Skull";
		Press("Done");
		await Wait(1.5f);
		log += $"closed {!CharacterEditor.IsOpen}, pace {Time.timeScale}, zoom {zoom} -> {Camera.main.orthographicSize}, moved {(place - Camera.main.transform.position).magnitude:0.00}\n";
		await Shoot("back");
		return log + await Sideways(person);
	}

	// A lying tablet, someone in uniform, and taking everything back.
	static async Task<string> Sideways(Citizens.Citizen_Civilian person)
	{
		var uniform = person.GetComponent<Citizens.WorkUniform>() ?? person.gameObject.AddComponent<Citizens.WorkUniform>();
		uniform.Wear(Special.SpecialType.Police);
		UnityEditor.PlayModeWindow.GetRenderingResolution(out uint width, out uint height);
		UnityEditor.PlayModeWindow.SetCustomRenderingResolution(1600, 1000, "Landscape check");
		try
		{
			await Wait(.3f);
			var selection = Object.FindAnyObjectByType<WorldTapSelector>().Selection;
			selection.Clear();
			selection.Select(person.gameObject);
			await Wait(.8f);
			Press("Edit");
			await Wait(.3f);
			string log = $"uniform while editing {uniform.IsWorn}";
			Press("Clothes");
			await Wait(.1f);
			Press("Suit, dress");
			await Wait(.1f);
			await Shoot("sideways");
			Press("Clothes_Suite_Summerdress_01");
			Press("Face");
			await Wait(.1f);
			Press("Mouth");
			await Wait(.1f);
			await Shoot("mouths");
			string before = Worn(person);
			Press("Undo all");
			await Wait(.1f);
			log += $"\nbefore undo {before}\nafter undo {Worn(person)}";
			Press("Done");
			await Wait(.5f);
			await Shoot("uniform");
			return log + $"\nuniform after {uniform.IsWorn}";
		}
		finally
		{
			UnityEditor.PlayModeWindow.SetCustomRenderingResolution(width, height, "Portrait");
			uniform.TakeOff();
		}
	}

	static string Worn(Component person) => string.Join(", ", person.GetComponentsInChildren<SpriteRenderer>()
		.Where(layer => layer.enabled && layer.sprite != null).Select(layer => layer.sprite.name));

	static async Task Wait(float seconds)
	{
		for (float end = Time.realtimeSinceStartup + seconds; Time.realtimeSinceStartup < end;)
			await Awaitable.NextFrameAsync();
		await Awaitable.NextFrameAsync();
	}

	static void Press(string name)
	{
		var button = Object.FindObjectsByType<Button>().FirstOrDefault(one => one.name == name || one.name == name + "_0");
		if (button == null)
			Debug.LogWarning("No button " + name + " among " + string.Join(", ", Object.FindObjectsByType<Button>().Select(one => one.name)));
		else
			button.onClick.Invoke();
	}

	static async Task Shoot(string name)
	{
		ScreenCapture.CaptureScreenshot($"Temp/character-{name}.png");
		await Wait(.4f);
	}
}
