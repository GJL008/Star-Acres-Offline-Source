using System;
using UnityEngine;

public class MerryGoroundLamp : MonoBehaviour
{
	[Serializable]
	public class Lamps
	{
		public GameObject[] lamps;

		[NonSerialized]
		public Animation[] animations;
	}

	public Lamps[] lampsArray;

	[SerializeField]
	private float interval = 0.5f;

	private int index;

	private float time;

	private void Awake()
	{
		Lamps[] array = lampsArray;
		foreach (Lamps lamps in array)
		{
			Color color = new Color(1f, 1f, 1f, 0f);
			exSprite[] array2 = Array.ConvertAll(lamps.lamps, (GameObject obj) => obj.GetComponent<exSprite>());
			foreach (exSprite exSprite2 in array2)
			{
				exSprite2.color = color;
			}
			lamps.animations = Array.ConvertAll(lamps.lamps, (GameObject obj) => obj.GetComponent<Animation>());
		}
	}

	private void Update()
	{
		if (time < interval)
		{
			time += Time.deltaTime;
			return;
		}
		time -= interval;
		index = (index + 1) % lampsArray.Length;
		_PlayAnime(lampsArray[index]);
	}

	private void _PlayAnime(Lamps lamps)
	{
		Animation[] animations = lamps.animations;
		foreach (Animation animation in animations)
		{
			animation.Play();
		}
	}
}
