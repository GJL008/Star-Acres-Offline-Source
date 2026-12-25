using UnityEngine;

public class JoyanokaneSound : MonoBehaviour
{
	[SerializeField]
	public SoundManager.SE se;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void PlaySound()
	{
		float volume = 0.99f;
		if (EL_Singleton<SoundManager>.GetInstance() != null)
		{
			EL_Singleton<SoundManager>.GetInstance().Play(se, volume);
		}
	}
}
