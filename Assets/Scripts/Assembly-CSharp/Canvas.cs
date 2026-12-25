using System.Collections;
using UnityEngine;

public class Canvas : DecopartsManager
{
	public class RoutineParam
	{
		public int useFlag;

		public bool isPaintMode;

		public Vector3 entryPoint;

		public Vector3[] actionPoints;

		public int paintCount;

		public float actionTime;
	}

	[SerializeField]
	private Vector3[] entryPoints;

	[SerializeField]
	private Vector3[] m_PaintPoints;

	[SerializeField]
	private exSprite[] m_PictureSprites;

	private NonColorChange[] m_PicturesColor;

	[SerializeField]
	private float eraseTime = 1f;

	[SerializeField]
	private int paintCount;

	[SerializeField]
	private float paintTime;

	[SerializeField]
	private float appreciationTime;

	[SerializeField]
	private float limitTime = 10f;

	private int used;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(entryPoints);
	}

	public override bool IsBusy()
	{
		return used != 0;
	}

	public override bool IsAllBusy()
	{
		return IsBusy();
	}

	public override bool IsPlayingAnimation()
	{
		return IsAllBusy();
	}

	public override bool IsBusyByEntryPoint(int i)
	{
		return IsAllBusy();
	}

	protected override void Awake()
	{
		base.Awake();
		used = 0;
		m_PicturesColor = new NonColorChange[m_PictureSprites.Length];
		for (int i = 0; i < m_PictureSprites.Length; i++)
		{
			m_PicturesColor[i] = m_PictureSprites[i].gameObject.GetComponent<NonColorChange>();
		}
	}

	public void Finish(int useFlag)
	{
		used &= ~useFlag;
	}

	public void OnDecopartsMoving(int useFlag)
	{
		used &= ~useFlag;
		ErasePicture();
	}

	public void ErasePicture()
	{
		StartCoroutine(_ErasePicture());
	}

	private IEnumerator _ErasePicture()
	{
		Color[] fromColors = new Color[m_PictureSprites.Length];
		for (int index = 0; index < m_PictureSprites.Length; index++)
		{
			fromColors[index] = m_PictureSprites[index].color;
		}
		Color toColor = new Color(1f, 1f, 1f, 0f);
		float now = 0f;
		float limit = eraseTime;
		while (now < limit)
		{
			now += Time.deltaTime;
			for (int i = 0; i < m_PictureSprites.Length; i++)
			{
				Color nowColor = Color.Lerp(fromColors[i], toColor, now / limit);
				m_PictureSprites[i].color = nowColor;
				m_PicturesColor[i].m_DefaultColor = nowColor;
			}
			yield return null;
		}
		for (int j = 0; j < m_PictureSprites.Length; j++)
		{
			m_PictureSprites[j].enabled = false;
		}
		yield return null;
	}

	protected override Param IsUsable(Character chara)
	{
		if (used != 0)
		{
			return null;
		}
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < entryPoints.Length; i++)
		{
			Vector3 vector2 = RevisionTurn(entryPoints[i]);
			int num = 1 << i;
			if ((num & used) == 0 && !((vector2 - vector).sqrMagnitude > 0.2f))
			{
				used |= num;
				RoutineParam routineParam = new RoutineParam();
				routineParam.useFlag = used;
				routineParam.isPaintMode = true;
				routineParam.entryPoint = vector2;
				Vector3[] array = new Vector3[m_PaintPoints.Length];
				int num2 = 0;
				for (; i < m_PaintPoints.Length; i++)
				{
					array[i] = RevisionTurn(m_PaintPoints[i]);
				}
				routineParam.actionPoints = array;
				routineParam.paintCount = paintCount;
				routineParam.actionTime = paintTime;
				return CreateParam(CharacterState.Decoparts_Canvas, routineParam);
			}
		}
		return null;
	}

	public bool IsPainted()
	{
		exSprite[] pictureSprites = m_PictureSprites;
		foreach (exSprite exSprite2 in pictureSprites)
		{
			if (exSprite2.enabled)
			{
				return true;
			}
		}
		return false;
	}

	public void Paint(int pictureIndex, float percent)
	{
		m_PictureSprites[pictureIndex].enabled = true;
		m_PictureSprites[pictureIndex].color = new Color(1f, 1f, 1f, percent);
		m_PicturesColor[pictureIndex].m_DefaultColor = new Color(1f, 1f, 1f, percent);
	}
}
