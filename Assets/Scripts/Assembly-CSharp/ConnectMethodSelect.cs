using UnityEngine;

public class ConnectMethodSelect : DialogBase
{
	[SerializeField]
	private GameObject speechLinePrefab;

	protected override void Update()
	{
		base.Update();
		CheckTouch();
	}

	protected override void StartOpen()
	{
		MoveFriendIslandDialog.SetCatPosition(base.transform.position.z, -5f);
	}

	protected override void FinishClose()
	{
		MoveFriendIslandDialog.ResetCatPosition();
		base.gameObject.SetActive(false);
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "VoiceButton":
			UIController.OpenConnectMethodMeowing();
			UIController.CloseDialog(base.name);
			break;
		case "LineButton":
			OpenSpeechLine();
			break;
		case "CloseButton":
			UIController.CloseDialog(base.name);
			break;
		}
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}

	public void OpenSpeechLine()
	{
		Debug.Log("LineCreate");
		Transform transform = base.transform;
		GameObject gameObject = Object.Instantiate(speechLinePrefab);
		gameObject.transform.parent = transform.transform;
		Vector3 localPosition = transform.transform.localPosition;
		localPosition.z = -10f;
		gameObject.transform.localPosition = localPosition;
	}
}
