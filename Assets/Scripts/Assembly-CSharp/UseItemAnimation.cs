using DynamicAtlas;
using UnityEngine;

public class UseItemAnimation : MonoBehaviour
{
	private float m_DeltaTime;

	private exSprite m_Sprite;

	private Vector3 m_FirstPos;

	private Vector3 m_LastPos;

	private ItemList m_Item;

	[HideInInspector]
	public float m_lastPositionY = 1f;

	private bool m_EmitterOffFlag;

	public static UseItemAnimation Instantiate(UseItemAnimation prefab, ItemList item, Vector3 pos)
	{
		UseItemAnimation useItemAnimation = Object.Instantiate(prefab, pos, Quaternion.identity) as UseItemAnimation;
		useItemAnimation.m_Item = item;
		return useItemAnimation;
	}

	private void Start()
	{
		m_Sprite = GetComponent<exSprite>();
		m_Sprite.loadAsync = true;
		m_Sprite.dynamicAtlasAutoLoad = false;
		m_Sprite.GetComponent<Renderer>().enabled = false;
		SpriteUtility.SetItemSprite(m_Sprite, m_Item);
		float orthographicSize = TouchController.sInstance.m_GameCamera.orthographicSize;
		float num = (orthographicSize - 5f) / 15f * 0.03f;
		m_Sprite.scale = new Vector2(0.015f + num, 0.015f + num);
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Seeding);
		m_FirstPos = base.transform.localPosition;
		m_LastPos = new Vector3(m_FirstPos.x, m_lastPositionY, m_FirstPos.z);
		foreach (Transform item in base.transform)
		{
			LegacyParticleEmitter component = item.GetComponent<LegacyParticleEmitter>();
			if (PrefsAccessor.GetEasyDraw() && component != null)
			{
				component.emit = false;
			}
		}
	}

	private void Update()
	{
		if (m_Sprite != null && m_Sprite.IsLoadComplete())
		{
			DynamicSpriteManager.NotifyBlitComplete(m_Sprite, m_Sprite.textureName);
			m_Sprite.GetComponent<Renderer>().enabled = true;
		}
		Animate();
	}

	private void Animate()
	{
		m_DeltaTime += Time.deltaTime * 0.8f;
		m_Sprite.scale = Vector2.Lerp(new Vector2(0.021f, 0.021f), new Vector2(0.01f, 0.01f), m_DeltaTime * 2f);
		if (m_DeltaTime > 0.7f)
		{
			m_Sprite.color = Color.Lerp(Color.white, new Color(1f, 1f, 1f, 0f), (m_DeltaTime - 0.7f) / 0.3f);
		}
		else if (m_DeltaTime > 0.3f)
		{
			UnActiveEmitter();
		}
		base.transform.localPosition = Vector3.Lerp(m_FirstPos, m_LastPos, m_DeltaTime);
		if (m_DeltaTime > 1f)
		{
			Object.Destroy(base.gameObject);
		}
	}

	private void UnActiveEmitter()
	{
		if (PrefsAccessor.GetEasyDraw() || m_EmitterOffFlag)
		{
			return;
		}
		m_EmitterOffFlag = true;
		foreach (Transform item in base.transform)
		{
			LegacyParticleEmitter component = item.GetComponent<LegacyParticleEmitter>();
			if (component != null)
			{
				component.emit = false;
			}
		}
	}
}
