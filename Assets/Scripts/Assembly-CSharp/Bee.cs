public class Bee : AnimalAction
{
	private exSprite m_Honey;

	private exSpriteAnimation m_Bee_A;

	private exSpriteAnimation m_Bee_B;

	private exSpriteAnimation m_Bee_C;

	protected override void Awake()
	{
		base.Awake();
		m_Honey = base.transform.Find("Honey").GetComponent<exSprite>();
		m_Bee_A = base.transform.Find("BEE_A").GetComponent<exSpriteAnimation>();
		m_Bee_B = base.transform.Find("BEE_B").GetComponent<exSpriteAnimation>();
		m_Bee_C = base.transform.Find("BEE_C").GetComponent<exSpriteAnimation>();
	}

	protected override void StartHungry()
	{
		m_Honey.gameObject.SetActive(false);
		m_Bee_A.gameObject.SetActive(true);
		m_Bee_B.gameObject.SetActive(true);
		m_Bee_C.gameObject.SetActive(true);
		m_Bee_A.Play("bee_a_hungry");
		m_Bee_B.Play("bee_b_hungry");
		m_Bee_C.Play("bee_c_hungry");
		sprite.SetSprite(sprite.atlas, sprite.atlas.GetIndexByName("bee_box_empty"));
	}

	protected override void StartWalk()
	{
		m_Honey.gameObject.SetActive(false);
		m_Bee_A.gameObject.SetActive(false);
		m_Bee_B.gameObject.SetActive(true);
		m_Bee_C.gameObject.SetActive(false);
		m_Bee_B.Play("bee_b_walk");
		sprite.SetSprite(sprite.atlas, sprite.atlas.GetIndexByName("bee_box"));
	}

	protected override void EndHungry()
	{
	}

	protected override void EndWalk()
	{
	}

	protected override void UpdateHungry()
	{
	}

	protected override void UpdateWalk()
	{
	}
}
