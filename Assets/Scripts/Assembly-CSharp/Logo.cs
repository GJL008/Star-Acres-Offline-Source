using System;
using UnityEngine;

public class Logo : MonoBehaviour
{
	[Serializable]
	private class Param
	{
		[SerializeField]
		public iTween.EaseType easeType1;

		[SerializeField]
		public Vector3 scale;

		[SerializeField]
		public float time1;

		[SerializeField]
		public iTween.EaseType easeType2;

		[SerializeField]
		public float time2;

		[SerializeField]
		public float delay2;

		[SerializeField]
		public Vector3 charaScale = new Vector3(1.1f, 1.1f, 1f);

		[SerializeField]
		public float actionInterval;

		[SerializeField]
		public Vector3 offset;
	}

	[SerializeField]
	private GameObject[] charas;

	private Vector3[] charaLocalPosition;

	[SerializeField]
	private Param[] paramArray;

	private Param param;

	[SerializeField]
	private float actionInterval2 = 3f;

	private float actionTime;

	private float actionTime2 = 999f;

	private int actionCount;

	private bool first = true;

	private void Start()
	{
		charaLocalPosition = new Vector3[charas.Length];
		for (int i = 0; i < charas.Length; i++)
		{
			charaLocalPosition[i] = charas[i].transform.GetChild(0).localPosition;
		}
		GameObject[] array = charas;
		foreach (GameObject gameObject in array)
		{
			gameObject.transform.localScale = new Vector3(0f, 0f, 1f);
		}
	}

	public void TapChara(GameObject chara)
	{
		if (!(chara == null))
		{
			Animation component = chara.GetComponent<Animation>();
			if (component != null)
			{
				component.Play();
			}
		}
	}

	private void _Action1(GameObject chara)
	{
		if (!(chara.GetComponent<iTween>() != null))
		{
			iTween.ScaleTo(chara, iTween.Hash("scale", param.scale, "time", param.time1, "easetype", param.easeType1, "oncomplete", "_Action2", "oncompletetarget", base.gameObject, "oncompleteparams", chara));
			GameObject gameObject = chara.transform.GetChild(0).gameObject;
			if (gameObject != null)
			{
				iTween.ScaleTo(gameObject, iTween.Hash("scale", param.charaScale, "time", param.time1, "easetype", param.easeType1));
				iTween.MoveTo(gameObject, iTween.Hash("position", param.offset + charaLocalPosition[Array.IndexOf(charas, chara)], "time", param.time1, "easetype", param.easeType1, "islocal", true));
			}
		}
	}

	private void _Action2(GameObject chara)
	{
		iTween.ScaleTo(chara, iTween.Hash("scale", Vector3.one, "time", param.time2, "easetype", param.easeType2, "delay", param.delay2));
		GameObject gameObject = chara.transform.GetChild(0).gameObject;
		if (gameObject != null)
		{
			iTween.ScaleTo(gameObject, iTween.Hash("scale", Vector3.one, "time", param.time2, "easetype", param.easeType2, "delay", param.delay2));
			iTween.MoveTo(gameObject, iTween.Hash("position", charaLocalPosition[Array.IndexOf(charas, chara)], "time", param.time2, "easetype", param.easeType2, "delay", param.delay2, "islocal", true));
		}
	}

	private void Update()
	{
		param = ((!first) ? paramArray[1] : paramArray[0]);
		actionTime2 += Time.deltaTime;
		if (actionTime2 < actionInterval2)
		{
			return;
		}
		actionTime += Time.deltaTime;
		if (actionTime < param.actionInterval)
		{
			return;
		}
		_Action1(charas[actionCount]);
		actionCount = (actionCount + 1) % charas.Length;
		actionTime = 0f;
		if (actionCount == 0)
		{
			if (first)
			{
				first = false;
			}
			actionTime2 = 0f;
		}
	}
}
