using System;
using System.Collections;
using UnityEngine;

public class ChurchBell : MonoBehaviour
{
	[SerializeField]
	public SoundManager.SE m_BellSound;

	[SerializeField]
	public float AngleLimit;

	[SerializeField]
	private float lambda;

	[SerializeField]
	private int m_MinSwingCount;

	[SerializeField]
	private int m_MaxSwingCount;

	private bool isAlreadyRinging;

	private void Start()
	{
		isAlreadyRinging = false;
	}

	private void Update()
	{
	}

	public void StartSwinging()
	{
		if (!isAlreadyRinging)
		{
			Debug.Log("DingDong");
			StartCoroutine("SwingAndRinging");
		}
	}

	public void StopSE()
	{
		isAlreadyRinging = false;
		EL_Singleton<SoundManager>.GetInstance().StopSE(m_BellSound);
		StopCoroutine("SwingAndRinging");
		base.transform.rotation = Quaternion.Euler(Vector3.zero);
	}

	private IEnumerator SwingAndRinging()
	{
		isAlreadyRinging = true;
		float interval = 0f;
		float timer = 0f;
		float AngleRate = 1f;
		int MaxSwingCount = UnityEngine.Random.Range(m_MinSwingCount, m_MaxSwingCount);
		int swingCount = 0;
		AngleRate = 1f;
		EL_Singleton<SoundManager>.GetInstance().Play(m_BellSound);
		timer = 0f;
		while (swingCount < MaxSwingCount)
		{
			timer += Time.deltaTime;
			if (swingCount > 2)
			{
				AngleRate = Mathf.Pow(0.55f, swingCount - 2);
			}
			float dTheta = AngleLimit * AngleRate * Mathf.Sin((float)Math.PI * 2f * timer / lambda);
			Vector3 rot = new Vector3(0f, 0f, dTheta);
			base.transform.rotation = Quaternion.Euler(rot);
			swingCount = Mathf.FloorToInt(timer / lambda);
			yield return null;
		}
		yield return null;
		isAlreadyRinging = false;
	}
}
