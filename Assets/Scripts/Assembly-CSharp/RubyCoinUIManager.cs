using UnityEngine;

public class RubyCoinUIManager : MonoBehaviour
{
	private enum UIParam
	{
		NONE = -1,
		OPEN = 0,
		WAIT = 1,
		CLOSE = 2
	}

	public Transform m_RubyObj;

	public Transform m_CoinObj;

	private UIParam m_UIParam = UIParam.NONE;

	private Vector3 m_ClosedRubyObjPos;

	private Vector3 m_ClosedCoinObjPos;

	private float m_OpenDeltatime;

	private float m_CloseDeltaTime;

	private void Start()
	{
		m_ClosedRubyObjPos = m_RubyObj.localPosition;
		m_ClosedCoinObjPos = m_CoinObj.localPosition;
		m_RubyObj.localPosition = new Vector3(m_ClosedRubyObjPos.x - 270f, m_ClosedRubyObjPos.y, m_ClosedRubyObjPos.z);
		m_CoinObj.localPosition = new Vector3(m_ClosedCoinObjPos.x - 270f, m_ClosedCoinObjPos.y, m_ClosedCoinObjPos.z);
		m_UIParam = UIParam.WAIT;
	}

	private void Update()
	{
		switch (m_UIParam)
		{
		case UIParam.OPEN:
			OpenAnimation();
			break;
		case UIParam.WAIT:
			break;
		case UIParam.CLOSE:
			CloseAnimation();
			break;
		}
	}

	public void SwitchParam()
	{
		UIParam uIParam = m_UIParam;
		if (uIParam == UIParam.OPEN || uIParam == UIParam.WAIT)
		{
			m_UIParam = UIParam.CLOSE;
		}
		else
		{
			m_UIParam = UIParam.OPEN;
		}
	}

	private void OpenAnimation()
	{
		m_OpenDeltatime += 0.2f;
		m_RubyObj.localPosition = Vector3.Lerp(m_ClosedRubyObjPos, new Vector3(m_ClosedRubyObjPos.x - 270f, m_ClosedRubyObjPos.y, m_ClosedRubyObjPos.z), m_OpenDeltatime);
		m_CoinObj.localPosition = Vector3.Lerp(m_ClosedCoinObjPos, new Vector3(m_ClosedCoinObjPos.x - 270f, m_ClosedCoinObjPos.y, m_ClosedCoinObjPos.z), m_OpenDeltatime - 0.5f);
		if (m_OpenDeltatime >= 1.5f)
		{
			m_UIParam = UIParam.WAIT;
			m_OpenDeltatime = 0f;
		}
	}

	private void CloseAnimation()
	{
		m_CloseDeltaTime += 0.2f;
		m_RubyObj.localPosition = Vector3.Lerp(new Vector3(m_ClosedRubyObjPos.x - 270f, m_ClosedRubyObjPos.y, m_ClosedRubyObjPos.z), m_ClosedRubyObjPos, m_CloseDeltaTime);
		m_CoinObj.localPosition = Vector3.Lerp(new Vector3(m_ClosedCoinObjPos.x - 270f, m_ClosedCoinObjPos.y, m_ClosedCoinObjPos.z), m_ClosedCoinObjPos, m_CloseDeltaTime - 0.5f);
		if (m_CloseDeltaTime >= 1.5f)
		{
			m_UIParam = UIParam.NONE;
			m_CloseDeltaTime = 0f;
		}
	}
}
