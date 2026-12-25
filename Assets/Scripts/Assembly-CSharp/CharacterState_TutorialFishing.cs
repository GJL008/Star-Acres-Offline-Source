using System.Collections;
using UnityEngine;

public class CharacterState_TutorialFishing : CharacterStateBase
{
	private bool startFishing;

	private bool reset;

	private FishingLine line;

	private FishingRod rod;

	private Float fishingFloat;

	private TutorialFishingPoint point;

	private bool landing;

	public CharacterState_TutorialFishing(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.TutorialFishing, CharacterStateType.Free)
	{
	}

	public void Reset()
	{
		reset = true;
	}

	public void StartFishing()
	{
		startFishing = true;
	}

	public override IEnumerator Routine(object param, bool resumed)
	{
		point = (TutorialFishingPoint)param;
		Vector3[] routes = point.Routes;
		rod = point.rod;
		line = point.line;
		fishingFloat = point.fishingFloat;
		while (true)
		{
			rod.gameObject.SetActive(false);
			fishingFloat.gameObject.SetActive(false);
			line.gameObject.SetActive(false);
			reset = false;
			startFishing = false;
			SetPosition(routes[0]);
			character.SetBack();
			character.SetLeft();
			GotoRunningLiner(routes);
			yield return null;
			character.SetFront();
			character.SetLeft();
			animeManager.PlayLoop(CharaAnime.FishWait);
			point.rod.gameObject.SetActive(true);
			point.rod.Setup(character);
			while (!startFishing)
			{
				yield return null;
			}
			CharacterAnimeManager.CALLBACK_INFO callback = new CharacterAnimeManager.CALLBACK_INFO(5, _ThrowFloat);
			rod.Mode = FishingRod.MODE.SyncObjectAnimation;
			PlayAnimeAsync(CharaAnime.FishingStart, new CharacterAnimeManager.CALLBACK_INFO[1] { callback });
			yield return null;
			rod.Mode = FishingRod.MODE.Fixed;
			rod.FixedBend = 0f;
			animeManager.PlayLoop(CharaAnime.Fishing);
			while (!landing)
			{
				yield return null;
			}
			line.Mode = FishingLine.MODE.Dangle2To1;
			while (!reset)
			{
				yield return null;
			}
		}
	}

	private void _OnLanding()
	{
		landing = true;
	}

	private void _ThrowFloat()
	{
		fishingFloat.Reset(null);
		landing = false;
		fishingFloat.Throw(rod.GetTopPointTransform().position, point.transform.TransformPoint(point.fishingPoint), _OnLanding);
		line.Setup(character);
		line.SetBeginPoint(rod.GetTopPointTransform(), Vector3.zero);
		line.SetEndPoint(fishingFloat.transform, Vector3.zero);
		line.gameObject.SetActive(true);
		line.Mode = FishingLine.MODE.Dangle2;
	}
}
