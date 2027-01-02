using Citizens;
using UnityEngine;
using UnityEngine.UI;

/// <summary>A screen of its own in which the player changes how a resident looks and what they are called. The city waits meanwhile.</summary>
public sealed class CharacterEditor : MonoBehaviour
{
	const int AboveInterior = 210;
	static CharacterEditor current;

	Citizen_Civilian resident;
	Citizen person;
	CitizenStyle style;
	WealthOutfit wealth;
	WorkUniform uniform;
	bool wasInUniform;
	LooksSnapshot before;
	CharacterEditorView view;
	CityHudVisibility hud;
	float pace;
	bool wasTyping;
	Rect safeArea;

	public static bool IsOpen => current != null;

	/// <summary>The resident to edit for somebody in the street: themselves, or whom a crew member is out as. Nobody for characters that are one picture.</summary>
	internal static Citizen_Civilian Editable(CitizenBehaviour citizen)
	{
		var resident = citizen as Citizen_Civilian;
		if (resident == null && citizen.TryGetComponent<CitizenStyle>(out var style))
			resident = style.StandsInFor as Citizen_Civilian;
		return resident == null || CitizenManager.instance.spawnedBonusCitizens.Contains(resident.gameObject) ? null : resident;
	}

	internal static bool Open(Citizen_Civilian resident)
	{
		if (CityInterior.IsOpen && !HouseInterior.AcceptsClick || Editable(resident) == null)
			return false;
		var canvas = OverlayFactory.CreateOverlay(null, "Character editor", AboveInterior);
		canvas.GetComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
		current = canvas.gameObject.AddComponent<CharacterEditor>();
		current.Build(resident);
		return true;
	}

	void Build(Citizen_Civilian target)
	{
		resident = target;
		person = target.GetComponent<Citizen>();
		style = CitizenStyle.Of(person);
		wealth = target.GetComponent<WealthOutfit>();
		uniform = target.GetComponent<WorkUniform>();
		wasInUniform = uniform != null && uniform.LayAside();
		before = new LooksSnapshot(person);
		pace = Time.timeScale;
		Time.timeScale = 0f;
		GameHandler.Instance.CameraController?.CancelMotion();
		hud = new CityHudVisibility(GetComponent<Canvas>());
		hud.Fade(1);
		view = new CharacterEditorView(transform, person, new CharacterWardrobe(person), Changed, Rename, Undo, Close, DressLikeHome);
		view.Layout(safeArea = Screen.safeArea);
		Changed();
	}

	void Changed()
	{
		if (wealth != null)
			wealth.Refresh();
		view.Refresh();
	}

	void Rename(string name)
	{
		style.Rename(name);
		view.Refresh();
	}

	void Undo()
	{
		before.Return();
		Changed();
	}

	void DressLikeHome()
	{
		style.HasChosenClothes = false;
		Changed();
	}

	void Update()
	{
		// Escape leaves the name first, and has already done so when this runs.
		bool isTyping = view.IsTyping || wasTyping;
		wasTyping = view.IsTyping;
		if (resident == null || GameHandler.Instance == null || !isTyping && CancelInput.TryUse())
		{
			Close();
			return;
		}
		if (Screen.safeArea != safeArea)
			view.Layout(safeArea = Screen.safeArea);
		view.Animate();
	}

	void Close()
	{
		if (resident != null)
		{
			view.CommitName();
			DressAgain();
		}
		Destroy(gameObject);
	}

	void DressAgain()
	{
		if (wasInUniform)
			uniform.PutBackOn();
		wasInUniform = false;
		foreach (var other in WorldObjects.People)
			if (other != null && other.TryGetComponent<CitizenStyle>(out var look) && look.StandsInFor == resident)
				DressStandIn(other);
	}

	void DressStandIn(CitizenBehaviour crew)
	{
		bool worn = crew.TryGetComponent<WorkUniform>(out var clothes) && clothes.LayAside();
		CitizenLooks.Copy(resident, crew);
		if (worn)
			clothes.PutBackOn();
	}

	void OnDestroy()
	{
		if (wasInUniform && uniform != null)
			uniform.PutBackOn();
		Time.timeScale = pace;
		hud?.Restore();
		if (current == this)
			current = null;
	}
}
