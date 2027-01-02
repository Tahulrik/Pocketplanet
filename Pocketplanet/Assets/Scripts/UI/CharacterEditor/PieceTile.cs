using System;
using Citizens;
using UnityEngine;
using UnityEngine.UI;
using static BankWidgets;
using static HouseWidgets;

/// <summary>A picture of one piece on a plain body, to tap.</summary>
internal sealed class PieceTile
{
	public const float Size = 150;
	const float Window = 122;
	const float Zoom = 1.34f;
	const float FaceLine = 46;
	const float ClothesLine = 110;
	const float MiddleLine = 76;

	readonly Image frame;
	readonly Image body;
	readonly Image cover;
	readonly Image picture;
	readonly WardrobeSlot slot;
	readonly Piece piece;

	public RectTransform Root => frame.rectTransform;

	public PieceTile(Transform parent, WardrobeSlot slot, Piece piece, Citizen person, Action wear)
	{
		this.slot = slot;
		this.piece = piece;
		frame = Frame(parent, piece.Picture != null ? piece.Picture.name : "None", 0, 0, Size, Size, HudFrame.Light, 4);
		ClickButton(frame, () => wear());
		bool usual = piece.Picture == null && slot.Cover != null;
		if (piece.Picture == null && !usual)
		{
			Label(Root, "None", 34, Ink, 4);
			return;
		}
		var window = Panel(Root, "Window", 0, 3, Window, Window, Color.clear);
		window.gameObject.AddComponent<RectMask2D>();
		float drop = ((slot.OnFace ? FaceLine : ClothesLine) - MiddleLine) * Zoom;
		var skin = CitizenLayers.Part(person, "Bodypart/BodyType");
		body = Layer(window.transform, skin.sprite, drop);
		if (slot.OnFace && slot.Title != "Eyes")
			Layer(window.transform, CitizenLayers.Part(person, "Bodypart/Eyes").sprite, drop).color = CitizenLayers.Part(person, "Bodypart/Eyes").color;
		if (usual)
			return;
		if (slot.Cover != null)
			cover = Layer(window.transform, slot.Cover, drop);
		picture = Layer(window.transform, piece.Picture, drop);
		if (slot.Title == "Body")
			Layer(window.transform, CitizenLayers.Part(person, "Bodypart/Eyes").sprite, drop).color = CitizenLayers.Part(person, "Bodypart/Eyes").color;
		Refresh(person);
	}

	static Image Layer(Transform window, Sprite sprite, float drop) =>
		Panel(window, "Layer", 0, drop, 92 * Zoom, 152 * Zoom, Color.white, sprite);

	public void Refresh(Citizen person)
	{
		frame.sprite = slot.Worn() == piece.Picture ? HudFrame.Selected : HudFrame.Light;
		if (body == null)
			return;
		body.color = CitizenLayers.Part(person, "Bodypart/BodyType").color;
		if (cover != null)
			cover.color = body.color;
		if (picture == null)
			return;
		picture.color = piece.Colour ?? slot.Colour();
	}
}
