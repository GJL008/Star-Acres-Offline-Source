using UnityEngine;

public class ButtonManager : MonoBehaviour
{
	public enum BtnAnimationState
	{
		NONE = -1,
		PRESSED = 0,
		RELEASED = 1,
		POPING = 2
	}

	public enum SoundType
	{
		NONE = -1,
		TAP = 0,
		CLOSE = 1,
		DECIDE = 2
	}

	public GameObject CallBackClass;

	public string MethodToInvoke;

	public string MethodToMoved;

	public string MethodToEnded;

	private float m_Deltatime;

	public bool m_AnimateFlag;

	public bool m_NonAnimFlag;

	public BtnAnimationState m_BtnAnimationState;

	public float m_ButtonSpeed = 10f;

	[SerializeField]
	private CustomButtonAction m_customAction;

	private Vector3 m_DefaultScale;

	private Vector3 m_DefaultOffset;

	private Vector3 m_TransformedScale;

	private Vector3 m_TransformedOffset;

	private OnButtonPressedDelegate MethodDelegate;

	private OnButtonTouchedDelegate OnTouchedDelegate;

	public SoundType m_SoundType;

	public bool ButtonEnable = true;

	public bool FocusOutIsReleaseFlag = true;

	private int lastFrame = -124567;

	public CustomButtonAction CustomAction
	{
		get
		{
			return m_customAction;
		}
	}

	public void SetDefaultScale(Vector3 s)
	{
		m_DefaultScale = s;
	}

	private void Start()
	{
		m_DefaultScale = base.transform.localScale;
		m_DefaultOffset = base.transform.localPosition;
	}

	private void Update()
	{
		if (m_AnimateFlag && !m_NonAnimFlag)
		{
			if (m_BtnAnimationState == BtnAnimationState.PRESSED)
			{
				Press();
			}
			else if (m_BtnAnimationState == BtnAnimationState.RELEASED)
			{
				Release();
			}
			else if (m_BtnAnimationState == BtnAnimationState.POPING)
			{
				Poping();
			}
		}
	}

	public void InvokeCallBack()
	{
		if (ButtonEnable)
		{
			if (MethodDelegate != null && (MethodToInvoke == string.Empty || MethodToInvoke == null))
			{
				MethodDelegate(this);
			}
			else if ((CallBackClass != null && MethodToInvoke != null) || MethodToInvoke != string.Empty)
			{
				CallBackClass.SendMessage(MethodToInvoke, this, SendMessageOptions.DontRequireReceiver);
			}
		}
	}

	public void OnTouchBeganCallBack()
	{
		if (lastFrame == Time.frameCount)
		{
			return;
		}
		lastFrame = Time.frameCount;
		if (!ButtonEnable)
		{
			return;
		}
		if (OnTouchedDelegate != null)
		{
			OnTouchedDelegate(this);
		}
		else if (!(MethodToInvoke == string.Empty) && CallBackClass != null)
		{
			CallBackClass.SendMessage(MethodToInvoke, this, SendMessageOptions.DontRequireReceiver);
			switch (m_SoundType)
			{
			case SoundType.CLOSE:
				EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.CommonClose);
				break;
			case SoundType.TAP:
				EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.CommonTap);
				break;
			case SoundType.DECIDE:
				EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.CommonDecide);
				break;
			case SoundType.NONE:
				break;
			default:
				EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.CommonTap);
				break;
			}
		}
	}

	public void OnTouchMoveCallBack()
	{
		if (ButtonEnable)
		{
			if (OnTouchedDelegate != null)
			{
				OnTouchedDelegate(this);
			}
			else if (!(MethodToMoved == string.Empty) && CallBackClass != null)
			{
				CallBackClass.SendMessage(MethodToMoved, this, SendMessageOptions.DontRequireReceiver);
			}
		}
	}

	public void OnTouchEndCallBack()
	{
		if (lastFrame == Time.frameCount)
		{
			return;
		}
		lastFrame = Time.frameCount;
		if (!ButtonEnable)
		{
			return;
		}
		if (OnTouchedDelegate != null)
		{
			OnTouchedDelegate(this);
		}
		else if (!(MethodToEnded == string.Empty) && CallBackClass != null)
		{
			CallBackClass.SendMessage(MethodToEnded, this, SendMessageOptions.DontRequireReceiver);
			switch (m_SoundType)
			{
			case SoundType.CLOSE:
				EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.CommonClose);
				break;
			case SoundType.TAP:
				EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.CommonTap);
				break;
			case SoundType.DECIDE:
				EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.CommonDecide);
				break;
			case SoundType.NONE:
				break;
			default:
				EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.CommonTap);
				break;
			}
		}
	}

	public void StartAnimation(string type)
	{
		m_AnimateFlag = true;
		switch (type)
		{
		case "Press":
			m_TransformedScale = new Vector3(m_DefaultScale.x * 0.9f, m_DefaultScale.y * 0.9f, 1f);
			m_BtnAnimationState = BtnAnimationState.PRESSED;
			break;
		case "Release":
			m_TransformedScale = new Vector3(m_DefaultScale.x * 0.9f, m_DefaultScale.y * 0.9f, 1f);
			m_BtnAnimationState = BtnAnimationState.RELEASED;
			break;
		case "Poping":
			m_TransformedOffset = new Vector3(m_DefaultOffset.x, m_DefaultOffset.y + 4f, 0f);
			m_BtnAnimationState = BtnAnimationState.POPING;
			break;
		}
	}

	public void Press()
	{
		m_Deltatime += Time.deltaTime * m_ButtonSpeed;
		base.transform.localScale = Vector3.Lerp(m_DefaultScale, m_TransformedScale, m_Deltatime);
		if (m_Deltatime >= 1f)
		{
			m_AnimateFlag = false;
			m_BtnAnimationState = BtnAnimationState.NONE;
		}
	}

	public void Release()
	{
		m_Deltatime -= Time.deltaTime * m_ButtonSpeed;
		base.transform.localScale = Vector3.Lerp(m_DefaultScale, m_TransformedScale, m_Deltatime);
		if (m_Deltatime <= 0f)
		{
			Finish();
		}
	}

	public void Poping()
	{
		m_Deltatime += 0.1f;
		base.transform.localPosition = Vector3.Lerp(m_DefaultOffset, m_TransformedOffset, (!(m_Deltatime < 0.5f)) ? (0.5f - (m_Deltatime - 0.5f)) : m_Deltatime);
		if (m_Deltatime >= 1f)
		{
			Finish();
		}
	}

	public void Finish()
	{
		m_AnimateFlag = false;
		m_BtnAnimationState = BtnAnimationState.NONE;
		m_Deltatime = 0f;
	}

	public void SetEnableCollider()
	{
		BoxCollider component = GetComponent<BoxCollider>();
		component.enabled = true;
	}

	public void SetDisableCollider()
	{
		BoxCollider component = GetComponent<BoxCollider>();
		component.enabled = false;
	}

	public string GetGameObjectPath(GameObject obj)
	{
		string text = "/" + obj.name;
		while (obj.transform.parent != null)
		{
			obj = obj.transform.parent.gameObject;
			text = "/" + obj.name + text;
		}
		return text;
	}
}
