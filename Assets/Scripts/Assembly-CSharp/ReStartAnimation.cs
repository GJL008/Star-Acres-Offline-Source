using UnityEngine;

public class ReStartAnimation : MonoBehaviour
{
	[SerializeField]
	private float time;

	private void OnEnable()
	{
		GetComponent<Animation>()[GetComponent<Animation>().clip.name].time = time;
	}

	public void PreStart(string clipName)
	{
		GetComponent<Animation>()[clipName].time = time;
	}
}
