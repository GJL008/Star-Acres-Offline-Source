using UnityEngine;

public class TutorialAnime_Beekeeping : TutorialAnimeBase
{
	public exSprite[] m_bee;

	private exSpriteAnimation[] m_beeA;

	private exSpriteAnimation[] m_beeB;

	private exSpriteAnimation[] m_beeC;

	public GameObject m_popup;

	public GameObject m_icon;

	public TextMesh m_counter1;

	public TextMesh m_counter2;

	public GameObject m_popupIcon;

	private exAtlas atlas;

	private int emptySprite;

	private int waitSprite;

	private int counter = 4;

	private void _SetAnimation(int i, string animeName)
	{
		string text = "bee_a_" + animeName;
		string text2 = "bee_b_" + animeName;
		string text3 = "bee_c_" + animeName;
		m_beeA[i].Play(text);
		m_beeB[i].Play(text2);
		m_beeC[i].Play(text3);
	}

	protected override void Awake()
	{
		base.Awake();
		atlas = m_bee[0].atlas;
		emptySprite = atlas.GetIndexByName("bee_box_empty");
		waitSprite = atlas.GetIndexByName("bee_box");
		int num = m_bee.Length;
		m_beeA = new exSpriteAnimation[num];
		m_beeB = new exSpriteAnimation[num];
		m_beeC = new exSpriteAnimation[num];
		for (int i = 0; i < num; i++)
		{
			Transform transform = m_bee[i].gameObject.transform;
			AddAnimalJumpTarget(m_bee[i].gameObject);
			m_beeA[i] = transform.Find("BEE_A").GetComponent<exSpriteAnimation>();
			m_beeB[i] = transform.Find("BEE_B").GetComponent<exSpriteAnimation>();
			m_beeC[i] = transform.Find("BEE_C").GetComponent<exSpriteAnimation>();
		}
	}

	protected override void ResetAnimation()
	{
		base.ResetAnimation();
		this.counter = 4;
		TextMesh counter = m_counter1;
		string text = "4";
		m_counter2.text = text;
		counter.text = text;
		m_popup.SetActive(false);
		m_icon.SetActive(false);
		for (int i = 0; i < m_beeA.Length; i++)
		{
			m_bee[i].SetSprite(atlas, emptySprite);
			m_bee[i].Commit();
			_SetAnimation(i, "hungry");
		}
		m_popupIcon.SetActive(true);
	}

	private void Action(int i)
	{
		if (i == 0)
		{
			_SetAnimation(i, "harvest");
			JumpAnimal(i);
			CreateUseItemAnimation(m_bee[i].transform.position, ItemList.ASTRAGALUS, base.transform);
			m_bee[i].SetSprite(atlas, waitSprite);
			m_bee[i].Commit();
			TextMesh counter = m_counter1;
			string text = string.Empty + --this.counter;
			m_counter2.text = text;
			counter.text = text;
		}
	}

	private void ActiveIcon()
	{
		m_icon.SetActive(true);
		m_popupIcon.SetActive(false);
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.PopUpTap);
	}
}
