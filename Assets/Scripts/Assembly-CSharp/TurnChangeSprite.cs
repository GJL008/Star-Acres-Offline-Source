using DynamicAtlas;
using UnityEngine;

public class TurnChangeSprite : MonoBehaviour
{
	[SerializeField]
	private Vector2 textureScale;

	[SerializeField]
	private string defaultTextureName;

	[SerializeField]
	private string turnedTextureName;

	private ObjectManager m_ObjManager;

	private exSprite m_Sprite;

	private exAtlas m_Atlas;

	private bool m_UpdateFlg;

	private void Awake()
	{
		m_ObjManager = base.transform.GetComponent<ObjectManager>();
		m_Sprite = base.transform.GetComponent<exSprite>();
		m_Atlas = m_Sprite.atlas;
	}

	private void Start()
	{
		if (m_ObjManager != null)
		{
			m_UpdateFlg = m_ObjManager.TurnFlag;
		}
		if (m_ObjManager.TurnFlag)
		{
			SetSpriteFromName(turnedTextureName);
		}
		else
		{
			SetSpriteFromName(defaultTextureName);
		}
	}

	private void Update()
	{
		m_Sprite.scale = textureScale;
		if (m_UpdateFlg != m_ObjManager.TurnFlag)
		{
			if (m_ObjManager.TurnFlag)
			{
				SetSpriteFromName(turnedTextureName);
			}
			else
			{
				SetSpriteFromName(defaultTextureName);
			}
			m_UpdateFlg = m_ObjManager.TurnFlag;
		}
		if (m_Sprite != null && m_Sprite.IsLoadComplete())
		{
			DynamicSpriteManager.NotifyBlitComplete(m_Sprite);
		}
	}

	private void SetSpriteFromName(string name)
	{
		m_Sprite.CancelLoad();
		SpriteUtility.SetSpriteFromName(m_Sprite, name);
		m_Sprite.LoadDynamicSprite();
	}
}
