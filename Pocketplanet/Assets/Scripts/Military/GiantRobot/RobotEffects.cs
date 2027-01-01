using PocketPlanet.Planet;
using UnityEngine;

namespace Military
{
	/// <summary>Its flames, the trail of its sword, its beam and its smoke, all drawn as blocks.</summary>
	internal sealed class RobotEffects
	{
		const float Flicker = 30f;
		const int TrailLength = 7;
		static readonly Vector2[] Nozzles = { new(-.42f, .76f), new(.42f, .76f) };
		static readonly Vector2[] Soles = { new(-.2f, .02f), new(.2f, .02f) };
		static readonly Color32 Hot = new(226, 255, 250, 255);
		static readonly Color32 Cool = new(72, 196, 226, 255);
		static readonly Color32 Smoke = new(74, 80, 96, 200);

		readonly EffectMesh behind;
		readonly EffectMesh inFront;
		readonly Transform robot;
		readonly RobotRig rig;
		readonly (Vector3 Root, Vector3 Tip)[] trail = new (Vector3, Vector3)[TrailLength];
		int trailed;

		internal RobotEffects(Transform robot, RobotRig rig)
		{
			this.robot = robot;
			this.rig = rig;
			behind = EffectMesh.Create(robot, "Flames", -1);
			inFront = EffectMesh.Create(robot, "Light", RobotRig.EffectsOrder);
		}

		internal void Burn(float power, float heading)
		{
			if (power <= 0f)
				return;
			var away = new Vector2(-heading * .8f, -1f).normalized;
			float length = power * (.34f + .07f * Mathf.Sin(Time.time * Flicker));
			foreach (var nozzle in Nozzles)
				Flame(nozzle, away, length, .13f);
			foreach (var sole in Soles)
				Flame(sole, Vector2.down, length * .6f, .1f);
		}

		internal void Swing(bool isSwinging)
		{
			if (!isSwinging)
			{
				trailed = 0;
				return;
			}
			for (int i = Mathf.Min(trailed, TrailLength - 1); i > 0; i--)
				trail[i] = trail[i - 1];
			trail[0] = (rig.BladeRoot, rig.BladeEnd);
			trailed = Mathf.Min(trailed + 1, TrailLength);
			for (int i = 1; i < trailed; i++)
			{
				var colour = (Color)Cool;
				colour.a = .5f * (1f - i / (float)TrailLength);
				inFront.Quad(Local(Middle(trail[i - 1])), Local(trail[i - 1].Tip), Local(trail[i].Tip), Local(Middle(trail[i])), colour);
			}
		}

		internal void Beam(Vector3 goal, float power)
		{
			if (power <= 0f)
				return;
			var from = Local(rig.Heart);
			var to = Local(goal);
			float width = power * (.15f + .02f * Mathf.Sin(Time.time * Flicker));
			Ray(from, to, width * 1.7f, Cool);
			Ray(from, to, width, Hot);
			inFront.Block(to, width * 3f, width * 3f, Cool);
			inFront.Block(to, width * 1.8f, width * 1.8f, Hot);
		}

		internal void Smoulder()
		{
			for (int i = 0; i < 5; i++)
			{
				float age = Mathf.Repeat(Time.time * .45f + i * .2f, 1f);
				var colour = (Color)Smoke;
				colour.a *= 1f - age;
				float size = .08f + .16f * age;
				inFront.Block(new Vector2(.16f * Mathf.Sin(i * 2.4f + age * 2f), .9f + age * .9f), size, size, colour);
			}
		}

		internal void Present()
		{
			behind.Present();
			inFront.Present();
		}

		void Flame(Vector2 root, Vector2 away, float length, float width)
		{
			Spike(root, away, length, width, Cool);
			Spike(root, away, length * .55f, width * .5f, Hot);
		}

		void Spike(Vector2 root, Vector2 away, float length, float width, Color32 colour)
		{
			var side = Vector2.Perpendicular(away) * (width / 2f);
			behind.Quad(root - side, root + side, root + away * length + side * .3f, root + away * length - side * .3f, colour);
		}

		void Ray(Vector2 from, Vector2 to, float width, Color32 colour)
		{
			var side = Vector2.Perpendicular((to - from).normalized) * (width / 2f);
			inFront.Quad(from - side, from + side, to + side, to - side, colour);
		}

		static Vector3 Middle((Vector3 Root, Vector3 Tip) blade) => Vector3.Lerp(blade.Root, blade.Tip, .35f);
		Vector2 Local(Vector3 place) => robot.InverseTransformPoint(place);
	}
}
