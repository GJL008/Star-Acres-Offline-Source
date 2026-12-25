using UnityEngine;

public class Hoshi : MonoBehaviour
{
	[SerializeField]
	public exSprite sprite;

	private float freq;

	private float time;

	public static float ColorA = 1f;

	public void SetParam(float freq_, float scale_)
	{
		freq = freq_;
		exSprite component = GetComponent<exSprite>();
		component.scale = Vector3.one * scale_;
		time = Random.Range(0f, freq_);
	}

	private void Update()
	{
		time = (time + Time.deltaTime) % freq;
		float num = time / freq;
		float num2 = ((!(num < 0.5f)) ? (2f - num - num) : (num + num));
		Color color = sprite.color;
		color.a = num2 * ColorA;
		sprite.color = color;
	}
}
