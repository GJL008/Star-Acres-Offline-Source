using UnityEngine;

public class AnimationStopWhenNonVisiable : MonoBehaviour
{
	[SerializeField]
	private Animation[] switchAnimations;

	[SerializeField]
	private Renderer[] judgeRenderers;

	private bool visiable = true;

	private float[] stopTime;

	private bool first = true;

	private void Update()
	{
		if (Time.frameCount % 30 != 0)
		{
			return;
		}
		bool flag = _IsVisiable();
		if (flag != visiable)
		{
			if (flag)
			{
				_Start();
			}
			else
			{
				_Stop();
			}
			visiable = flag;
		}
	}

	private bool _IsVisiable()
	{
		bool flag = false;
		Renderer[] array = judgeRenderers;
		foreach (Renderer renderer in array)
		{
			flag |= renderer.isVisible;
		}
		return flag;
	}

	private void Start()
	{
		stopTime = new float[switchAnimations.Length];
		for (int i = 0; i < switchAnimations.Length; i++)
		{
			Animation animation = switchAnimations[i];
			stopTime[i] = animation[animation.clip.name].time;
		}
		first = false;
	}

	private void _Stop()
	{
		for (int i = 0; i < switchAnimations.Length; i++)
		{
			Animation animation = switchAnimations[i];
			string text = animation.clip.name;
			float time = animation[text].time;
			animation.Stop();
			stopTime[i] = time;
		}
	}

	private void _Start()
	{
		for (int i = 0; i < switchAnimations.Length; i++)
		{
			Animation animation = switchAnimations[i];
			string text = animation.clip.name;
			animation.Play();
			animation[text].time = stopTime[i];
		}
	}
}
