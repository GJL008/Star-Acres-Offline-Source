using UnityEngine;

public class ButtonOnGame : MonoBehaviour
{
	public enum TouchType
	{
		Begin = 0,
		Ended = 1
	}

	[SerializeField]
	public TouchType touchType = TouchType.Ended;

	[SerializeField]
	private GameObject callbackObject;

	[SerializeField]
	private string method;

	[SerializeField]
	private AnimationClip tapAnimationClip;

	[SerializeField]
	private Animation animationObj;

	public void Touch(Vector3 inputPosition)
	{
		if (!(callbackObject == null) && !string.IsNullOrEmpty(method))
		{
			callbackObject.SendMessage(method, inputPosition);
			if (tapAnimationClip != null && animationObj != null && animationObj[tapAnimationClip.name] != null)
			{
				animationObj.Play(tapAnimationClip.name);
			}
		}
	}
}
