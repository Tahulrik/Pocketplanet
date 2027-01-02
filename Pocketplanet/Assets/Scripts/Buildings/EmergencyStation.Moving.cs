using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public abstract partial class EmergencyStation
{
	// The crew rests out of sight, and so does whoever a crew member stands in for.
	internal override IEnumerable<GameObject> Hidden => base.Hidden.Union(Resting).Union(Roster.Replaced);
}
