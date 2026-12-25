using System;
using System.Collections.Generic;
using UnityEngine;

public class FishShadow : MonoBehaviour
{
	[Serializable]
	public class Frame
	{
		public float[] rotateArray;
	}

	[Serializable]
	public class Anime
	{
		[SerializeField]
		public string animeName;

		[SerializeField]
		public List<Frame> frames;
	}

	public enum AnimeType
	{
		stay = 0,
		swim = 1
	}

	private FishShadowAnimeSprite sprite;

	[SerializeField]
	public List<Frame> frames;

	[SerializeField]
	public List<Anime> animes = new List<Anime>();

	[SerializeField]
	private float frameTime = 0.5f;

	private float time;

	private int frameCount;

	private int beforeFrameCount = -1;

	private float[] baseBone;

	private float[] bone;

	public Color color
	{
		get
		{
			return sprite.color;
		}
		set
		{
			sprite.color = value;
		}
	}

	public Transform HeadTransform
	{
		get
		{
			return sprite.HeadTransform;
		}
	}

	public Transform FishingLinePoint
	{
		get
		{
			return sprite.FishingLinePoint;
		}
	}

	public void SetCenterToHead()
	{
		sprite.SetCenterToHead();
	}

	private void OnEnable()
	{
		sprite = GetComponent<FishShadowAnimeSprite>();
	}

	public void Setup()
	{
		sprite.Setup();
	}

	public void SetAnime(AnimeType animeType)
	{
		foreach (Anime anime in animes)
		{
			if (anime.animeName == animeType.ToString())
			{
				frames = anime.frames;
			}
		}
	}

	private void Update()
	{
		time += Time.deltaTime;
		if (frames != null && frames.Count > 0)
		{
			if (time >= frameTime)
			{
				frameCount = (frameCount + 1) % frames.Count;
				time -= frameTime;
			}
			if (frameCount < frames.Count && beforeFrameCount != frameCount)
			{
				bone = frames[frameCount].rotateArray;
				beforeFrameCount = frameCount;
				sprite.boneRotate = bone;
				sprite.UpdateBone();
			}
		}
	}
}
