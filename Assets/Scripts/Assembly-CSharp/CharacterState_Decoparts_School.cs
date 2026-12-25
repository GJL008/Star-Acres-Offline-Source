using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterState_Decoparts_School : CharacterState_DecopartsBase
{
	private Vector3 defaultPosition = Vector3.zero;

	private School.RoutineParam routineParam;

	public CharacterState_Decoparts_School(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_School)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((School)decoparts).Finish(routineParam.pointIndex);
		}
		RestoreShadow();
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		SetPosition(decoparts.transform.localPosition + routineParam.entryPoint);
		if (decoparts != null)
		{
			decoparts.transform.localScale = Vector3.one;
			decoparts.transform.localRotation = Quaternion.Euler(Vector3.zero);
			((School)decoparts).Finish();
		}
		RestoreShadow();
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		routineParam = (School.RoutineParam)param_;
		School school = (School)decoparts;
		defaultPosition = GetPosition();
		Vector3 entryPosition = decoparts.transform.localPosition + routineParam.entryPoint;
		List<Vector3> inPositions = new List<Vector3>();
		Vector3[] inPoints = routineParam.inPoints;
		foreach (Vector3 pos in inPoints)
		{
			inPositions.Add(decoparts.transform.localPosition + pos);
		}
		List<Vector3> outPositions = new List<Vector3>();
		Vector3[] outPoints = routineParam.outPoints;
		foreach (Vector3 pos2 in outPoints)
		{
			outPositions.Add(decoparts.transform.localPosition + pos2);
		}
		Vector3 actionWaitPosition = decoparts.transform.localPosition + routineParam.actionWaitPoint;
		Vector3 actionPosition = decoparts.transform.localPosition + routineParam.actionPoint;
		Vector3 exitPosition = decoparts.transform.localPosition + routineParam.exitPoint;
		school.OpenDoor();
		foreach (Vector3 position in inPositions)
		{
			GotoRunningLinerNoNormalize(position);
			yield return null;
		}
		school.CloseDoor();
		yield return null;
		PlayLoop(CharaAnime.Wait);
		float t_time = 0f;
		while (t_time < 1f)
		{
			t_time += Time.deltaTime;
			yield return null;
		}
		SetPosition(actionWaitPosition);
		SetLookDirection(actionPosition);
		t_time = 0f;
		while (t_time < 0.5f)
		{
			t_time += Time.deltaTime;
			yield return null;
		}
		GotoRunningLinerNoNormalize(actionPosition);
		school.OpenWindow();
		yield return null;
		SetDirection();
		character.SetFront();
		if (routineParam.anime.Equals(CharaAnime.Turn))
		{
			float actionTime = 3f;
			PlayLoop(CharaAnime.Wait);
			float t_wait = 0f;
			while (actionTime > t_wait)
			{
				t_wait += Time.deltaTime;
				yield return null;
			}
			PlayAnimeAsync(repeat: Random.Range(4, 8), anime: routineParam.anime);
			yield return null;
			actionTime = 3f;
			PlayLoop(CharaAnime.Wait);
			t_wait = 0f;
			while (actionTime > t_wait)
			{
				t_wait += Time.deltaTime;
				yield return null;
			}
			yield return null;
		}
		else
		{
			float actionTime2 = Random.Range(routineParam.minActionTime, routineParam.maxActionTime);
			PlayLoop(routineParam.anime);
			float t_wait2 = 0f;
			while (actionTime2 > t_wait2)
			{
				t_wait2 += Time.deltaTime;
				yield return null;
			}
			PlayLoop(CharaAnime.Wait);
			t_wait2 = 0f;
			while (1f > t_wait2)
			{
				t_wait2 += Time.deltaTime;
				yield return null;
			}
			yield return null;
		}
		SetLookDirection(actionWaitPosition);
		GotoRunningLinerNoNormalize(actionWaitPosition);
		yield return null;
		school.CloseWindow();
		yield return null;
		school.OpenDoor();
		yield return null;
		PlayLoop(CharaAnime.Wait);
		SetPosition(outPositions[0]);
		t_time = 0f;
		while (t_time < 1f)
		{
			t_time += Time.deltaTime;
			yield return null;
		}
		for (int k = 1; k < outPositions.Count; k++)
		{
			SetLookDirection(outPositions[k]);
			GotoRunningLinerNoNormalize(outPositions[k]);
			yield return null;
		}
		school.CloseDoor();
		yield return null;
		SetLookDirection(exitPosition);
		GotoRunningLinerNoNormalize(exitPosition);
		yield return null;
	}
}
