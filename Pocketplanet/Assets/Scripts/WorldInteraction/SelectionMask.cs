using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

sealed class SelectionMask : IDisposable
{
	static readonly int ToMask = Shader.PropertyToID("_ToMask");
	readonly CommandBuffer commands = new CommandBuffer { name = "Selection silhouette" };
	readonly Material material = new Material(Resources.Load<Shader>("SelectionMask"));

	public RenderTexture Texture { get; } = new RenderTexture(256, 256, 0, RenderTextureFormat.R8)
	{
		name = "Selection silhouette",
		wrapMode = TextureWrapMode.Clamp,
		filterMode = FilterMode.Bilinear
	};

	public void Draw(List<SpriteRenderer> sprites, Vector3 center, Quaternion rotation, float size)
	{
		if (!Texture.IsCreated())
			Texture.Create();
		var transform = Matrix4x4.TRS(center, rotation, Vector3.one * (0.5f * size));
		material.SetMatrix(ToMask, transform.inverse);
		commands.Clear();
		commands.SetRenderTarget(Texture);
		commands.ClearRenderTarget(false, true, Color.clear);
		foreach (var sprite in sprites)
			commands.DrawRenderer(sprite, material, 0, 0);
		Graphics.ExecuteCommandBuffer(commands);
	}

	public void Dispose()
	{
		commands.Release();
		Texture.Release();
		UnityEngine.Object.Destroy(Texture);
		UnityEngine.Object.Destroy(material);
	}
}
