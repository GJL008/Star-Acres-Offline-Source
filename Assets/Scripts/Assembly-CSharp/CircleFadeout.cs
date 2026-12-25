using UnityEngine;

public class CircleFadeout : MonoBehaviour
{
	private exSprite sprite;

	private Vector2 baseScale;

	private Color baseColor;

	[SerializeField]
	private float fadeoutTime;

	[SerializeField]
	private float fadeoutScale;

	[SerializeField]
	private Color blinkingColorBegin;

	[SerializeField]
	private Color blinkingColorEnd;

	[SerializeField]
	private float movingScaleRateBegin;

	[SerializeField]
	private float movingScaleRateEnd;

	private bool blinking;

	private float blinkingProgress;

	private float blinkingTurnTime;

	private bool scaling;

	private float scalingProgress;

	private float scalingTurnTime;

	private void Awake()
	{
		sprite = GetComponent<exSprite>();
		baseColor = sprite.color;
		baseScale = sprite.scale;
	}

	private void Update()
	{
		if (blinking)
		{
			_UpdateBlinking();
		}
		if (scaling)
		{
			_UpdateScale();
		}
	}

	private void _UpdateBlinking()
	{
		blinkingProgress += Time.deltaTime / blinkingTurnTime;
		Debug.Log(blinkingProgress);
		if (blinkingTurnTime > 0f)
		{
			if (blinkingProgress > 1f)
			{
				blinkingProgress = 1f;
				blinkingTurnTime = 0f - blinkingTurnTime;
			}
		}
		else if (blinkingProgress < 0f)
		{
			blinkingProgress = 0f;
			blinkingTurnTime = 0f - blinkingTurnTime;
		}
		sprite.color = baseColor * _GetBlinkingColor();
	}

	private void _UpdateScale()
	{
		scalingProgress += Time.deltaTime / scalingTurnTime;
		if (scalingTurnTime > 0f)
		{
			if (scalingProgress > 1f)
			{
				scalingProgress = 1f;
				scalingTurnTime = 0f - scalingTurnTime;
			}
		}
		else if (scalingProgress < 0f)
		{
			scalingProgress = 0f;
			scalingTurnTime = 0f - scalingTurnTime;
		}
		sprite.scale = baseScale * _GetMovingScaleRate();
	}

	public void SetBlinking(bool on, float turnTime = 0.5f)
	{
		if (blinking != on)
		{
			blinking = on;
			blinkingTurnTime = turnTime * 0.5f;
			if (!on)
			{
				sprite.color = baseColor;
			}
		}
	}

	public void SetScaling(bool on, float turnTime = 0.5f)
	{
		if (scaling != on)
		{
			scaling = on;
			scalingTurnTime = turnTime * 0.5f;
			if (!on)
			{
				sprite.scale = baseScale;
			}
		}
	}

	private Color _GetBlinkingColor()
	{
		return Color.Lerp(blinkingColorBegin, blinkingColorEnd, blinkingProgress);
	}

	private float _GetMovingScaleRate()
	{
		return Mathf.Lerp(movingScaleRateBegin, movingScaleRateEnd, scalingProgress);
	}

	public void Fadein()
	{
		base.gameObject.SetActive(true);
		iTween.ValueTo(base.gameObject, iTween.Hash("from", 0f, "to", 1f, "onupdatetarget", base.gameObject, "onupdate", "_Set", "time", fadeoutTime));
	}

	public void Fadeout()
	{
		baseScale = sprite.scale;
		iTween.ValueTo(base.gameObject, iTween.Hash("from", 1f, "to", 0f, "onupdatetarget", base.gameObject, "onupdate", "_Set", "oncomplete", "_OnCompleted", "time", fadeoutTime));
	}

	private void _Set(float a)
	{
		Color color = baseColor;
		color.a *= a;
		sprite.color = color;
		if (blinking)
		{
			color *= _GetBlinkingColor();
		}
		float num = fadeoutScale * (1f - a) + 1f;
		sprite.scale = baseScale * num;
	}

	private void _OnCompleted()
	{
		base.gameObject.SetActive(false);
	}
}
