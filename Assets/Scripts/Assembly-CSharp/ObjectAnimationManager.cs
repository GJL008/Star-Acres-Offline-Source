using System.Collections.Generic;
using UnityEngine;

public class ObjectAnimationManager : MonoBehaviour
{
	public class AnimeInfo
	{
		public GameObject target;

		public ObjectAnimation animation;

		public ObjectAnimationClip clip;
	}

	private Dictionary<string, List<AnimeInfo>> table = new Dictionary<string, List<AnimeInfo>>();

	private exSpriteAnimation spriteAnimation;

	private List<AnimeInfo> beforeAnimeInfoList;

	private void Awake()
	{
		spriteAnimation = GetComponent<exSpriteAnimation>();
		if (spriteAnimation == null)
		{
			Object.Destroy(this);
			return;
		}
		ObjectAnimation[] componentsInChildren = GetComponentsInChildren<ObjectAnimation>(true);
		foreach (ObjectAnimation objectAnimation in componentsInChildren)
		{
			ObjectAnimationClip[] clips = objectAnimation.clips;
			foreach (ObjectAnimationClip objectAnimationClip in clips)
			{
				List<AnimeInfo> value;
				if (!table.TryGetValue(objectAnimationClip.syncTarget.name, out value))
				{
					value = new List<AnimeInfo>();
					table.Add(objectAnimationClip.syncTarget.name, value);
				}
				AnimeInfo animeInfo = new AnimeInfo();
				animeInfo.target = objectAnimation.gameObject;
				animeInfo.animation = objectAnimation;
				animeInfo.clip = objectAnimationClip;
				value.Add(animeInfo);
			}
		}
	}

	private void _Reset()
	{
		if (beforeAnimeInfoList == null)
		{
			return;
		}
		foreach (AnimeInfo beforeAnimeInfo in beforeAnimeInfoList)
		{
			beforeAnimeInfo.target.SetActive(false);
			beforeAnimeInfo.animation.current = null;
			beforeAnimeInfo.animation.value = 0f;
		}
		beforeAnimeInfoList = null;
	}

	public void Sync()
	{
		if (spriteAnimation == null)
		{
			return;
		}
		exSpriteAnimState currentAnimation = spriteAnimation.GetCurrentAnimation();
		if (currentAnimation == null || currentAnimation.clip == null)
		{
			return;
		}
		List<AnimeInfo> value;
		if (!table.TryGetValue(currentAnimation.clip.name, out value))
		{
			_Reset();
			return;
		}
		int curFrameIndex = spriteAnimation.GetCurFrameIndex();
		foreach (AnimeInfo item in value)
		{
			ObjectAnimationClip.Frame frame = item.clip.GetFrame(curFrameIndex);
			if (frame != null)
			{
				ObjectAnimation animation = item.animation;
				animation.current = item.clip;
				animation.value = frame.value;
				GameObject target = item.target;
				target.SetActive(true);
				Transform transform = target.transform;
				transform.localPosition = frame.localPosition;
				transform.localRotation = frame.localRotation;
				if (transform.GetComponent<Renderer>() != null)
				{
					transform.GetComponent<Renderer>().enabled = frame.visiable;
				}
			}
		}
		beforeAnimeInfoList = value;
	}
}
