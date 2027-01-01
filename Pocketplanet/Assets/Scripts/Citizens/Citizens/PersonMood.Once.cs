using UnityEngine;

namespace Citizens
{
	public partial class PersonMood
	{
		/// <summary>Something made this person happier or sadder. It is never taken back.</summary>
		public void Feel(int change) =>
			React(() => happiness = Mathf.Clamp(happiness + change, CityScale.Lowest, CityScale.Highest));
	}
}
