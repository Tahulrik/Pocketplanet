using UnityEngine;

namespace Military
{
	/// <summary>What is fired: how it looks and sounds, and how big its explosion is.</summary>
	internal sealed class ShellModel
	{
		internal static readonly ShellModel Bullet = new()
		{
			Name = "Bullet", Speed = 11f, Length = .09f, Width = .014f, Colour = new Color32(255, 226, 120, 255),
			Sound = Cue.Strike, Loudness = .1f, Pitch = 1.9f
		};

		internal static readonly ShellModel Cannon = new()
		{
			Name = "Tank shell", Speed = 7f, Length = .09f, Width = .05f, Colour = new Color32(62, 58, 60, 255),
			Smokes = true, Blast = .34f, Sound = Cue.Impact, Loudness = .28f, Pitch = 1.5f
		};

		internal static readonly ShellModel Missile = new()
		{
			Name = "Jet missile", Speed = 6.5f, Length = .15f, Width = .04f, Colour = new Color32(222, 74, 62, 255),
			Smokes = true, Blast = .42f, Sound = Cue.Launch, Loudness = .2f, Pitch = 1.6f
		};

		internal string Name { get; private set; }
		internal float Speed { get; private set; }
		internal float Length { get; private set; }
		internal float Width { get; private set; }
		internal Color32 Colour { get; private set; }
		internal bool Smokes { get; private set; }
		internal float Blast { get; private set; }
		internal Cue? Sound { get; private set; }
		internal float Loudness { get; private set; }
		internal float Pitch { get; private set; }
	}
}
