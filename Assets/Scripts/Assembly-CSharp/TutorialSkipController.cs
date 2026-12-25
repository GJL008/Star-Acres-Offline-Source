using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialSkipController : EL_Singleton<TutorialSkipController>
{
	private const int ALL_USER_SKIP = -99999;

	public bool m_HasServerParamLoaded;

	public bool m_IsServerRequestSuccess;

	public Dictionary<string, HashSet<int>> m_SkipLists = new Dictionary<string, HashSet<int>>();

	public static TutorialSkipController I
	{
		get
		{
			return EL_Singleton<TutorialSkipController>.GetInstance();
		}
	}

	protected override void Initialize()
	{
	}

	private void Start()
	{
		if (Application.loadedLevelName.Equals("Boot"))
		{
			StartCoroutine(StartLoadTutorialRepairer());
		}
	}

	public bool IsTutorialSkip(string tutorialLineName, int userId)
	{
		if (m_HasServerParamLoaded && m_IsServerRequestSuccess && m_SkipLists.ContainsKey(tutorialLineName) && 0 < m_SkipLists[tutorialLineName].Count && (m_SkipLists[tutorialLineName].Contains(-99999) || m_SkipLists[tutorialLineName].Contains(userId)))
		{
			return true;
		}
		return false;
	}

	private IEnumerator StartLoadTutorialRepairer()
	{
		yield return null;
		WebRequest.sInstance.GetTutorialSkipNote((TutorialSkipNoteRecvModel result) =>
		{
			result.elements.ForEach((TutorialSkipNoteElementModel element) =>
			{
				HashSet<int> tmp = new HashSet<int>();
				element.userIds.ForEach((int userId) =>
				{
					tmp.Add(userId);
				});
				m_SkipLists.Add(element.tutorialName, tmp);
			});
			m_HasServerParamLoaded = true;
			m_IsServerRequestSuccess = true;
		}, () =>
		{
			m_HasServerParamLoaded = true;
			m_IsServerRequestSuccess = false;
		});
	}
}
