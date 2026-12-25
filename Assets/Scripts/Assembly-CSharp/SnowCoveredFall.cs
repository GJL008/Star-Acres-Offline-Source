using UnityEngine;

public class SnowCoveredFall : MonoBehaviour
{
	public float Speed = 10f;

	public float AngleSpeed = 10f;

	public float LifeTime = 1.5f;

	public GameObject SandParticle;

	private void Start()
	{
	}

	private void Update()
	{
		Vector3 localPosition = base.transform.localPosition;
		localPosition.y -= Time.deltaTime * Speed;
		base.transform.localPosition = localPosition;
		Vector3 eulerAngles = base.transform.rotation.eulerAngles;
		eulerAngles.z += Time.deltaTime * AngleSpeed;
		LifeTime -= Time.deltaTime;
		if (!(LifeTime <= 0f))
		{
			return;
		}
		if (SandParticle != null)
		{
			GameObject gameObject = Object.Instantiate(SandParticle);
			if (gameObject != null)
			{
				EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.BarnEnter2);
				gameObject.SetParent(base.transform.parent);
				gameObject.transform.localPosition = base.transform.localPosition;
			}
		}
		Object.Destroy(base.gameObject);
	}
}
