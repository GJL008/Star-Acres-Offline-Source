using System.Collections;
using UnityEngine;

public class ObstacleTreeManager : MonoBehaviour
{
	public exSprite m_Root;

	public exSprite m_Shadow;

	public exSprite m_ThisSprite;

	public LegacyParticleEmitter m_CloudOfDustForward;

	public LegacyParticleEmitter m_CloudOfDustBack;

	public GameObject m_StarSpawnPoint;

	public ExplorerTimber m_ExplorerTimberPrefab;

	private Pair<ItemList, int> m_Timber;

	private bool m_ChopAnimaFlag;

	private float m_ChopAnimaDeltaTime;

	private float m_ToShear;

	private float m_TurnVal;

	private float m_AttenuationVal;

	private bool m_FallsDownAnimaFlag;

	private float m_FallsDownAnimaDeltaTime;

	private float m_ToAngle;

	private bool m_OppositeFlag;

	private bool m_AlphaFlag;

	private bool m_RightFlag;

	private float m_ShakeDeltaTime;

	private Vector2 m_ShakeFromShear;

	private Vector2 m_ShakeToShear;

	private float m_ShakeRate = 10f;

	private void Start()
	{
		m_ShakeRate = 10f;
	}

	public void DestroyReserve()
	{
		MapController.SetObjectType(GetComponent<ObjectManager>().m_MapId, 1, -1004, GetComponent<ObjectManager>(), string.Empty);
		m_Timber = new Pair<ItemList, int>(ItemList.EXPLORERTIMBER, ExplorerParameterSettings.DROP_TIMBER_COUNT);
		if (m_Timber.Value > 0)
		{
			PlayerController.AddItemCount(m_Timber.Key, m_Timber.Value);
		}
	}

	private void Update()
	{
		if (m_ChopAnimaFlag)
		{
			ChopAction();
			if (m_ChopAnimaDeltaTime > 1f)
			{
				m_ChopAnimaDeltaTime = 1f;
			}
			if (m_ChopAnimaDeltaTime == 1f)
			{
				m_ChopAnimaDeltaTime = 0f;
				m_TurnVal *= -1f;
				m_ToShear *= m_AttenuationVal;
				if (m_ToShear < 0.01f)
				{
					m_ChopAnimaFlag = false;
					m_ThisSprite.shear = new Vector2(0f, 0f);
				}
			}
		}
		if (m_FallsDownAnimaFlag)
		{
			m_FallsDownAnimaDeltaTime += Time.deltaTime * m_AttenuationVal;
			if (m_FallsDownAnimaDeltaTime > 0.1f && !m_CloudOfDustForward.emit)
			{
				m_CloudOfDustForward.emit = true;
				m_CloudOfDustBack.emit = true;
			}
			if (m_FallsDownAnimaDeltaTime > 0.6f)
			{
				m_CloudOfDustForward.gameObject.SetActive(true);
				m_CloudOfDustBack.gameObject.SetActive(true);
			}
			if (m_FallsDownAnimaDeltaTime > 1f)
			{
				m_FallsDownAnimaDeltaTime = 1f;
			}
			FallsDownAction();
			if (m_FallsDownAnimaDeltaTime == 1f)
			{
				m_FallsDownAnimaDeltaTime = 0f;
				m_FallsDownAnimaFlag = false;
				StartCoroutine(CreateExpStar());
				m_CloudOfDustForward.emit = false;
				m_CloudOfDustBack.emit = false;
				int num = 0;
				ObjectManager component = GetComponent<ObjectManager>();
				if (component != null)
				{
					num = component.m_MapId;
					MapController.SetObjectType(num, 1, -1, component, string.Empty);
				}
				if (m_Timber.Value > 0)
				{
					StartCoroutine(_AutoGetTimberAnimation(m_Timber));
				}
				StartCoroutine(Destroy());
			}
		}
		if (m_AlphaFlag)
		{
			AlphaAttenuation();
		}
	}

	public void SetChopAction()
	{
		m_ChopAnimaDeltaTime = 0f;
		m_ToShear = 0.02f;
		m_TurnVal = 1f;
		m_AttenuationVal = 0.9f;
		m_ChopAnimaFlag = true;
	}

	private void ChopAction()
	{
		m_ChopAnimaDeltaTime += Time.deltaTime * 100f;
		m_ThisSprite.shear = new Vector2(Mathf.Lerp(m_ThisSprite.shear.x, m_ToShear * m_TurnVal, m_ChopAnimaDeltaTime), m_ThisSprite.shear.y);
	}

	public void SetFallsDownAction(bool oppositeFlag)
	{
		m_OppositeFlag = oppositeFlag;
		m_FallsDownAnimaFlag = true;
		m_AttenuationVal = 0.05f;
		if (oppositeFlag)
		{
			m_ToAngle = 80f;
		}
		else
		{
			m_ToAngle = -80f;
		}
	}

	private void FallsDownAction()
	{
		m_ThisSprite.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(m_ThisSprite.transform.localRotation.z, m_ToAngle, m_FallsDownAnimaDeltaTime));
		m_Root.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
		m_Shadow.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
		m_AttenuationVal *= 1.1f;
	}

	private void AlphaAttenuation()
	{
		m_ThisSprite.color = new Color(m_ThisSprite.color.r, m_ThisSprite.color.g, m_ThisSprite.color.b, Mathf.Lerp(m_ThisSprite.color.a, 0f, 0.1f));
		m_Root.color = new Color(m_ThisSprite.color.r, m_ThisSprite.color.g, m_ThisSprite.color.b, Mathf.Lerp(m_ThisSprite.color.a, 0f, 0.1f));
		m_Shadow.color = new Color(m_ThisSprite.color.r, m_ThisSprite.color.g, m_ThisSprite.color.b, Mathf.Lerp(m_ThisSprite.color.a, 0f, 0.1f));
		if (m_ThisSprite.color.a < 0.01f)
		{
			Object.Destroy(base.gameObject);
		}
	}

	private IEnumerator CreateExpStar()
	{
		for (int i = 0; i < 5; i++)
		{
			yield return new WaitForSeconds(0.1f);
			GameController.CreateExpStar(m_StarSpawnPoint, ItemList.TREE1);
		}
	}

	private IEnumerator Destroy()
	{
		yield return new WaitForSeconds(1f);
		m_AlphaFlag = true;
	}

	private void ShakeAnimation()
	{
		m_ThisSprite.shear = Vector2.Lerp(m_ShakeFromShear, m_ShakeToShear, m_ShakeDeltaTime);
	}

	private IEnumerator _AutoGetTimberAnimation(Pair<ItemList, int> timber)
	{
		ExplorerTimber obj = Object.Instantiate(m_ExplorerTimberPrefab);
		obj.transform.position = base.transform.position;
		obj.transform.localScale = Vector3.one;
		obj.gameObject.SetActive(true);
		obj.SetItem(timber.Key, timber.Value);
		obj.StartToShutterAnimation(timber);
		yield return new WaitForSeconds(0.2f);
	}
}
