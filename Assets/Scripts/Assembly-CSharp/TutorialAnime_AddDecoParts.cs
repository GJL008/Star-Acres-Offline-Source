using UnityEngine;

public class TutorialAnime_AddDecoParts : TutorialAnimeBase
{
	[SerializeField]
	private GameObject cautionTextPrefab;

	[SerializeField]
	private GameObject purchaseParticlePrefab;

	[SerializeField]
	private Transform assistButtons;

	[SerializeField]
	private Transform assistArrows;

	[SerializeField]
	private Transform decoparts;

	[SerializeField]
	private exSprite decopartsSprite;

	[SerializeField]
	private Transform hand;

	[SerializeField]
	private Transform rock;

	private Vector3 handStartPosition = Vector3.zero;

	private Vector3 decopartsStartLocalPosition = Vector3.zero;

	private Vector3 decopartsLocalPosition = Vector3.zero;

	private bool dragging;

	private bool liftAnime;

	private float m_LiftingDeltaTime;

	private Vector3 m_DefaultPosition;

	public void CreateFieldCaution()
	{
		GameObject gameObject = Object.Instantiate(cautionTextPrefab);
		gameObject.layer = LayerMask.NameToLayer("Nyanko UI");
		gameObject.transform.parent = assistButtons;
		gameObject.transform.localPosition = new Vector3(0f, 0f, -1f);
		gameObject.transform.localScale = new Vector3(45f, 45f, 1f);
		gameObject.GetComponent<FieldText>().SetParam(GameString.GetString("FIELDCAUTION4"), Color.black, -1, gameObject.transform.position);
	}

	public void CreatePurchaseParticle()
	{
	}

	protected override void Awake()
	{
		base.Awake();
		decopartsStartLocalPosition = decoparts.localPosition;
	}

	protected override void ResetAnimation()
	{
		base.ResetAnimation();
		decoparts.localPosition = decopartsStartLocalPosition;
		m_LiftingDeltaTime = 0f;
		ActiveAssistUINoPlayAnime();
	}

	public void DragStart()
	{
		Tap();
		handStartPosition = hand.localPosition;
		decopartsLocalPosition = decoparts.localPosition;
		dragging = true;
	}

	private void _SetActiveAssistUI(bool active, bool playAnime = true)
	{
		string text = "OpenPopUp";
		Animation[] array = new Animation[2]
		{
			assistArrows.GetComponent<Animation>(),
			assistButtons.GetComponent<Animation>()
		};
		Animation[] array2 = array;
		foreach (Animation animation in array2)
		{
			AnimationState animationState = animation[text];
			animationState.time = 0f;
			animationState.enabled = true;
			animation.Sample();
		}
		assistArrows.gameObject.SetActive(active);
		assistButtons.gameObject.SetActive(active);
		if (active && playAnime)
		{
			Animation[] array3 = array;
			foreach (Animation animation2 in array3)
			{
				animation2.Play();
			}
		}
	}

	public void ActiveAssistUINoPlayAnime()
	{
		_SetActiveAssistUI(true, false);
	}

	public void ActiveAssistUI()
	{
		_SetActiveAssistUI(true);
	}

	public void DeactiveAssistUI()
	{
		_SetActiveAssistUI(false);
	}

	public void TapAndSE()
	{
		Tap();
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.CommonTap);
	}

	private void Update()
	{
		if (dragging)
		{
			Vector3 vector = hand.localPosition - handStartPosition;
			Vector2 rhs = new Vector2(-0.8f, 1.6f);
			Vector2 rhs2 = new Vector2(0.8f, 1.6f);
			float num = 0.3125f;
			int num2 = Mathf.FloorToInt(Vector2.Dot(vector, rhs) * num + 0.5f);
			int num3 = Mathf.FloorToInt(Vector2.Dot(vector, rhs2) * num + 0.5f);
			vector.x = -num2 - num2 + num3 + num3;
			vector.y = num2 + num3;
			decoparts.localPosition = decopartsLocalPosition + vector;
		}
		Vector3 localPosition = decoparts.transform.localPosition;
		Vector3 localPosition2 = rock.localPosition;
		localPosition.z = (localPosition2.z = 0f);
		if (localPosition == localPosition2)
		{
			decopartsSprite.color = Color.red;
		}
		else
		{
			decopartsSprite.color = Color.white;
		}
		if (liftAnime)
		{
			LiftAnimation();
		}
	}

	public void DragStop()
	{
		UnTap();
		dragging = false;
	}

	public void ActiveLift()
	{
		m_DefaultPosition = decoparts.localPosition;
		liftAnime = true;
	}

	public void DeactiveLift()
	{
		decoparts.localPosition = m_DefaultPosition;
		decoparts.localScale = Vector3.one;
		liftAnime = false;
	}

	public void LiftAnimation()
	{
		m_LiftingDeltaTime += 0.01f;
		decoparts.localScale = Vector3.Lerp(Vector3.one, new Vector3(0.9f, 0.8f, 1f), m_LiftingDeltaTime * 2f);
		float num = ((!(m_LiftingDeltaTime * 50f % 2f < 1f)) ? 0.05f : (-0.05f));
		decoparts.localPosition = new Vector3(m_DefaultPosition.x + num, m_DefaultPosition.y, m_DefaultPosition.z);
	}
}
