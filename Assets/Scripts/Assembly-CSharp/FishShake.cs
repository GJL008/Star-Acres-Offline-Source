using UnityEngine;

public class FishShake : MonoBehaviour
{
	private void Start()
	{
		_SetShacke();
	}

	private void _SetShacke()
	{
		iTween.ShakeRotation(base.gameObject, iTween.Hash("x", 0f, "y", 0f, "z", 15f, "time", 0.2f, "delay", Random.Range(2f, 5f), "oncomplete", "_OnComplete", "oncompletetarget", base.gameObject));
	}

	private void _OnComplete()
	{
		_SetShacke();
	}
}
