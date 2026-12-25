using System.Collections.Generic;
using UnityEngine;

public class FacilityAnimationTool : MonoBehaviour
{
	public const string sign = "___turn";

	[SerializeField]
	private ProcessingFacilityManager[] facilities;

	[SerializeField]
	private List<AnimationClip> targetAnimationClip;
}
