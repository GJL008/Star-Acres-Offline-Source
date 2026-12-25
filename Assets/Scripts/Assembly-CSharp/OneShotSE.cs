using UnityEngine;

public class OneShotSE : MonoBehaviour
{
	public delegate void OnCompleteDelegate();

	public AudioClip SE;

	private float mLength;

	private float mSeconds;

	private OnCompleteDelegate onCompleteDelegate;

	private void Start()
	{
		mLength = SE.length;
		mSeconds = 0f;
		GetComponent<AudioSource>().PlayOneShot(SE);
	}

	private void Update()
	{
		if (mSeconds >= mLength)
		{
			if (GetComponent<AudioSource>().loop)
			{
				LoopRestart();
			}
			else
			{
				Object.Destroy(base.gameObject);
			}
		}
		mSeconds += Time.deltaTime;
	}

	private void LoopRestart()
	{
		mSeconds = 0f;
		GetComponent<AudioSource>().PlayOneShot(SE);
	}

	private void OnDestroy()
	{
		if (onCompleteDelegate != null)
		{
			onCompleteDelegate();
			onCompleteDelegate = null;
		}
	}

	public void SetCompleteDelegate(OnCompleteDelegate _handle)
	{
		onCompleteDelegate = _handle;
	}
}
