using UnityEngine;

namespace Buildings
{
	internal interface IMiniGuest
	{
		GameObject Visitor { get; }
		void Advance(float seconds);
		void Remove();
	}
}
