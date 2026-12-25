using System.Collections;
using UnityEngine;

public class CharacterState_Explorer : CharacterStateBase
{
	private ExplorerManager explorer;

	private ExplorerTruck truck;

	public CharacterState_Explorer(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Explorer, CharacterStateType.Work)
	{
	}

	public override IEnumerator Routine(object param, bool resumed)
	{
		explorer = (ExplorerManager)param;
		truck = explorer.transform.Find("TruckParent").GetComponent<ExplorerTruck>();
		Vector3 pos = GetPosition();
		Vector3 basePosition = explorer.transform.parent.position + explorer.m_TruckParam.offset;
		Vector3 entryPosition = basePosition + explorer.m_TruckParam.entryPoint;
		Vector3 ridePosition = basePosition + explorer.m_TruckParam.ridePoint;
		Vector3 jumpPosition = basePosition + explorer.m_TruckParam.jumpPoint;
		truck.Setup(character, pos);
		if (resumed && !(explorer != null))
		{
			SetPosition(CharacterStateBase.GetPositionByMapId(194));
		}
		if (!resumed)
		{
			GotoRunning(explorer.m_EntryGrid);
			yield return null;
			GotoRunningLiner(entryPosition);
			yield return null;
		}
		else
		{
			SetNormalizePosition(entryPosition);
		}
		SetNormalizePosition(entryPosition);
		if (!resumed && explorer.m_ExplorerState != ExplorerManager.ExplorerState.EXPLORING)
		{
			RunAsyncAndBlockedResume(_FinishExploring(entryPosition));
			yield break;
		}
		animeManager.SetActiveShadow(false);
		SetLookDirection(ridePosition);
		PlayJumpMotionAsync(jumpPosition, 10.4f, 0.8f);
		yield return null;
		while (explorer.m_ExplorerState == ExplorerManager.ExplorerState.EXPLORING)
		{
			SetPosition(ridePosition);
			RunAsyncAndBlockedResume(_IntoCave());
			yield return null;
			float t = 0f;
			float time = truck.roundTime;
			while (t < time)
			{
				if (explorer.m_ExplorerState != ExplorerManager.ExplorerState.EXPLORING)
				{
					RunAsyncAndBlockedResume(_FinishExploring(entryPosition));
					yield break;
				}
				t += Time.deltaTime;
				yield return null;
			}
			RunAsyncAndBlockedResume(_OutOfCave());
			yield return null;
			truck.SetActiveSandbag(false);
		}
		if (explorer.m_ExplorerState != ExplorerManager.ExplorerState.EXPLORING)
		{
			truck.ResetParam();
		}
		SetLookDirection(entryPosition);
		pos = GetPosition();
		SetPosition(pos + truck.charaOffset);
		PlayJumpMotionAsync(entryPosition, 7.2f, 1.2f);
		yield return null;
		animeManager.SetActiveShadow(true);
		PlayAnimeAsync(CharaAnime.Glad, 2);
		yield return null;
		GotoRunning(explorer.m_EntryGrid);
		yield return null;
		explorer.IsWorkingCat = false;
	}

	private IEnumerator _FinishExploring(Vector3 pos)
	{
		truck.ResetParam();
		SetLookDirection(pos);
		SetRotate(0f);
		SetPosition(pos);
		animeManager.SetActiveShadow(true);
		PlayAnimeAsync(CharaAnime.Glad, 2);
		yield return null;
		GotoRunning(explorer.m_EntryGrid);
		yield return null;
		explorer.IsWorkingCat = false;
	}

	private IEnumerator _IntoCave()
	{
		Vector3 pos = GetPosition();
		PlayLoop(CharaAnime.TruckBegin);
		truck.PlayIntoCaveAnimation();
		float t = 0f;
		float time = truck.truckSpeed;
		Vector3 diff = truck.middlePoint - truck.startPoint;
		while (t < time / 2f)
		{
			t += Time.deltaTime;
			truck.transform.localPosition = Vector3.Lerp(truck.startPoint, truck.middlePoint, t / (time / 2f));
			SetPosition(Vector3.Lerp(pos, diff + pos, t / (time / 2f)));
			SetRotate(Mathf.LerpAngle(0f, truck.charaMaxRotate, t / (time / 2f) * truck.charaRotateCoefficient));
			yield return null;
		}
		pos = GetPosition();
		diff = truck.targetPoint - truck.middlePoint;
		while (t < time)
		{
			t += Time.deltaTime;
			truck.transform.localPosition = Vector3.Lerp(truck.middlePoint, truck.targetPoint, t / time);
			SetPosition(Vector3.Lerp(pos, diff + pos, t / time * truck.charaRotateCoefficient));
			yield return null;
		}
		yield return null;
	}

	private IEnumerator _OutOfCave()
	{
		explorer.transform.GetComponent<Animation>().Play(explorer.GetComponent<Animation>().clip.name);
		yield return new WaitForSeconds(2f);
		Vector3 pos = GetPosition();
		SetPosition(pos + explorer.m_TruckParam.middlePoint);
		pos = GetPosition();
		PlayLoop(CharaAnime.TruckEnd);
		truck.PlayOutOfCaveAnimation();
		float t = 0f;
		float speed = truck.truckSpeed;
		Vector3 diff = truck.middlePoint - truck.targetPoint;
		while (t < speed / 2f)
		{
			t += Time.deltaTime;
			truck.transform.localPosition = Vector3.Lerp(truck.targetPoint, truck.middlePoint, t / (speed / 2f));
			SetPosition(Vector3.Lerp(pos, diff + pos, t / (speed / 2f)));
			SetRotate(Mathf.LerpAngle(truck.charaMaxRotate, 0f, t / (speed / 2f) * truck.charaRotateCoefficient));
			yield return null;
		}
		SetPosition(pos + explorer.m_TruckParam.throwPoint);
		pos = GetPosition();
		explorer.transform.GetComponent<Animation>().Play(explorer.GetComponent<Animation>().clip.name + "_Off");
		yield return null;
		diff = truck.startPoint - truck.middlePoint;
		while (t < speed)
		{
			t += Time.deltaTime;
			truck.transform.localPosition = Vector3.Lerp(truck.middlePoint, truck.startPoint, t / speed);
			SetPosition(Vector3.Lerp(pos, diff + pos, t / speed * truck.charaRotateCoefficient));
			yield return null;
		}
		SetRotate(0f);
		PlayAnimeAsync(CharaAnime.TruckThrow);
		truck.PlayThrowSandbagAnimation();
		yield return null;
		if (explorer.m_ExplorerState == ExplorerManager.ExplorerState.EXPLORING)
		{
			explorer.PlaySandbagAnimation(true);
		}
		yield return null;
	}

	private void PlayJumpWithScoopMotionAsync(Vector3 toPosition, float moveSpeed = 7.2f, float jumpHeight = 3.4f)
	{
		Vector3 position = GetPosition();
		Vector3 middlePosition = (position + toPosition) * 0.5f;
		middlePosition.y = Mathf.Max(position.y, toPosition.y) + jumpHeight;
		RunAsyncAndBlockedResume(_PlayJumpMotion(position, middlePosition, toPosition, moveSpeed));
	}

	private IEnumerator _PlayJumpMotion(Vector3 fromPosition, Vector3 middlePosition, Vector3 toPosition, float moveSpeed)
	{
		Bezier2 path = new Bezier2(fromPosition, middlePosition, toPosition);
		PlayAnimeAsync(CharaAnime.Jump1);
		yield return null;
		animeManager.PlayLoop(CharaAnime.JumpWithScoop2);
		float time = path.GetLength() / moveSpeed;
		float invTime = 1f / time;
		float t = 0f;
		Transform shadowTransform = animeManager.shadow.transform;
		exSprite sprite = shadowTransform.GetComponent<exSprite>();
		bool shadowActived = shadowTransform.gameObject.activeSelf;
		bool beginShadowActived = shadowActived;
		Vector3 beginShadow = character.transform.position + CharacterStateBase.DEFAULT_SHADOW_LOCALPOSITION;
		Vector3 endShadow = beginShadow + toPosition - fromPosition;
		float r = 0.2f;
		while (t < time)
		{
			float a = Mathf.Clamp01(t * invTime);
			bool active = false;
			if (a < r)
			{
				active = true;
				sprite.color = new Color(1f, 1f, 1f, 1f - a / r);
			}
			else if (a > 1f - r)
			{
				active = true;
				sprite.color = new Color(1f, 1f, 1f, (a - 1f + r) / r);
			}
			else
			{
				active = false;
			}
			if (beginShadowActived && shadowActived != active)
			{
				shadowActived = active;
				shadowTransform.gameObject.SetActive(active);
			}
			shadowTransform.position = Vector3.Lerp(beginShadow, endShadow, a);
			SetPosition(path.GetPointAtTime(a));
			t += Time.deltaTime;
			yield return null;
		}
		sprite.color = new Color(1f, 1f, 1f, 1f);
		shadowTransform.localPosition = CharacterStateBase.DEFAULT_SHADOW_LOCALPOSITION;
		SetPosition(toPosition);
		PlayAnimeAsync(CharaAnime.Jump3);
		yield return null;
	}
}
