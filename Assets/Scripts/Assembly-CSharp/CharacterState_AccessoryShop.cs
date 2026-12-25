using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterState_AccessoryShop : CharacterStateBase
{
	private AmuseBuildingManager m_Amuse;

	private Transform m_AmuseTransform;

	private ObjectManager m_ObjManager;

	private Vector3 m_EntryPoint;

	private Vector3 m_ThreshouldPoint;

	private Vector3 m_WorkPoint;

	private Vector3 facilityOffset = Vector3.zero;

	public CharacterState_AccessoryShop(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.AccessoryShop, CharacterStateType.Work)
	{
	}

	private Vector3 _GetFacilityPosition()
	{
		return m_AmuseTransform.localPosition + facilityOffset;
	}

	private Vector3 _GetWorkPosition()
	{
		Vector3 localPosition = m_AmuseTransform.localPosition;
		return localPosition + Vector3.Scale(m_AmuseTransform.localScale, m_Amuse.m_WorkPoint.localPosition) + facilityOffset;
	}

	public override IEnumerator Routine(object param, bool resumed)
	{
		GameObject obj = (GameObject)param;
		m_Amuse = obj.GetComponent<AmuseBuildingManager>();
		m_AmuseTransform = m_Amuse.transform;
		m_ObjManager = obj.GetComponent<ObjectManager>();
		Vector3 basePosition = m_Amuse.transform.localPosition;
		m_EntryPoint = basePosition + m_Amuse.m_EntryPoint.localPosition;
		m_ThreshouldPoint = basePosition + m_Amuse.m_ThreshouldPoint.localPosition;
		m_WorkPoint = basePosition + m_Amuse.m_WorkPoint.localPosition;
		SetPosition(m_WorkPoint);
		yield return null;
		m_Amuse.CloseDoor();
		PlayLoop(CharaAnime.Wait);
		while (UIController.sInstance.NamePlate.gameObject.activeSelf)
		{
			yield return null;
		}
		DialogBase dialogAccessoryShop = UIController.GetDialog<AccessoryShopDialog>("DialogAccessoryShop");
		while (Singleton<DialogManager>.I.HasOpenedDialog(dialogAccessoryShop) || Singleton<DialogManager>.I.IsShowingDialog())
		{
			yield return null;
		}
		m_Amuse.OpenDoor();
		GotoRunningLinerNoNormalize(m_ThreshouldPoint);
		yield return null;
		GotoRunningLinerNoNormalize(m_EntryPoint);
		yield return null;
		m_Amuse.CloseDoor();
		if (character.m_AccessoryManager.HasSpecialMotion())
		{
			List<WearAccessoryInfo> specialMotions = character.m_AccessoryManager.GetSpecialMotions();
			WearAccessoryInfo targetMotion = specialMotions[Random.Range(0, specialMotions.Count)];
			if (targetMotion.SpecialMotion == CharaAnime.CatPlay)
			{
				PlaySleep(targetMotion.SpecialMotion, Random.Range(2, 3));
			}
			else
			{
				if (targetMotion.SpecialMotion == CharaAnime.RainCoat)
				{
					animeManager.SetToolColor(CharaAnime.RainCoat, "RAINCOAT0", targetMotion.SpecialMotionColor);
				}
				PlayAnimeAsync(targetMotion.SpecialMotion);
			}
			yield return null;
		}
		else
		{
			PlayAnimeAsync(CharaAnime.Glad);
			yield return null;
		}
	}

	private bool _IsTurned()
	{
		return m_ObjManager.TurnFlag;
	}

	private Vector3 RevisionTurn(Vector3 p)
	{
		if (_IsTurned())
		{
			p.x = 0f - p.x;
		}
		return p;
	}
}
