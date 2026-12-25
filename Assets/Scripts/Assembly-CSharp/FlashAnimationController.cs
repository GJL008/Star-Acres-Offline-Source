using UnityEngine;

public class FlashAnimationController : MonoBehaviour
{
	public float m_RandomValue;

	private void Start()
	{
	}

	private void Update()
	{
		if (Random.value < m_RandomValue)
		{
			GetComponent<Animation>().Play("FlashAnimation");
		}
	}
}
