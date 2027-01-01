using System.Collections.Generic;
using PocketPlanet.Planet;
using UnityEngine;

namespace Military
{
	/// <summary>Something fired at a monster. It bursts where it ends and only hurts a monster that is still there.</summary>
	internal sealed class Shell : MonoBehaviour
	{
		const float PuffSeconds = .45f;
		static readonly Color32 Smoke = new(236, 238, 232, 255);

		readonly List<(Vector2 Place, float Time)> trail = new();
		EffectMesh drawing;
		ShellModel model;
		Target target;
		float damage;
		int order;
		Vector2 place;
		Vector2 aim;

		internal static void Fire(ShellModel model, Vector2 from, Target target, float damage, int order)
		{
			var shell = new GameObject(model.Name).AddComponent<Shell>();
			shell.model = model;
			shell.target = target;
			shell.damage = damage;
			shell.order = order;
			shell.place = from;
			shell.aim = target.Place;
			shell.drawing = EffectMesh.Create(shell.transform, model.Name, order);
			shell.Draw();
			if (model.Sound is { } sound)
				AudioManager.Active?.At(sound, from, model.Loudness, .05f, model.Pitch);
		}

		void Update()
		{
			if (target.Monster != null)
				aim = target.Place;
			if (model.Smokes)
				trail.Add((place, Time.time));
			trail.RemoveAll(puff => Time.time - puff.Time > PuffSeconds);
			place = Vector2.MoveTowards(place, aim, model.Speed * Time.deltaTime);
			if (place == aim)
				Burst();
			else
				Draw();
		}

		void Burst()
		{
			if (Threats.IsInSight(target.Monster))
				ArmyRules.Hurt(target.Monster, damage);
			if (model.Blast > 0f)
				Blast.At(place, model.Blast, order);
			Destroy(gameObject);
		}

		void Draw()
		{
			foreach (var puff in trail)
			{
				float age = (Time.time - puff.Time) / PuffSeconds;
				var colour = Smoke;
				colour.a = (byte)(200 * (1f - age));
				float size = model.Width * (1f + age);
				drawing.Block(puff.Place, size, size, colour);
			}
			var ahead = (aim - place).normalized;
			var nose = ahead * (model.Length / 2f);
			var side = Vector2.Perpendicular(ahead) * (model.Width / 2f);
			drawing.Quad(place - nose - side, place + nose - side, place + nose + side, place - nose + side, model.Colour);
			drawing.Present();
		}
	}
}
