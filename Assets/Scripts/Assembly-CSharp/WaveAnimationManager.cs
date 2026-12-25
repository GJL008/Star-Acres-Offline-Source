using UnityEngine;

public class WaveAnimationManager : MonoBehaviour
{
	private void Awake()
	{
		string text = base.transform.name;
		int num = int.Parse(text.Substring(text.Length - 1));
		float time = (num - 1) * 4;
		string[] array = new string[2] { "WaveAnimationSouth", "WaveAnimationWest" };
		string[] array2 = array;
		foreach (string animation in array2)
		{
			AnimationState animationState = GetComponent<Animation>()[animation];
			if (!(animationState == null))
			{
				animationState.time = time;
				GetComponent<Animation>().Play(animation);
			}
		}
		Object.Destroy(this);
	}
}
