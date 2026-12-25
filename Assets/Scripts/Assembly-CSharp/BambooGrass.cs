using UnityEngine;

public class BambooGrass : MonoBehaviour
{
	[SerializeField]
	private Animation[] lamp;

	[SerializeField]
	private string AnimationName;

	[SerializeField]
	private int RandomPercent;

	private void Start()
	{
	}

	private void Update()
	{
		RandomLamp();
	}

	public void RandomLamp()
	{
		for (int i = 0; i < lamp.Length; i++)
		{
			int num = Random.Range(0, 100);
			if (!lamp[i].IsPlaying(AnimationName) && num < RandomPercent)
			{
				lamp[i].Play(AnimationName);
			}
		}
	}
}
