using Buildings;
using UnityEngine;
using UnityEngine.UI;

// Covers a room with a scaffold and a barrier that fills up. The tarp is green for an upgrade and blue in a new building.
[RequireComponent(typeof(CanvasRenderer))]
internal sealed class RoomSite : MaskableGraphic
{
	const float Block = 5;
	const int BarrierHeight = 9;
	const int StripeWidth = 6;

	static readonly Color32 Ink = new(39, 49, 74, 255);
	static readonly Color32[] UpgradeTarp =
	{
		new(24, 50, 52, 255), new(27, 82, 66, 255), new(45, 122, 84, 255), new(67, 160, 104, 255), new(112, 198, 134, 255),
		new(255, 245, 219, 255)
	};
	static readonly Color32[] NewTarp =
	{
		new(22, 34, 72, 255), new(27, 54, 122, 255), new(39, 84, 178, 255), new(60, 118, 214, 255), new(118, 170, 240, 255),
		new(255, 245, 219, 255)
	};
	static readonly Color32 Pole = new(255, 200, 64, 255);
	static readonly Color32 PoleLight = new(255, 232, 140, 255);
	static readonly Color32 PoleShade = new(214, 142, 48, 255);
	static readonly Color32 Plank = new(246, 210, 146, 255);
	static readonly Color32 PlankLight = new(255, 238, 196, 255);
	static readonly Color32 Red = new(236, 87, 81, 255);
	static readonly Color32 RedShade = new(178, 48, 66, 255);
	static readonly Color32 Cream = new(255, 245, 219, 255);
	static readonly Color32 CreamShade = new(232, 186, 134, 255);
	static readonly Color32 Empty = new(53, 70, 104, 255);

	int columns;
	int rows;
	int filled = -1;
	int drawn = -1;
	ScaffoldPlan plan;
	Color32[] tarp;
	CoverStages stages;

	public static RoomSite Create(RectTransform picture, bool isNew)
	{
		var rect = OverlayFactory.CreateRect(picture, "Room site");
		rect.sizeDelta = picture.rect.size;
		var site = rect.gameObject.AddComponent<RoomSite>();
		site.raycastTarget = false;
		site.columns = Mathf.FloorToInt(picture.rect.width / Block);
		site.rows = Mathf.FloorToInt(picture.rect.height / Block);
		site.plan = new ScaffoldPlan(2, 2);
		site.tarp = isNew ? NewTarp : UpgradeTarp;
		site.enabled = false;
		return site;
	}

	public void Show(bool underConstruction, float worked, float progress)
	{
		if (!underConstruction)
		{
			stages?.ComeDown();
			return;
		}
		if (stages == null || stages.IsComingDown)
			stages = new CoverStages(plan.LastStage);
		enabled = true;
		stages.CatchUp(worked);
		Redraw(Mathf.FloorToInt(progress * (columns - 2)));
	}

	void Update()
	{
		if (!stages.IsComingDown)
			return;
		stages.Advance(Time.deltaTime);
		if (stages.IsGone)
			enabled = false;
		else
			Redraw(columns - 2);
	}

	void Redraw(int barrier)
	{
		if (filled == barrier && drawn == stages.Current)
			return;
		filled = barrier;
		drawn = stages.Current;
		SetVerticesDirty();
	}

	protected override void OnPopulateMesh(VertexHelper mesh)
	{
		mesh.Clear();
		for (int storey = 0; storey < plan.Storeys; storey++)
			if (Hung(storey, out var sheet))
				Fill(mesh, sheet.xMin, sheet.yMin, sheet.width, sheet.height, tarp[0]);
		for (int pole = 0; pole <= plan.Bays; pole++)
			Upright(mesh, PoleAt(pole), PoleHeight(pole));
		for (int storey = 0; storey < plan.Storeys; storey++)
			if (Hung(storey, out var sheet))
				Hang(mesh, sheet, storey);
		Barrier(mesh);
	}

	int PoleAt(int pole) => (columns - 4) * pole / plan.Bays;

	int DeckAt(int storey) => BarrierHeight + (rows - 3 - BarrierHeight) * (storey + 1) / plan.Storeys;

	int PoleHeight(int pole)
	{
		int storeys = plan.StoreysAt(pole, drawn);
		int reached = storeys == 0 ? BarrierHeight : DeckAt(storeys - 1);
		return storeys == plan.Storeys ? rows : Mathf.Min(rows, reached + ScaffoldPlan.StubOf(pole, drawn));
	}

	bool Hung(int storey, out RectInt sheet)
	{
		var (from, to) = plan.Hung(storey, drawn);
		int floor = storey == 0 ? BarrierHeight : DeckAt(storey - 1);
		sheet = new RectInt(PoleAt(from), floor, PoleAt(to) + 4 - PoleAt(from), DeckAt(storey) - floor);
		return from < to;
	}

	void Hang(VertexHelper mesh, RectInt sheet, int seed)
	{
		TarpPattern.Paint(sheet.width - 7, sheet.height - 3, seed, (x, y, height, tone) =>
			Fill(mesh, sheet.xMin + x + 4, sheet.yMin + y + 2, 1, height, tarp[(int)tone]));
		Fill(mesh, sheet.xMin, sheet.yMax - 1, sheet.width, 4, Ink);
		Fill(mesh, sheet.xMin, sheet.yMax, sheet.width, 2, Plank);
		Fill(mesh, sheet.xMin, sheet.yMax + 1, sheet.width, 1, PlankLight);
	}

	void Upright(VertexHelper mesh, int x, int height)
	{
		Fill(mesh, x, 0, 4, height, Ink);
		Fill(mesh, x + 1, 0, 1, height, PoleLight);
		Fill(mesh, x + 2, 0, 1, height, Pole);
		for (int joint = BarrierHeight + 6; joint < height - 3; joint += 13)
			Fill(mesh, x + 1, joint, 2, 1, PoleShade);
	}

	void Barrier(VertexHelper mesh)
	{
		Fill(mesh, 0, 0, columns, BarrierHeight, Ink);
		Fill(mesh, 1, 1, columns - 2, BarrierHeight - 2, Empty);
		for (int x = 0; x < filled; x++)
		{
			bool red = x / StripeWidth % 2 == 0;
			Fill(mesh, x + 1, 1, 1, BarrierHeight - 2, red ? Red : Cream);
			Fill(mesh, x + 1, 1, 1, 2, red ? RedShade : CreamShade);
		}
	}

	void Fill(VertexHelper mesh, int x, int y, int width, int height, Color32 tone)
	{
		var min = rectTransform.rect.min + new Vector2(x, y) * Block;
		var max = min + new Vector2(width, height) * Block;
		int first = mesh.currentVertCount;
		mesh.AddVert(min, tone, Vector4.zero);
		mesh.AddVert(new Vector3(min.x, max.y), tone, Vector4.zero);
		mesh.AddVert(max, tone, Vector4.zero);
		mesh.AddVert(new Vector3(max.x, min.y), tone, Vector4.zero);
		mesh.AddTriangle(first, first + 1, first + 2);
		mesh.AddTriangle(first, first + 2, first + 3);
	}
}
