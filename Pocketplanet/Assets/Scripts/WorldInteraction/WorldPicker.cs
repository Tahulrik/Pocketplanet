using System.Collections.Generic;
using Buildings;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.U2D;
using SortingGroup = UnityEngine.Rendering.SortingGroup;

public static class WorldPicker
{
	// Drawn in front of people, but people are the smaller target.
	const int VehiclePriority = 200;
	// It is drawn in front of everything on the ground, and covers a lot of it.
	const int RobotPriority = 100;

	// Below everything that stands in a layer.
	const int NearMiss = -100;

	public static GameObject Pick(Vector2 worldPoint, float margin)
	{
		GameObject best = null;
		int priority = int.MinValue;
		float distance = float.PositiveInfinity;
		foreach (var sprite in Object.FindObjectsByType<SpriteRenderer>())
		{
			if (!IsVisible(sprite))
				continue;
			if (!Covers(sprite, worldPoint, margin))
				continue;
			var target = Owner(sprite);
			if (target == null || !RowDepthStyle.IsInteractiveObject(target) || !IsPickable(target))
				continue;
			if (target.TryGetComponent<IShapedTarget>(out var shape) && !shape.Covers(worldPoint, margin))
				continue;
			int rank = Priority(target, sprite);
			// A building beside the finger must not win over the one under it.
			if (margin > 0f && StandsOnPlot(target) && !Covers(sprite, worldPoint, 0f))
				rank += NearMiss;
			float delta = ((Vector2)sprite.bounds.center - worldPoint).sqrMagnitude;
			if (rank < priority || (rank == priority && delta >= distance))
				continue;
			best = target;
			priority = rank;
			distance = delta;
		}
		return best;
	}

	// Measured along the sprite itself, because the upright box around a long tilted sprite is mostly empty.
	internal static bool Covers(SpriteRenderer sprite, Vector2 worldPoint, float margin)
	{
		var bounds = sprite.localBounds;
		Vector2 scale = sprite.transform.lossyScale;
		Vector2 offset = sprite.transform.InverseTransformPoint(worldPoint.x, worldPoint.y, sprite.transform.position.z) - bounds.center;
		return Mathf.Abs(offset.x * scale.x) <= Mathf.Abs(bounds.extents.x * scale.x) + margin
			&& Mathf.Abs(offset.y * scale.y) <= Mathf.Abs(bounds.extents.y * scale.y) + margin;
	}

	static GameObject Owner(SpriteRenderer sprite)
	{
		for (var node = sprite.transform; node != null; node = node.parent)
		{
			if (node.TryGetComponent<CloudFormation>(out _))
				return null;
			if (node.TryGetComponent<VesselTarget>(out var vessel))
				return vessel.Available ? vessel.Journey.gameObject : null;
			if (node.TryGetComponent<CitizenBehaviour>(out _) || node.TryGetComponent<Building>(out _)
				|| node.TryGetComponent<MoveStand>(out _) || ActorActionProvider.IsActor(node.gameObject))
				return node.gameObject;
		}
		return VehicleSprites.Contains(sprite.sprite) ? sprite.gameObject : null;
	}

	static bool StandsOnPlot(GameObject target) => target.TryGetComponent<PlanetOccupant>(out _);

	static int Priority(GameObject target, SpriteRenderer sprite)
	{
		// Shares its order with scaffolding, but is the smaller target.
		if (target.TryGetComponent<PlanetOccupant>(out var occupant) && occupant.OverlapsInFront)
			return RowDepth.AcrossLayers;
		if (target.TryGetComponent<CitizenBehaviour>(out _))
			return 1000;
		if (target.TryGetComponent<Vehicle>(out _))
			return VehiclePriority;
		if (target.TryGetComponent<Military.GiantRobot>(out _))
			return RobotPriority;
		return target.TryGetComponent<SortingGroup>(out var group) ? group.sortingOrder : sprite.sortingOrder;
	}

	internal static bool HiddenWithRoad(GameObject target) =>
		!RoadLayer.Visible && (target.TryGetComponent<RoadLayer>(out _)
			|| target.TryGetComponent<CitizenBehaviour>(out var person) && person.HiddenOnBridge);

	public static bool IsPickable(GameObject target)
	{
		if (target == null || !target.activeInHierarchy || HiddenWithRoad(target))
			return false;
		if (target.TryGetComponent<VesselTarget>(out var vessel))
			return vessel.Available;
		if (target.TryGetComponent<Building>(out _) || target.TryGetComponent<Building_ConstructionSite>(out _)
			|| target.TryGetComponent<MoveStand>(out _))
			return !target.TryGetComponent<PlanetOccupant>(out var occupant) || occupant.IsReserved;
		if (target.TryGetComponent<BlockZillaBehaviour>(out var creature))
			return !creature.isDespawning && creature.Health > 0;
		if (target.TryGetComponent<MeteorImpact>(out _) || target.TryGetComponent<MissileBehaviour>(out _))
			return target.TryGetComponent<SpriteRenderer>(out var sprite) && IsVisible(sprite);
		return true;
	}

	public static bool IsVisible(SpriteRenderer sprite) =>
		sprite != null && sprite.enabled && !sprite.forceRenderingOff && sprite.gameObject.activeInHierarchy && sprite.sprite != null && sprite.color.a > 0f;

	public static Bounds VisibleBounds(GameObject target)
	{
		using var lease = ListPool<SpriteRenderer>.Get(out var sprites);
		return CollectVisibleSprites(target, sprites);
	}

	public static Bounds CollectVisibleSprites(GameObject target, List<SpriteRenderer> sprites)
	{
		if (target.TryGetComponent<RouteMiniature>(out var journey))
			target = journey.VisibleModel;
		target.GetComponentsInChildren(sprites);
		var foundation = target.transform.Find(BuildingFoundation.ChildName);
		Bounds bounds = new Bounds(target.transform.position, Vector3.zero);
		bool found = false;
		for (int i = sprites.Count - 1; i >= 0; i--)
		{
			var sprite = sprites[i];
			if (!IsVisible(sprite) || sprite.transform == foundation)
			{
				sprites.RemoveAt(i);
				continue;
			}
			if (found)
				bounds.Encapsulate(sprite.bounds);
			else
				bounds = sprite.bounds;
			found = true;
		}
		return bounds;
	}

	public static (float radius, float height) MeasureFrom(GameObject target, Vector2 anchor, Vector2 up)
	{
		using var lease = ListPool<SpriteRenderer>.Get(out var sprites);
		CollectVisibleSprites(target, sprites);
		float radius = 0f;
		float height = 0f;
		foreach (var renderer in sprites)
		{
			var bounds = DrawnBounds(renderer);
			for (int i = 0; i < 4; i++)
			{
				float x = (i & 1) == 0 ? bounds.min.x : bounds.max.x;
				float y = (i & 2) == 0 ? bounds.min.y : bounds.max.y;
				var offset = (Vector2)renderer.transform.TransformPoint(x, y, 0f) - anchor;
				radius = Mathf.Max(radius, offset.magnitude);
				height = Mathf.Max(height, Vector2.Dot(offset, up));
			}
		}
		return (radius, height);
	}

	static Bounds DrawnBounds(SpriteRenderer renderer)
	{
		if (renderer.drawMode != SpriteDrawMode.Simple)
			return renderer.localBounds;
		// Sprite sheets can include transparent margins much larger than the vehicle itself.
		var vertices = renderer.sprite.GetVertexAttribute<Vector3>(UnityEngine.Rendering.VertexAttribute.Position);
		if (vertices.Length == 0)
			return renderer.localBounds;
		var bounds = new Bounds(vertices[0], Vector3.zero);
		for (int i = 1; i < vertices.Length; i++)
			bounds.Encapsulate(vertices[i]);
		Vector3 center = bounds.center;
		if (renderer.flipX)
			center.x = -center.x;
		if (renderer.flipY)
			center.y = -center.y;
		bounds.center = center;
		return bounds;
	}
}
