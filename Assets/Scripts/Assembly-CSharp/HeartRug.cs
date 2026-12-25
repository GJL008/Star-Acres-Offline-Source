using UnityEngine;

public class HeartRug : MonoBehaviour
{
	[SerializeField]
	private Animation m_HeartAnimation;

	private ObjectManager objManager;

	private ExtendedPicnicseat seat;

	private void Awake()
	{
		objManager = base.transform.GetComponent<ObjectManager>();
		seat = base.transform.GetComponent<ExtendedPicnicseat>();
	}

	private void Update()
	{
		if (seat.IsAllBusy() && !m_HeartAnimation.IsPlaying("NyankoCupidStatueHeart"))
		{
			m_HeartAnimation.gameObject.SetActive(true);
			m_HeartAnimation.Play();
		}
		if (!seat.IsAllBusy() && m_HeartAnimation.IsPlaying("NyankoCupidStatueHeart"))
		{
			m_HeartAnimation.Stop();
			m_HeartAnimation.gameObject.SetActive(false);
		}
	}
}
