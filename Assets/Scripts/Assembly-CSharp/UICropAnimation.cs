using UnityEngine;

public class UICropAnimation : MonoBehaviour
{
	public ItemList m_GrowItem;

	private exSprite m_ThisSprite;

	private float m_DeltaTime;

	private float m_AddTime;

	private float m_AddTimeLimit;

	private Vector3 m_UICropFirstPos;

	private Vector3 m_UICropGoalPos;

	private bool m_DisableFlag;

	private float m_RandomY;

	private Vector2 m_DefaultScale;

	private Vector2 m_GoalScale;

	private bool m_WaitAnimationFlag;

	private float m_AddTime_W;

	public LegacyParticleEmitter m_Spark1;

	public LegacyParticleEmitter m_Spark2;

	private void Start()
	{
		m_ThisSprite = GetComponent<exSprite>();
		m_UICropFirstPos = base.transform.localPosition;
		m_RandomY = Random.Range(-0.1f, 0.1f);
		m_UICropGoalPos = new Vector3(1f, m_RandomY, 0f);
		m_GoalScale = new Vector2(0.5f, 0.5f);
		m_AddTime = 0.001f;
		m_AddTimeLimit = 0.02f;
		m_WaitAnimationFlag = true;
		m_AddTime_W = 0.05f;
		if (m_Spark1 != null && PrefsAccessor.GetEasyDraw())
		{
			m_Spark1.emit = false;
			m_Spark2.emit = false;
		}
	}

	private void Update()
	{
		CropAnimation();
	}

	public void SetCropItemSprite(ItemList item)
	{
		if (m_ThisSprite == null)
		{
			m_ThisSprite = GetComponent<exSprite>();
		}
		SpriteUtility.SetItemSprite(m_ThisSprite, item);
		m_ThisSprite.LoadDynamicSprite();
		m_DefaultScale = m_ThisSprite.scale;
	}

	public void WaitAnimation()
	{
		m_DeltaTime += m_AddTime_W;
		base.transform.localPosition = Vector3.Slerp(m_UICropFirstPos, new Vector3(m_UICropFirstPos.x - 20f, m_UICropFirstPos.y - 5f, m_UICropFirstPos.z), m_DeltaTime);
		if (m_DeltaTime >= 1f)
		{
			m_DeltaTime = 0f;
			m_WaitAnimationFlag = false;
			m_UICropFirstPos = base.transform.localPosition;
		}
	}

	public void CropAnimation()
	{
		if (m_DeltaTime > 0.1f)
		{
			m_AddTime *= 1.3f;
		}
		if (m_AddTime > m_AddTimeLimit)
		{
			m_AddTime = m_AddTimeLimit;
		}
		m_DeltaTime += Time.deltaTime * 0.8f + m_AddTime;
		base.transform.localPosition = Vector3.Slerp(m_UICropFirstPos, m_UICropGoalPos, m_DeltaTime);
		m_ThisSprite.scale = Vector2.Lerp(m_DefaultScale, m_GoalScale, m_DeltaTime);
		if (m_DeltaTime > 1f && !m_DisableFlag)
		{
			m_DisableFlag = true;
			GetComponent<exSprite>().color = Color.clear;
			string animation = "StrageIconShake";
			AnimationState animationState = base.transform.parent.GetComponent<Animation>()[animation];
			if (animationState != null)
			{
				base.transform.parent.GetComponent<Animation>().Play(animation);
			}
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.BarnEnter);
		}
		else if (m_DeltaTime > 2f)
		{
			m_DeltaTime = 0f;
			DestroyThis();
		}
	}

	private void DestroyThis()
	{
		Object.Destroy(base.gameObject);
	}
}
