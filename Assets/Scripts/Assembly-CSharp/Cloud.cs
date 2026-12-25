using UnityEngine;

public class Cloud : MonoBehaviour
{
	[SerializeField]
	private string animeName;

	private void Start()
	{
		GetComponent<Animation>()[animeName].normalizedTime = Random.value;
		GetComponent<Animation>()[animeName].speed = Random.Range(0.8f, 1f);
		GetComponent<Animation>().Play(animeName);
	}
}
