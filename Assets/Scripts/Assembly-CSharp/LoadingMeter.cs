using UnityEngine;

public class LoadingMeter : MonoBehaviour
{
	[SerializeField]
	private TextMeshHelper parsentText;

	[SerializeField]
	private exSpriteBorder meterSprite;

	[SerializeField]
	private GameObject loading;

	public void Awake()
	{
		loading.SetActive(false);
	}

	public void SetMeter(float p)
	{
		p = Mathf.Clamp01(p);
		loading.SetActive(0f < p && p < 1f);
		meterSprite.scale = new Vector2(1f, p);
		parsentText.SetText(((int)(p * 100f)).ToString());
	}

	public void Hide()
	{
		base.gameObject.SetActive(false);
	}
}
