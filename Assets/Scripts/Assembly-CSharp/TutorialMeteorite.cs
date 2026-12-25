using System.Collections;
using UnityEngine;

public class TutorialMeteorite : MonoBehaviour
{
	public float m_AnimationTime = 5f;

	[SerializeField]
	private GameObject m_RockObject;

	[SerializeField]
	private GameObject m_SmokeParticle;

	[SerializeField]
	private LegacyParticleEmitter m_GusParticle;

	[SerializeField]
	private LegacyParticleEmitter m_CenterParticle;

	[SerializeField]
	private int[] m_RockMapIDs;

	[SerializeField]
	private int[] m_SmokeMapIDs;

	[SerializeField]
	private float m_ToStarTime;

	[SerializeField]
	private float m_WaitSmokeTime;

	public void StartAnimation()
	{
		StartCoroutine(_Animation());
	}

	public float GetAnimationTime()
	{
		return m_AnimationTime;
	}

	private IEnumerator _Animation()
	{
		float deltaTime = 0f;
		float limitTime = m_ToStarTime;
		m_GusParticle.emit = true;
		m_CenterParticle.emit = true;
		Vector3 fromPos = base.transform.localPosition;
		Vector3 _starPos = MapController.GetPositionByMapID(m_RockMapIDs[0]);
		Vector3 toPos = new Vector3(_starPos.x, _starPos.y, _starPos.y - 1f);
		while (deltaTime < limitTime)
		{
			deltaTime += Time.deltaTime;
			base.transform.localPosition = Vector3.Lerp(fromPos, toPos, deltaTime / limitTime);
			yield return null;
		}
		m_GusParticle.emit = false;
		m_CenterParticle.emit = false;
		OneShotSmokeParticle();
		yield return new WaitForSeconds(m_WaitSmokeTime);
		GenerateRock();
		yield return new WaitForSeconds(m_WaitSmokeTime);
	}

	private void GenerateRock()
	{
		string prefabName = ItemList.ROCK.ToString();
		GameObject itemPrefab = GameController.sInstance.GetItemPrefab(prefabName);
		for (int i = 0; i < m_RockMapIDs.Length; i++)
		{
			GameObject gameObject = Object.Instantiate(itemPrefab);
			gameObject.transform.name = gameObject.transform.name.Replace("(Clone)", string.Empty);
			int num = m_RockMapIDs[i];
			gameObject.transform.parent = GameObject.Find("Game").transform.Find("RockBox");
			ObjectManager component = gameObject.GetComponent<ObjectManager>();
			if (component != null)
			{
				component.m_MapId = num;
				component.m_Item = ItemList.ROCK;
				component.m_ObjectType = 38;
				component.m_OldMapId = -1;
				component.SetOnMap(num);
				MapController.SetEmptyMapId();
			}
			gameObject.GetComponent<MeshCollider>().enabled = false;
		}
	}

	private void OneShotSmokeParticle()
	{
		for (int i = 0; i < m_SmokeMapIDs.Length; i++)
		{
			GameObject gameObject = Object.Instantiate(m_SmokeParticle);
			gameObject.transform.position = MapController.GetPositionByMapID(m_SmokeMapIDs[i]);
			OneShot component = gameObject.GetComponent<OneShot>();
			if (component != null)
			{
				component.SetOneShot(1.8f);
			}
		}
	}
}
