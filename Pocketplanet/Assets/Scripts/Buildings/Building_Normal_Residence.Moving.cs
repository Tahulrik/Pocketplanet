using Citizens;

namespace Buildings
{
	public partial class Building_Normal_Residence
	{
		protected override void OnRelocated()
		{
			foreach (var resident in Inhabitants)
				if (resident != null && resident.TryGetComponent<Citizen_Civilian>(out var person))
					person.Car?.MoveWith(this);
		}
	}
}
