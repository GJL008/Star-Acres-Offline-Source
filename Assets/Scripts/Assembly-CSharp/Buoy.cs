using System;
using System.Collections;
using UnityEngine;

public class Buoy : MonoBehaviour
{
	[SerializeField]
	private GameObject WaveObject;

	[SerializeField]
	private Vector3[] WaveMotion = new Vector3[2]
	{
		new Vector3(0f, -0.25f, 0f),
		new Vector3(0f, -0.5f, 0f)
	};

	[SerializeField]
	private float popHeight = 1f;

	[SerializeField]
	private float fallTime = 0.1f;

	[SerializeField]
	private GameObject Shadow;

	[SerializeField]
	private GameObject Mask;

	[SerializeField]
	private Color StartShadowColor;

	[SerializeField]
	private Color EndShadowColor;

	[SerializeField]
	private GameObject Ripple;

	[SerializeField]
	private Vector3[] RipplePosition;

	[SerializeField]
	private GameObject SubRipple;

	[SerializeField]
	private Vector3[] SubRipplePosition;

	private void Start()
	{
	}

	public void Show()
	{
		base.gameObject.SetActive(true);
		Mask.SetActive(false);
		Shadow.SetActive(true);
		exSprite component = Shadow.GetComponent<exSprite>();
		component.color = new Color(1f, 1f, 1f, 0f);
		SpriteUtility.SetSpriteFromName(component, "buoy_shadow");
		StartCoroutine(_FallBuoy(StartBobbing));
	}

	private IEnumerator _FallBuoy(Action callBack)
	{
		float diffTime = 0f;
		float value = 0f;
		while (diffTime < fallTime)
		{
			float t = diffTime / fallTime;
			value = t * t;
			WaveObject.transform.localPosition = Vector3.Lerp(new Vector3(0f, popHeight, 0f), new Vector3(0f, 0f, 0f), value);
			Shadow.GetComponent<exSprite>().color = Color.Lerp(new Color(1f, 1f, 1f, 0f), new Color(1f, 1f, 1f, 1f), value);
			diffTime += Time.deltaTime;
			yield return null;
		}
		Mask.SetActive(true);
		WaveObject.SetlocalPosition(Vector3.zero);
		for (int i = 0; i < RipplePosition.Length; i++)
		{
			GameObject particle = UnityEngine.Object.Instantiate(Ripple);
			particle.transform.parent = base.transform;
			particle.transform.localPosition = RipplePosition[i];
		}
		for (int j = 0; j < SubRipplePosition.Length; j++)
		{
			GameObject particle2 = UnityEngine.Object.Instantiate(SubRipple);
			particle2.transform.parent = base.transform;
			particle2.transform.localPosition = SubRipplePosition[j];
		}
		callBack();
	}

	public void Hide()
	{
		StopBobbing();
		base.gameObject.SetActive(false);
	}

	private void StartBobbing()
	{
		iTween.ValueTo(base.gameObject, iTween.Hash("from", 0f, "to", 1f, "time", 1.5f, "easetype", "easeInQuad", "looptype", iTween.LoopType.pingPong, "onupdate", "_Bobbing"));
	}

	private void _Bobbing(float value)
	{
		WaveObject.transform.localPosition = Vector3.Lerp(WaveMotion[0], WaveMotion[1], value);
	}

	private void StopBobbing()
	{
		iTween.Stop(WaveObject);
		iTween component = base.transform.GetComponent<iTween>();
		if (component != null)
		{
			UnityEngine.Object.Destroy(base.transform.GetComponent<iTween>());
		}
	}
}
