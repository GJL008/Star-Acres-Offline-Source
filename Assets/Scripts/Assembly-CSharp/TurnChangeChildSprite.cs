using System.Collections.Generic;
using UnityEngine;

public class TurnChangeChildSprite : MonoBehaviour
{
	[SerializeField]
	private Vector2 textureScale;

	[SerializeField]
	private Vector2 defaultOffset;

	[SerializeField]
	private Vector2 turnedOffset;

	[SerializeField]
	private string defaultTextureName;

	[SerializeField]
	private string turnedTextureName;

	[SerializeField]
	private ObjectManager objManager;

	[SerializeField]
	private bool useOffset;

	private exSprite m_Sprite;

	private exAtlas m_Atlas;

	private static Dictionary<string, int> m_CacheSpriteIndex = new Dictionary<string, int>();

	private void Awake()
	{
		m_Sprite = base.transform.GetComponent<exSprite>();
		m_Atlas = m_Sprite.atlas;
	}

	private void Start()
	{
		SetTurnChangeSprite();
	}

	private void Update()
	{
		if (!objManager.IsFixed())
		{
			SetTurnChangeSprite();
		}
	}

	private void SetSpriteFromName(string name)
	{
		int num = -1;
		SpriteUtility.SpriteInfo spriteInfo = SpriteUtility.SearchAtlas(name);
		if (spriteInfo.atlas != null)
		{
			m_Atlas = spriteInfo.atlas;
		}
		if (m_CacheSpriteIndex.ContainsKey(name))
		{
			num = m_CacheSpriteIndex[name];
		}
		else
		{
			num = m_Atlas.GetIndexByName(name);
			if (num == -1)
			{
				return;
			}
			m_CacheSpriteIndex.Add(name, num);
		}
		if (num != -1)
		{
			m_Sprite.CancelLoad();
			m_Sprite.SetSprite(m_Atlas, num);
			m_Sprite.LoadDynamicSprite();
		}
	}

	private void SetTurnChangeSprite()
	{
		m_Sprite.scale = textureScale;
		if (objManager.TurnFlag)
		{
			if (useOffset)
			{
				m_Sprite.offset = turnedOffset;
			}
			SetSpriteFromName(turnedTextureName);
		}
		else
		{
			if (useOffset)
			{
				m_Sprite.offset = defaultOffset;
			}
			SetSpriteFromName(defaultTextureName);
		}
	}
}
