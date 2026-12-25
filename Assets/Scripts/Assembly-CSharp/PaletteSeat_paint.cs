using UnityEngine;

public class PaletteSeat_paint : MonoBehaviour
{
	[SerializeField]
	private float MAX_LIFETIME = 20f;

	[SerializeField]
	public Color[] m_MyColor;

	private bool[] m_ColorFlag = new bool[3];

	[SerializeField]
	public Color m_MixedColorbyRED_YELLOW;

	[SerializeField]
	public Color m_MixedColorbyRED_BLUE;

	[SerializeField]
	public Color m_MixedColorbyYELLOW_BLUE;

	private float LifeTime;

	private exSprite sprite;

	public int GetMixedColorCount()
	{
		int num = 0;
		for (int i = 0; i < m_ColorFlag.Length; i++)
		{
			if (m_ColorFlag[i])
			{
				num++;
			}
		}
		return num;
	}

	private void ExtendLifeTime()
	{
		LifeTime = MAX_LIFETIME;
	}

	public void SetFlagAndColor(int index)
	{
		Debug.Log(index);
		m_ColorFlag[index] = true;
		switch (GetMixedColorCount())
		{
		case 1:
			sprite.color = m_MyColor[index];
			break;
		case 2:
			if (m_ColorFlag[0] && m_ColorFlag[1])
			{
				sprite.color = m_MixedColorbyRED_YELLOW;
			}
			else if (m_ColorFlag[0] && m_ColorFlag[2])
			{
				sprite.color = m_MixedColorbyRED_BLUE;
			}
			else
			{
				sprite.color = m_MixedColorbyYELLOW_BLUE;
			}
			break;
		}
		ExtendLifeTime();
	}

	private void Awake()
	{
		sprite = base.gameObject.GetComponent<exSprite>();
		for (int i = 0; i < m_ColorFlag.Length; i++)
		{
			m_ColorFlag[i] = false;
		}
	}

	private void Update()
	{
		LifeTime -= Time.deltaTime;
		if (LifeTime < 0f)
		{
			for (int i = 0; i < m_ColorFlag.Length; i++)
			{
				m_ColorFlag[i] = false;
			}
			base.gameObject.SetActive(false);
		}
		else
		{
			Color color = sprite.color;
			color.a = 0.3f * Mathf.Clamp01(LifeTime / MAX_LIFETIME) + 0.7f;
			sprite.color = color;
		}
	}
}
