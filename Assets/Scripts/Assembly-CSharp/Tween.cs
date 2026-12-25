using System;
using UnityEngine;

public static class Tween
{
	public delegate Vector3 EasingFunctionVector3(Vector3 start, Vector3 end, float value);

	public delegate float EasingFunction(float start, float end, float value);

	public static EasingFunctionVector3 GetEasingFunctionVector3(iTween.EaseType easeType)
	{
		EasingFunctionVector3 result = Vector3.Lerp;
		switch (easeType)
		{
		case iTween.EaseType.easeInQuad:
			result = easeInQuad;
			break;
		case iTween.EaseType.easeOutQuad:
			result = easeOutQuad;
			break;
		case iTween.EaseType.easeInOutQuad:
			result = easeInOutQuad;
			break;
		case iTween.EaseType.easeInCubic:
			result = easeInCubic;
			break;
		case iTween.EaseType.easeOutCubic:
			result = easeOutCubic;
			break;
		case iTween.EaseType.easeInOutCubic:
			result = easeInOutCubic;
			break;
		case iTween.EaseType.easeInQuart:
			result = easeInQuart;
			break;
		case iTween.EaseType.easeOutQuart:
			result = easeOutQuart;
			break;
		case iTween.EaseType.easeInOutQuart:
			result = easeInOutQuart;
			break;
		case iTween.EaseType.easeInQuint:
			result = easeInQuint;
			break;
		case iTween.EaseType.easeOutQuint:
			result = easeOutQuint;
			break;
		case iTween.EaseType.easeInOutQuint:
			result = easeInOutQuint;
			break;
		case iTween.EaseType.easeInSine:
			result = easeInSine;
			break;
		case iTween.EaseType.easeOutSine:
			result = easeOutSine;
			break;
		case iTween.EaseType.easeInOutSine:
			result = easeInOutSine;
			break;
		case iTween.EaseType.easeInExpo:
			result = easeInExpo;
			break;
		case iTween.EaseType.easeOutExpo:
			result = easeOutExpo;
			break;
		case iTween.EaseType.easeInOutExpo:
			result = easeInOutExpo;
			break;
		case iTween.EaseType.easeInCirc:
			result = easeInCirc;
			break;
		case iTween.EaseType.easeOutCirc:
			result = easeOutCirc;
			break;
		case iTween.EaseType.easeInOutCirc:
			result = easeInOutCirc;
			break;
		case iTween.EaseType.linear:
			result = linear;
			break;
		case iTween.EaseType.spring:
			result = spring;
			break;
		case iTween.EaseType.easeInBounce:
			result = easeInBounce;
			break;
		case iTween.EaseType.easeOutBounce:
			result = easeOutBounce;
			break;
		case iTween.EaseType.easeInOutBounce:
			result = easeInOutBounce;
			break;
		case iTween.EaseType.easeInBack:
			result = easeInBack;
			break;
		case iTween.EaseType.easeOutBack:
			result = easeOutBack;
			break;
		case iTween.EaseType.easeInOutBack:
			result = easeInOutBack;
			break;
		default:
			Debug.LogWarning("使用できないeaseTypeです");
			break;
		}
		return result;
	}

	public static EasingFunction GetEasingFunction(iTween.EaseType easeType)
	{
		EasingFunction result = Mathf.Lerp;
		switch (easeType)
		{
		case iTween.EaseType.easeInQuad:
			result = easeInQuad;
			break;
		case iTween.EaseType.easeOutQuad:
			result = easeOutQuad;
			break;
		case iTween.EaseType.easeInOutQuad:
			result = easeInOutQuad;
			break;
		case iTween.EaseType.easeInCubic:
			result = easeInCubic;
			break;
		case iTween.EaseType.easeOutCubic:
			result = easeOutCubic;
			break;
		case iTween.EaseType.easeInOutCubic:
			result = easeInOutCubic;
			break;
		case iTween.EaseType.easeInQuart:
			result = easeInQuart;
			break;
		case iTween.EaseType.easeOutQuart:
			result = easeOutQuart;
			break;
		case iTween.EaseType.easeInOutQuart:
			result = easeInOutQuart;
			break;
		case iTween.EaseType.easeInQuint:
			result = easeInQuint;
			break;
		case iTween.EaseType.easeOutQuint:
			result = easeOutQuint;
			break;
		case iTween.EaseType.easeInOutQuint:
			result = easeInOutQuint;
			break;
		case iTween.EaseType.easeInSine:
			result = easeInSine;
			break;
		case iTween.EaseType.easeOutSine:
			result = easeOutSine;
			break;
		case iTween.EaseType.easeInOutSine:
			result = easeInOutSine;
			break;
		case iTween.EaseType.easeInExpo:
			result = easeInExpo;
			break;
		case iTween.EaseType.easeOutExpo:
			result = easeOutExpo;
			break;
		case iTween.EaseType.easeInOutExpo:
			result = easeInOutExpo;
			break;
		case iTween.EaseType.easeInCirc:
			result = easeInCirc;
			break;
		case iTween.EaseType.easeOutCirc:
			result = easeOutCirc;
			break;
		case iTween.EaseType.easeInOutCirc:
			result = easeInOutCirc;
			break;
		case iTween.EaseType.linear:
			result = linear;
			break;
		case iTween.EaseType.spring:
			result = spring;
			break;
		case iTween.EaseType.easeInBounce:
			result = easeInBounce;
			break;
		case iTween.EaseType.easeOutBounce:
			result = easeOutBounce;
			break;
		case iTween.EaseType.easeInOutBounce:
			result = easeInOutBounce;
			break;
		case iTween.EaseType.easeInBack:
			result = easeInBack;
			break;
		case iTween.EaseType.easeOutBack:
			result = easeOutBack;
			break;
		case iTween.EaseType.easeInOutBack:
			result = easeInOutBack;
			break;
		default:
			Debug.LogWarning("使用できないeaseTypeです");
			break;
		}
		return result;
	}

	public static Vector3 linear(Vector3 start, Vector3 end, float value)
	{
		return Vector3.Lerp(start, end, value);
	}

	public static Vector3 spring(Vector3 start, Vector3 end, float value)
	{
		value = Mathf.Clamp01(value);
		value = (Mathf.Sin(value * (float)Math.PI * (0.2f + 2.5f * value * value * value)) * Mathf.Pow(1f - value, 2.2f) + value) * (1f + 1.2f * (1f - value));
		return start + (end - start) * value;
	}

	public static Vector3 easeInQuad(Vector3 start, Vector3 end, float value)
	{
		end -= start;
		return end * value * value + start;
	}

	public static Vector3 easeOutQuad(Vector3 start, Vector3 end, float value)
	{
		end -= start;
		return -end * value * (value - 2f) + start;
	}

	public static Vector3 easeInOutQuad(Vector3 start, Vector3 end, float value)
	{
		value /= 0.5f;
		end -= start;
		if (value < 1f)
		{
			return end / 2f * value * value + start;
		}
		value--;
		return -end / 2f * (value * (value - 2f) - 1f) + start;
	}

	public static Vector3 easeInCubic(Vector3 start, Vector3 end, float value)
	{
		end -= start;
		return end * value * value * value + start;
	}

	public static Vector3 easeOutCubic(Vector3 start, Vector3 end, float value)
	{
		value--;
		end -= start;
		return end * (value * value * value + 1f) + start;
	}

	public static Vector3 easeInOutCubic(Vector3 start, Vector3 end, float value)
	{
		value /= 0.5f;
		end -= start;
		if (value < 1f)
		{
			return end / 2f * value * value * value + start;
		}
		value -= 2f;
		return end / 2f * (value * value * value + 2f) + start;
	}

	public static Vector3 easeInQuart(Vector3 start, Vector3 end, float value)
	{
		end -= start;
		return end * value * value * value * value + start;
	}

	public static Vector3 easeOutQuart(Vector3 start, Vector3 end, float value)
	{
		value--;
		end -= start;
		return -end * (value * value * value * value - 1f) + start;
	}

	public static Vector3 easeInOutQuart(Vector3 start, Vector3 end, float value)
	{
		value /= 0.5f;
		end -= start;
		if (value < 1f)
		{
			return end / 2f * value * value * value * value + start;
		}
		value -= 2f;
		return -end / 2f * (value * value * value * value - 2f) + start;
	}

	public static Vector3 easeInQuint(Vector3 start, Vector3 end, float value)
	{
		end -= start;
		return end * value * value * value * value * value + start;
	}

	public static Vector3 easeOutQuint(Vector3 start, Vector3 end, float value)
	{
		value--;
		end -= start;
		return end * (value * value * value * value * value + 1f) + start;
	}

	public static Vector3 easeInOutQuint(Vector3 start, Vector3 end, float value)
	{
		value /= 0.5f;
		end -= start;
		if (value < 1f)
		{
			return end / 2f * value * value * value * value * value + start;
		}
		value -= 2f;
		return end / 2f * (value * value * value * value * value + 2f) + start;
	}

	public static Vector3 easeInSine(Vector3 start, Vector3 end, float value)
	{
		end -= start;
		return -end * Mathf.Cos(value / 1f * ((float)Math.PI / 2f)) + end + start;
	}

	public static Vector3 easeOutSine(Vector3 start, Vector3 end, float value)
	{
		end -= start;
		return end * Mathf.Sin(value / 1f * ((float)Math.PI / 2f)) + start;
	}

	public static Vector3 easeInOutSine(Vector3 start, Vector3 end, float value)
	{
		end -= start;
		return -end / 2f * (Mathf.Cos((float)Math.PI * value / 1f) - 1f) + start;
	}

	public static Vector3 easeInExpo(Vector3 start, Vector3 end, float value)
	{
		end -= start;
		return end * Mathf.Pow(2f, 10f * (value / 1f - 1f)) + start;
	}

	public static Vector3 easeOutExpo(Vector3 start, Vector3 end, float value)
	{
		end -= start;
		return end * (0f - Mathf.Pow(2f, -10f * value / 1f) + 1f) + start;
	}

	public static Vector3 easeInOutExpo(Vector3 start, Vector3 end, float value)
	{
		value /= 0.5f;
		end -= start;
		if (value < 1f)
		{
			return end / 2f * Mathf.Pow(2f, 10f * (value - 1f)) + start;
		}
		value--;
		return end / 2f * (0f - Mathf.Pow(2f, -10f * value) + 2f) + start;
	}

	public static Vector3 easeInCirc(Vector3 start, Vector3 end, float value)
	{
		end -= start;
		return -end * (Mathf.Sqrt(1f - value * value) - 1f) + start;
	}

	public static Vector3 easeOutCirc(Vector3 start, Vector3 end, float value)
	{
		value--;
		end -= start;
		return end * Mathf.Sqrt(1f - value * value) + start;
	}

	public static Vector3 easeInOutCirc(Vector3 start, Vector3 end, float value)
	{
		value /= 0.5f;
		end -= start;
		if (value < 1f)
		{
			return -end / 2f * (Mathf.Sqrt(1f - value * value) - 1f) + start;
		}
		value -= 2f;
		return end / 2f * (Mathf.Sqrt(1f - value * value) + 1f) + start;
	}

	public static Vector3 easeInBounce(Vector3 start, Vector3 end, float value)
	{
		end -= start;
		float num = 1f;
		return end - easeOutBounce(Vector3.zero, end, num - value) + start;
	}

	public static Vector3 easeOutBounce(Vector3 start, Vector3 end, float value)
	{
		value /= 1f;
		end -= start;
		if (value < 372f / 1023f)
		{
			return end * (7.5625f * value * value) + start;
		}
		if (value < 744f / 1023f)
		{
			value -= 558f / 1023f;
			return end * (7.5625f * value * value + 0.75f) + start;
		}
		if ((double)value < 930.0 / 1023.0)
		{
			value -= 837f / 1023f;
			return end * (7.5625f * value * value + 0.9375f) + start;
		}
		value -= 21f / 22f;
		return end * (7.5625f * value * value + 63f / 64f) + start;
	}

	public static Vector3 easeInOutBounce(Vector3 start, Vector3 end, float value)
	{
		end -= start;
		float num = 1f;
		if (value < num / 2f)
		{
			return easeInBounce(Vector3.zero, end, value * 2f) * 0.5f + start;
		}
		return easeOutBounce(Vector3.zero, end, value * 2f - num) * 0.5f + end * 0.5f + start;
	}

	public static Vector3 easeInBack(Vector3 start, Vector3 end, float value)
	{
		end -= start;
		value /= 1f;
		float num = 1.70158f;
		return end * value * value * ((num + 1f) * value - num) + start;
	}

	public static Vector3 easeOutBack(Vector3 start, Vector3 end, float value)
	{
		float num = 1.70158f;
		end -= start;
		value = value / 1f - 1f;
		return end * (value * value * ((num + 1f) * value + num) + 1f) + start;
	}

	public static Vector3 easeInOutBack(Vector3 start, Vector3 end, float value)
	{
		float num = 1.70158f;
		end -= start;
		value /= 0.5f;
		if (value < 1f)
		{
			num *= 1.525f;
			return end / 2f * (value * value * ((num + 1f) * value - num)) + start;
		}
		value -= 2f;
		num *= 1.525f;
		return end / 2f * (value * value * ((num + 1f) * value + num) + 2f) + start;
	}

	public static Vector3 punch(Vector3 amplitude, float value)
	{
		float num = 9f;
		if (value == 0f)
		{
			return Vector3.zero;
		}
		if (value == 1f)
		{
			return Vector3.zero;
		}
		float num2 = 0.3f;
		num = num2 / ((float)Math.PI * 2f) * Mathf.Asin(0f);
		return amplitude * Mathf.Pow(2f, -10f * value) * Mathf.Sin((value * 1f - num) * ((float)Math.PI * 2f) / num2);
	}

	public static float linear(float start, float end, float value)
	{
		return Mathf.Lerp(start, end, value);
	}

	public static float clerp(float start, float end, float value)
	{
		float num = 0f;
		float num2 = 360f;
		float num3 = Mathf.Abs((num2 - num) / 2f);
		float num4 = 0f;
		float num5 = 0f;
		if (end - start < 0f - num3)
		{
			num5 = (num2 - start + end) * value;
			return start + num5;
		}
		if (end - start > num3)
		{
			num5 = (0f - (num2 - end + start)) * value;
			return start + num5;
		}
		return start + (end - start) * value;
	}

	public static float spring(float start, float end, float value)
	{
		value = Mathf.Clamp01(value);
		value = (Mathf.Sin(value * (float)Math.PI * (0.2f + 2.5f * value * value * value)) * Mathf.Pow(1f - value, 2.2f) + value) * (1f + 1.2f * (1f - value));
		return start + (end - start) * value;
	}

	public static float easeInQuad(float start, float end, float value)
	{
		end -= start;
		return end * value * value + start;
	}

	public static float easeOutQuad(float start, float end, float value)
	{
		end -= start;
		return (0f - end) * value * (value - 2f) + start;
	}

	public static float easeInOutQuad(float start, float end, float value)
	{
		value /= 0.5f;
		end -= start;
		if (value < 1f)
		{
			return end / 2f * value * value + start;
		}
		value--;
		return (0f - end) / 2f * (value * (value - 2f) - 1f) + start;
	}

	public static float easeInCubic(float start, float end, float value)
	{
		end -= start;
		return end * value * value * value + start;
	}

	public static float easeOutCubic(float start, float end, float value)
	{
		value--;
		end -= start;
		return end * (value * value * value + 1f) + start;
	}

	public static float easeInOutCubic(float start, float end, float value)
	{
		value /= 0.5f;
		end -= start;
		if (value < 1f)
		{
			return end / 2f * value * value * value + start;
		}
		value -= 2f;
		return end / 2f * (value * value * value + 2f) + start;
	}

	public static float easeInQuart(float start, float end, float value)
	{
		end -= start;
		return end * value * value * value * value + start;
	}

	public static float easeOutQuart(float start, float end, float value)
	{
		value--;
		end -= start;
		return (0f - end) * (value * value * value * value - 1f) + start;
	}

	public static float easeInOutQuart(float start, float end, float value)
	{
		value /= 0.5f;
		end -= start;
		if (value < 1f)
		{
			return end / 2f * value * value * value * value + start;
		}
		value -= 2f;
		return (0f - end) / 2f * (value * value * value * value - 2f) + start;
	}

	public static float easeInQuint(float start, float end, float value)
	{
		end -= start;
		return end * value * value * value * value * value + start;
	}

	public static float easeOutQuint(float start, float end, float value)
	{
		value--;
		end -= start;
		return end * (value * value * value * value * value + 1f) + start;
	}

	public static float easeInOutQuint(float start, float end, float value)
	{
		value /= 0.5f;
		end -= start;
		if (value < 1f)
		{
			return end / 2f * value * value * value * value * value + start;
		}
		value -= 2f;
		return end / 2f * (value * value * value * value * value + 2f) + start;
	}

	public static float easeInSine(float start, float end, float value)
	{
		end -= start;
		return (0f - end) * Mathf.Cos(value / 1f * ((float)Math.PI / 2f)) + end + start;
	}

	public static float easeOutSine(float start, float end, float value)
	{
		end -= start;
		return end * Mathf.Sin(value / 1f * ((float)Math.PI / 2f)) + start;
	}

	public static float easeInOutSine(float start, float end, float value)
	{
		end -= start;
		return (0f - end) / 2f * (Mathf.Cos((float)Math.PI * value / 1f) - 1f) + start;
	}

	public static float easeInExpo(float start, float end, float value)
	{
		end -= start;
		return end * Mathf.Pow(2f, 10f * (value / 1f - 1f)) + start;
	}

	public static float easeOutExpo(float start, float end, float value)
	{
		end -= start;
		return end * (0f - Mathf.Pow(2f, -10f * value / 1f) + 1f) + start;
	}

	public static float easeInOutExpo(float start, float end, float value)
	{
		value /= 0.5f;
		end -= start;
		if (value < 1f)
		{
			return end / 2f * Mathf.Pow(2f, 10f * (value - 1f)) + start;
		}
		value--;
		return end / 2f * (0f - Mathf.Pow(2f, -10f * value) + 2f) + start;
	}

	public static float easeInCirc(float start, float end, float value)
	{
		end -= start;
		return (0f - end) * (Mathf.Sqrt(1f - value * value) - 1f) + start;
	}

	public static float easeOutCirc(float start, float end, float value)
	{
		value--;
		end -= start;
		return end * Mathf.Sqrt(1f - value * value) + start;
	}

	public static float easeInOutCirc(float start, float end, float value)
	{
		value /= 0.5f;
		end -= start;
		if (value < 1f)
		{
			return (0f - end) / 2f * (Mathf.Sqrt(1f - value * value) - 1f) + start;
		}
		value -= 2f;
		return end / 2f * (Mathf.Sqrt(1f - value * value) + 1f) + start;
	}

	public static float easeInBounce(float start, float end, float value)
	{
		end -= start;
		float num = 1f;
		return end - easeOutBounce(0f, end, num - value) + start;
	}

	public static float easeOutBounce(float start, float end, float value)
	{
		value /= 1f;
		end -= start;
		if (value < 372f / 1023f)
		{
			return end * (7.5625f * value * value) + start;
		}
		if (value < 744f / 1023f)
		{
			value -= 558f / 1023f;
			return end * (7.5625f * value * value + 0.75f) + start;
		}
		if ((double)value < 930.0 / 1023.0)
		{
			value -= 837f / 1023f;
			return end * (7.5625f * value * value + 0.9375f) + start;
		}
		value -= 21f / 22f;
		return end * (7.5625f * value * value + 63f / 64f) + start;
	}

	public static float easeInOutBounce(float start, float end, float value)
	{
		end -= start;
		float num = 1f;
		if (value < num / 2f)
		{
			return easeInBounce(0f, end, value * 2f) * 0.5f + start;
		}
		return easeOutBounce(0f, end, value * 2f - num) * 0.5f + end * 0.5f + start;
	}

	public static float easeInBack(float start, float end, float value)
	{
		end -= start;
		value /= 1f;
		float num = 1.70158f;
		return end * value * value * ((num + 1f) * value - num) + start;
	}

	public static float easeOutBack(float start, float end, float value)
	{
		float num = 1.70158f;
		end -= start;
		value = value / 1f - 1f;
		return end * (value * value * ((num + 1f) * value + num) + 1f) + start;
	}

	public static float easeInOutBack(float start, float end, float value)
	{
		float num = 1.70158f;
		end -= start;
		value /= 0.5f;
		if (value < 1f)
		{
			num *= 1.525f;
			return end / 2f * (value * value * ((num + 1f) * value - num)) + start;
		}
		value -= 2f;
		num *= 1.525f;
		return end / 2f * (value * value * ((num + 1f) * value + num) + 2f) + start;
	}

	public static float punch(float amplitude, float value)
	{
		float num = 9f;
		if (value == 0f)
		{
			return 0f;
		}
		if (value == 1f)
		{
			return 0f;
		}
		float num2 = 0.3f;
		num = num2 / ((float)Math.PI * 2f) * Mathf.Asin(0f);
		return amplitude * Mathf.Pow(2f, -10f * value) * Mathf.Sin((value * 1f - num) * ((float)Math.PI * 2f) / num2);
	}

	public static float easeInElastic(float start, float end, float value)
	{
		end -= start;
		float num = 1f;
		float num2 = num * 0.3f;
		float num3 = 0f;
		float num4 = 0f;
		if (value == 0f)
		{
			return start;
		}
		if ((value /= num) == 1f)
		{
			return start + end;
		}
		if (num4 == 0f || num4 < Mathf.Abs(end))
		{
			num4 = end;
			num3 = num2 / 4f;
		}
		else
		{
			num3 = num2 / ((float)Math.PI * 2f) * Mathf.Asin(end / num4);
		}
		return 0f - num4 * Mathf.Pow(2f, 10f * --value) * Mathf.Sin((value * num - num3) * ((float)Math.PI * 2f) / num2) + start;
	}

	public static float easeOutElastic(float start, float end, float value)
	{
		end -= start;
		float num = 1f;
		float num2 = num * 0.3f;
		float num3 = 0f;
		float num4 = 0f;
		if (value == 0f)
		{
			return start;
		}
		if ((value /= num) == 1f)
		{
			return start + end;
		}
		if (num4 == 0f || num4 < Mathf.Abs(end))
		{
			num4 = end;
			num3 = num2 / 4f;
		}
		else
		{
			num3 = num2 / ((float)Math.PI * 2f) * Mathf.Asin(end / num4);
		}
		return num4 * Mathf.Pow(2f, -10f * value) * Mathf.Sin((value * num - num3) * ((float)Math.PI * 2f) / num2) + end + start;
	}

	public static float easeInOutElastic(float start, float end, float value)
	{
		end -= start;
		float num = 1f;
		float num2 = num * 0.3f;
		float num3 = 0f;
		float num4 = 0f;
		if (value == 0f)
		{
			return start;
		}
		if ((value /= num / 2f) == 2f)
		{
			return start + end;
		}
		if (num4 == 0f || num4 < Mathf.Abs(end))
		{
			num4 = end;
			num3 = num2 / 4f;
		}
		else
		{
			num3 = num2 / ((float)Math.PI * 2f) * Mathf.Asin(end / num4);
		}
		if (value < 1f)
		{
			return -0.5f * (num4 * Mathf.Pow(2f, 10f * --value) * Mathf.Sin((value * num - num3) * ((float)Math.PI * 2f) / num2)) + start;
		}
		return num4 * Mathf.Pow(2f, -10f * --value) * Mathf.Sin((value * num - num3) * ((float)Math.PI * 2f) / num2) * 0.5f + end + start;
	}
}
