using System.Collections.Generic;
using UnityEngine;

public class LikeEffect : MonoBehaviour
{
	internal class CUpdate
	{
		public virtual bool IsChange()
		{
			return false;
		}

		public virtual void Update()
		{
		}
	}

	internal class CSpriteColorBase : CUpdate
	{
		protected exSprite m_Sprite;

		internal CSpriteColorBase(exSprite sp, Color initColor)
		{
			m_Sprite = sp;
			m_Sprite.color = initColor;
			m_Sprite.Commit();
		}
	}

	internal class CSpriteColor : CUpdate
	{
		protected exSprite m_Sprite;

		public float m_Delta = -0.5f;

		internal CSpriteColor(exSprite sp, float deadTime)
		{
			m_Sprite = sp;
			m_Delta = (0f - m_Sprite.color.a) / (deadTime * 0.8f);
		}

		public override void Update()
		{
			Color color = m_Sprite.color;
			color.a += m_Delta * Time.deltaTime;
			m_Sprite.color = color;
			m_Sprite.Commit();
		}
	}

	internal class CScaleBase : CUpdate
	{
		internal float m_InitScale;

		protected float m_DeltaScale = 10f;

		protected exSprite m_Sprite;

		internal CScaleBase(exSprite sp)
		{
			m_Sprite = sp;
		}
	}

	internal class CScaleFirst : CScaleBase
	{
		internal CScaleFirst(exSprite sp, float deadTime)
			: base(sp)
		{
			m_InitScale = 0.9f + Random.value * 0.5f;
			m_Sprite.scale = new Vector2(m_InitScale, 0f);
			m_DeltaScale = m_InitScale / (deadTime * 0.1f);
		}

		public override void Update()
		{
			Vector2 scale = m_Sprite.scale;
			scale.y += m_DeltaScale * Time.deltaTime;
			if (scale.y >= m_InitScale)
			{
				m_Sprite.scale = new Vector2(m_InitScale, m_InitScale);
				m_Sprite.Commit();
			}
			else
			{
				m_Sprite.scale = scale;
				m_Sprite.Commit();
			}
		}

		public override bool IsChange()
		{
			Vector2 scale = m_Sprite.scale;
			scale.y += m_DeltaScale * Time.deltaTime;
			return scale.y >= m_InitScale;
		}
	}

	internal class CScaleSecond : CScaleBase
	{
		private float m_GoalScale;

		internal CScaleSecond(exSprite sp, float deadTime)
			: base(sp)
		{
			m_InitScale = m_Sprite.scale.x;
			m_GoalScale = m_Sprite.scale.x * 5f;
			m_DeltaScale = (m_GoalScale - m_InitScale) / (deadTime * 0.8f);
		}

		public override void Update()
		{
			Vector2 scale = m_Sprite.scale;
			scale.x += m_DeltaScale * Time.deltaTime;
			scale.y += m_DeltaScale * Time.deltaTime;
			m_Sprite.scale = scale;
			m_Sprite.Commit();
		}
	}

	internal class CMoving : CUpdate
	{
		private float m_Speed = 600f;

		private Vector3 m_Direction;

		private Vector3 m_DeltaPos;

		private Transform m_MoveObj;

		internal CMoving(Vector3 dir, Transform movingObj)
		{
			m_MoveObj = movingObj;
			m_Direction = dir;
			m_DeltaPos = m_Direction * (m_Speed + Random.Range(-30f, 10f));
		}

		public override void Update()
		{
			Vector3 localPosition = m_MoveObj.localPosition;
			localPosition += m_DeltaPos * Time.deltaTime;
			m_MoveObj.localPosition = localPosition;
		}
	}

	public exAtlas FriendAtlas;

	[SerializeField]
	private List<Color> m_Colors;

	private Color m_InitColor = Color.white;

	private exSprite m_Sprite;

	private Vector3 m_Direction = Vector3.up;

	private float m_DeadTime = 1f;

	private float m_DeadTimer;

	private List<CUpdate> m_Update = new List<CUpdate>();

	private void Start()
	{
		if (Property.LanguageIndex != Property.LANGUAGES.JP && FriendAtlas != null)
		{
			exSprite component = GetComponent<exSprite>();
			if (component != null)
			{
				component.SetSprite(FriendAtlas, FriendAtlas.GetIndexByName("like_text_tate_en"), true);
			}
		}
		m_DeadTime = 2f + Random.value * 2f;
		m_DeadTimer = 0f;
		m_Sprite = GetComponent<exSprite>();
		SetData();
		m_Update.Add(new CSpriteColorBase(m_Sprite, m_InitColor));
		m_Update.Add(new CScaleFirst(m_Sprite, m_DeadTime));
		InitDir();
	}

	private void InitDir()
	{
		float z = Random.Range(40f, 15f);
		m_Direction = Quaternion.Euler(0f, 0f, z) * m_Direction;
		m_Direction.Normalize();
		base.transform.localRotation = Quaternion.FromToRotation(Vector3.up, m_Direction);
	}

	private void Update()
	{
		if (CheckDestroy())
		{
			return;
		}
		foreach (CUpdate item in m_Update)
		{
			item.Update();
		}
		ChangeNextState();
	}

	private bool CheckDestroy()
	{
		if (m_DeadTimer > m_DeadTime)
		{
			Object.Destroy(base.gameObject);
			return true;
		}
		m_DeadTimer += Time.deltaTime;
		return false;
	}

	private void ChangeNextState()
	{
		if (IsChange())
		{
			ChangeMovingState();
		}
	}

	private bool IsChange()
	{
		foreach (CUpdate item in m_Update)
		{
			if (item.IsChange())
			{
				return true;
			}
		}
		return false;
	}

	private void ChangeMovingState()
	{
		m_Update.Clear();
		m_Update.Add(new CSpriteColor(m_Sprite, m_DeadTime));
		m_Update.Add(new CScaleSecond(m_Sprite, m_DeadTime));
		m_Update.Add(new CMoving(m_Direction, base.transform));
	}

	private void OnDisable()
	{
		Object.Destroy(base.gameObject);
	}

	public void SetData()
	{
		if (m_Colors == null || m_Colors.Count == 0)
		{
			m_InitColor = Color.white;
			return;
		}
		int index = Random.Range(0, m_Colors.Count);
		m_InitColor = m_Colors[index];
	}
}
