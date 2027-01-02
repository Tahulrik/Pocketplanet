using UnityEngine;
using Buildings;

public abstract class Building_PublicService : Building
{
	public int MaxWorkers = 1;
	bool wasOperational;

	protected override void Start()
	{
		base.Start ();
		buildingSize = BuildingSize.Special;
	}

	protected override void Update()
	{
		base.Update();
		bool available = IsOperational;
		if (available && !wasOperational)
			ResumeService();
		wasOperational = available;
	}

	protected virtual void ResumeService() { }

	protected virtual void OnEnable() { }

	protected virtual void OnDisable() => wasOperational = false;
}
