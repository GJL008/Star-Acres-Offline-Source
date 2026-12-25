using UnityEngine;

public class FisheryBoatCountPopUp : Popup
{
	public void Open(Vector3 worldPosition)
	{
		OpenByWorldPosition(worldPosition, false);
	}

	public override void Close()
	{
		base.Close();
	}
}
