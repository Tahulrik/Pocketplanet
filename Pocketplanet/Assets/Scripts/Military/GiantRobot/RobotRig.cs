using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Military
{
	/// <summary>Its parts on their joints. The left half is the right half mirrored.</summary>
	internal sealed class RobotRig
	{
		internal const int EffectsOrder = 20;
		const string Art = "GiantRobot/";
		static readonly Vector2 Hip = new(.2f, .4f);
		static readonly Vector2 Knee = new(.2f, .2f);
		static readonly Vector2 Shoulder = new(.45f, .8f);
		static readonly Vector2 Elbow = new(.5f, .6f);
		static readonly Vector2 Neck = new(0f, .9f);
		static readonly Vector2 Waist = new(0f, .45f);
		static readonly Vector2 Hand = new(.5f, .25f);
		static readonly Vector2 ShieldGrip = new(.5f, .45f);
		static readonly Vector2 BladeTip = new(0f, -.75f);
		static readonly Vector2 Chest = new(0f, .25f);

		readonly List<SpriteRenderer> parts = new();
		readonly SortingGroup group;
		readonly Transform body;
		readonly Limb leftLeg;
		readonly Limb rightLeg;
		readonly Limb shieldArm;
		readonly Limb bladeArm;
		readonly Transform torso;
		readonly Transform blade;
		readonly SpriteRenderer visor;
		readonly SpriteRenderer core;
		readonly SpriteRenderer[] arms;
		Color tint = Color.white;
		float glow;

		readonly struct Limb
		{
			readonly Transform upper;
			readonly Transform lower;

			internal Limb(Transform upper, Transform lower)
			{
				this.upper = upper;
				this.lower = lower;
			}

			internal void Turn(float atTop, float below)
			{
				upper.localRotation = Quaternion.Euler(0f, 0f, atTop);
				lower.localRotation = Quaternion.Euler(0f, 0f, below);
			}
		}

		internal RobotRig(GameObject robot)
		{
			group = robot.AddComponent<SortingGroup>();
			body = Node(robot.transform, "Body", Vector2.zero);
			var left = Node(body, "Left", Vector2.zero);
			left.localScale = new Vector3(-1f, 1f, 1f);
			leftLeg = Leg(left);
			rightLeg = Leg(body);
			torso = Part(body, "Torso", Waist, Vector2.zero, 3).transform;
			Part(torso, "Pack", Waist, Waist, 0);
			core = Part(torso, "Core", Waist, Waist, 4);
			var head = Part(torso, "Head", Neck, Waist, 5).transform;
			visor = Part(head, "Visor", Neck, Neck, 6);
			var leftTorso = Node(torso, "Left", Vector2.zero);
			leftTorso.localScale = left.localScale;
			shieldArm = Arm(leftTorso, 7, out var leftHand);
			var shield = Part(leftHand, "Shield", ShieldGrip, Elbow, 9);
			bladeArm = Arm(torso, 12, out var rightHand);
			var sword = Part(rightHand, "Blade", Hand, Elbow, 11);
			blade = sword.transform;
			arms = new[] { shield, sword };
			Glow = 0f;
		}

		internal Vector3 BladeRoot => blade.position;
		internal Vector3 BladeEnd => blade.TransformPoint(BladeTip);
		internal Vector3 Heart => torso.TransformPoint(Chest);

		internal int Order { set => group.sortingOrder = value; }

		internal Color Tint
		{
			set
			{
				if (tint == value)
					return;
				tint = value;
				foreach (var part in parts)
					part.color = value;
				ShowGlow();
			}
		}

		/// <summary>The light in its eyes and its chest, from 0 to 1.</summary>
		internal float Glow
		{
			get => glow;
			set
			{
				glow = value;
				ShowGlow();
			}
		}

		internal bool IsArmed
		{
			set
			{
				foreach (var arm in arms)
					arm.enabled = value;
			}
		}

		internal void Take(RobotPose pose)
		{
			leftLeg.Turn(pose.Thigh, pose.Shin);
			rightLeg.Turn(pose.Thigh, pose.Shin);
			torso.localRotation = Quaternion.Euler(0f, 0f, pose.Lean);
			shieldArm.Turn(pose.ShieldArm, pose.ShieldElbow);
			bladeArm.Turn(pose.BladeArm, pose.BladeElbow);
			body.localPosition = new Vector3(pose.Lunge, -Crouch(pose));
		}

		// Bent knees bring the body down, so the feet stay on the ground.
		static float Crouch(RobotPose pose) =>
			(Hip.y - Knee.y) * (1f - Mathf.Cos(pose.Thigh * Mathf.Deg2Rad)) + Knee.y * (1f - Mathf.Cos((pose.Thigh + pose.Shin) * Mathf.Deg2Rad));

		void ShowGlow()
		{
			var light = tint;
			light.a = glow;
			visor.color = light;
			core.color = light;
		}

		Limb Leg(Transform side)
		{
			var thigh = Part(side, "Thigh", Hip, Vector2.zero, 1).transform;
			return new Limb(thigh, Part(thigh, "Shin", Knee, Hip, 2).transform);
		}

		Limb Arm(Transform side, int order, out Transform forearm)
		{
			var upper = Part(side, "UpperArm", Shoulder, Waist, order + 3).transform;
			forearm = Part(upper, "Forearm", Elbow, Shoulder, order).transform;
			return new Limb(upper, forearm);
		}

		SpriteRenderer Part(Transform parent, string name, Vector2 joint, Vector2 parentJoint, int order)
		{
			var picture = Node(parent, name, joint - parentJoint).gameObject.AddComponent<SpriteRenderer>();
			picture.sprite = Resources.Load<Sprite>(Art + name);
			picture.sortingOrder = order;
			parts.Add(picture);
			return picture;
		}

		static Transform Node(Transform parent, string name, Vector2 place)
		{
			var node = new GameObject(name).transform;
			node.SetParent(parent, false);
			node.localPosition = place;
			return node;
		}
	}
}
