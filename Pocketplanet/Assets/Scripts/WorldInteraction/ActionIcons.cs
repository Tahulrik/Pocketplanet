using UnityEngine;

static class ActionIcons
{
	static readonly Color Ink = new Color32(25, 36, 66, 255);
	static readonly Color Mint = new Color32(105, 220, 145, 255);
	static readonly Color Coral = new Color32(255, 117, 99, 255);
	static Sprite upgrade;
	static Sprite demolish;
	static Sprite follow;
	static Sprite info;
	static Sprite inside;
	static Sprite repair;
	static Sprite move;
	static Sprite edit;
	static Sprite job;
	static Sprite home;

	public static Sprite Inside => inside != null ? inside : inside = UiShapes.Create(Door);

	static Color Door(Vector2 point)
	{
		float x = Mathf.Abs(point.x);
		if (x > 0.72f || Mathf.Abs(point.y) > 0.95f)
			return Color.clear;
		if (x > 0.57f || Mathf.Abs(point.y) > 0.8f || (point - new Vector2(.31f, -.12f)).magnitude < .12f)
			return Ink;
		return point.y > .14f && point.y < .65f && x < .4f ? new Color32(255, 220, 100, 255) : Mint;
	}

	public static Sprite Upgrade => upgrade != null ? upgrade : upgrade = UiShapes.Create(Chevrons);
	public static Sprite Demolish => demolish != null ? demolish : demolish = UiShapes.Create(Bin);
	public static Sprite Follow => follow != null ? follow : follow = UiShapes.Create(Target);
	public static Sprite Info => info != null ? info : info = UiShapes.Create(Information);

	public static Sprite Repair => repair != null ? repair : repair = UiShapes.Create(Hammer);

	public static Sprite Move => move != null ? move : move = UiShapes.Create(Arrows);

	public static Sprite Job => job != null ? job : job = UiShapes.Create(Briefcase);

	public static Sprite Home => home != null ? home : home = UiShapes.Create(House);

	static Color House(Vector2 point)
	{
		float x = Mathf.Abs(point.x);
		float roof = .92f - point.y - x * .9f;
		if (point.y > 0f)
			return roof < 0f || x > .95f ? Color.clear : roof < .2f || point.y < .13f ? Ink : Coral;
		if (x > .7f || point.y < -.85f)
			return Color.clear;
		if (x > .56f || point.y < -.71f || x < .24f && point.y < -.1f && (x > .12f || point.y > -.22f))
			return Ink;
		return x < .13f && point.y < -.2f ? new Color32(255, 220, 100, 255) : Mint;
	}

	static Color Briefcase(Vector2 point)
	{
		float x = Mathf.Abs(point.x);
		float y = point.y;
		if (y > .45f && y < .85f && x < .42f)
			return x > .24f || y > .67f ? Ink : Color.clear;
		if (x > .92f || y > .45f || y < -.75f)
			return Color.clear;
		if (x > .77f || y > .3f || y < -.6f || y > -.17f && y < -.05f)
			return Ink;
		return x < .16f && y > -.3f && y < .08f ? new Color32(255, 220, 100, 255) : Mint;
	}

	// Two arrowheads that point away from each other, joined by a bar.
	static Color Arrows(Vector2 point)
	{
		float x = Mathf.Abs(point.x);
		float y = Mathf.Abs(point.y);
		float head = Mathf.Min((.95f - x - y) * .7f, x - .35f);
		float bar = x < .5f ? .2f - y : -1f;
		float inside = Mathf.Max(head, bar);
		return inside < 0f ? Color.clear : inside < .09f ? Ink : Mint;
	}

	public static Sprite Edit => edit != null ? edit : edit = UiShapes.Create(Pencil);

	// A pencil that leans to the right, with its tip in the lower left corner.
	static Color Pencil(Vector2 point)
	{
		float along = (point.x + point.y) * .707f;
		float across = Mathf.Abs(point.x - point.y) * .707f;
		float width = Mathf.Min(.3f, along + 1.1f);
		float inside = Mathf.Min(width - across, 1f - along);
		if (inside < 0f)
			return Color.clear;
		if (inside < .11f || along < -.88f || Mathf.Abs(along - .55f) < .055f)
			return Ink;
		return along > .55f ? Coral : along < -.72f ? new Color32(255, 220, 170, 255) : Mint;
	}

	static Color Hammer(Vector2 point)
	{
		float x = Mathf.Abs(point.x);
		if (point.y > .15f && point.y < .85f && x < .85f)
			return point.y > .3f && point.y < .7f && x < .7f ? Mint : Ink;
		if (x > .24f || point.y < -.95f || point.y > .15f)
			return Color.clear;
		return x < .1f && point.y > -.8f ? new Color32(255, 220, 100, 255) : Ink;
	}

	static Color Target(Vector2 point)
	{
		float radius = point.magnitude;
		float distance = Mathf.Min(Mathf.Abs(point.x), Mathf.Abs(point.y));
		if (radius < 0.3f || (distance < 0.075f && radius > 0.46f && radius < 0.98f))
			return Ink;
		if (radius < 0.64f)
			return Mint;
		return radius < 0.78f ? Ink : Color.clear;
	}

	static Color Information(Vector2 point)
	{
		float radius = point.magnitude;
		if (radius > 0.89f)
			return Color.clear;
		if (radius > 0.76f || (point - Vector2.up * 0.39f).magnitude < 0.13f)
			return Ink;
		if (Mathf.Abs(point.x) < 0.11f && point.y < 0.12f && point.y > -0.5f)
			return Ink;
		return new Color32(112, 200, 255, 255);
	}

	static Color Chevrons(Vector2 point)
	{
		float x = Mathf.Abs(point.x);
		float y = point.y + x * 0.83f;
		float distance = Mathf.Min(Mathf.Abs(y - 0.68f), Mathf.Abs(y + 0.12f));
		if (x > 0.87f || distance > 0.33f)
			return Color.clear;
		return x > 0.75f || distance > 0.17f ? Ink : Mint;
	}

	static Color Bin(Vector2 point)
	{
		float x = Mathf.Abs(point.x);
		float y = point.y;
		if (x < 0.31f && y > 0.56f && y < 0.94f)
			return Ink;
		if (x < 0.85f && y > 0.28f && y < 0.69f)
			return x < 0.73f && y > 0.4f && y < 0.57f ? Coral : Ink;
		float width = 0.67f + y * 0.09f;
		if (x > width || y < -0.91f || y > 0.3f)
			return Color.clear;
		if (y < -0.78f || x > width - 0.12f || (y > -0.6f && y < 0.1f && Mathf.Abs(x - 0.2f) < 0.06f))
			return Ink;
		return Coral;
	}
}
