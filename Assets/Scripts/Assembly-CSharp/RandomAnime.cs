using System;
using System.Collections.Generic;
using UnityEngine;

public class RandomAnime : MonoBehaviour
{
	[SerializeField]
	private float firstMinInterval = 5f;

	[SerializeField]
	private float firstMaxInterval = 5f;

	[SerializeField]
	private float minInterval = 1f;

	[SerializeField]
	private float maxInterval = 3f;

	[SerializeField]
	private string[] ignoreAnimes;

	private float time;

	private float interval;

	private void Awake()
	{
		interval = UnityEngine.Random.Range(firstMinInterval, firstMaxInterval);
	}

	private bool _IsIgnoreAnime(string s)
	{
		return Array.IndexOf(ignoreAnimes, s) != -1;
	}

	private void _SetInterval()
	{
		float num = 0f;
		num = GetComponent<Animation>().clip.length;
		interval = UnityEngine.Random.Range(minInterval, maxInterval) + num;
	}

	private string _GetRandomClip()
	{
		List<string> list = new List<string>();
		foreach (AnimationState item in GetComponent<Animation>())
		{
			if (!_IsIgnoreAnime(item.name))
			{
				list.Add(item.name);
			}
		}
		if (list.Count == 0)
		{
			return string.Empty;
		}
		return list[UnityEngine.Random.Range(0, list.Count)];
	}

	private void Update()
	{
		if (!(GetComponent<Animation>() == null) && !GetComponent<Animation>().isPlaying)
		{
			time += Time.deltaTime;
			if (!(time < interval))
			{
				string animation = _GetRandomClip();
				GetComponent<Animation>().Play(animation);
				time = 0f;
				_SetInterval();
			}
		}
	}
}
