using UnityEngine;

public class DecoPond : MonoBehaviour
{
	[SerializeField]
	private GameObject Ripple;

	[SerializeField]
	private Vector3[] RipplePosition;

	public void PlayRipple()
	{
		if (!(Ripple == null))
		{
			GameObject gameObject = Object.Instantiate(Ripple);
			gameObject.transform.parent = base.transform;
			int num = Random.Range(0, RipplePosition.Length - 1);
			gameObject.transform.localPosition = RipplePosition[num];
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Ripple);
		}
	}
}
