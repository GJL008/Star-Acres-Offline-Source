using System;
using UnityEngine;

public class FishJump : MonoBehaviour
{
	private CharacterState_Fishing2 fishingCat;

	[SerializeField]
	private float rippleRadius;

	[SerializeField]
	private int rippleCount;

	private Action onFinishJump;

	private Bezier2 pathController;

	[SerializeField]
	private Vector3 jumpOffset = new Vector3(0f, 3f, 0f);

	[SerializeField]
	public float jumpTime = 1f;

	[SerializeField]
	private iTween.EaseType easeType = iTween.EaseType.easeInOutQuint;

	public float JumpProgress = 1f;

	private void _CreateRipple()
	{
		Vector3 position = base.transform.position;
		for (int i = 0; i < rippleCount; i++)
		{
			Vector3 vector = UnityEngine.Random.insideUnitCircle * rippleRadius;
			TouchController.CreateRipple(position + vector, false);
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.FishSplashUp);
		}
	}

	public void Setup(Vector3 targetPosition, Action onFinishJump)
	{
		_CreateRipple();
		this.onFinishJump = onFinishJump;
		Vector3 position = base.transform.position;
		Vector3 b = Vector3.Lerp(position, targetPosition, 0.7f) + jumpOffset;
		pathController = new Bezier2(position, b, targetPosition);
		JumpProgress = 1f;
		iTween.ValueTo(base.gameObject, iTween.Hash("from", 0f, "to", 1f, "time", jumpTime, "easetype", easeType, "onupdate", "_JumpUpdate", "oncomplete", "_OnComplete"));
	}

	private void _JumpUpdate(float a)
	{
		JumpProgress = a;
		Vector3 pointAtTime = pathController.GetPointAtTime(a);
		base.transform.position = pointAtTime;
	}

	private void _OnComplete()
	{
		GetComponent<LookToFront>().enabled = false;
		base.transform.localRotation = Quaternion.identity;
		GetComponent<Fish>().StartShake();
		if (onFinishJump != null)
		{
			onFinishJump();
		}
	}
}
