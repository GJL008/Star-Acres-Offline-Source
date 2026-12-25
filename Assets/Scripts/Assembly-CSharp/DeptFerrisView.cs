using System;
using UnityEngine;

[ExecuteInEditMode]
public class DeptFerrisView : MonoBehaviour
{
	[SerializeField]
	private float ringRadius = 5f;

	[SerializeField]
	private int ringParition = 12;

	[SerializeField]
	private exAtlas ringSpriteAtlas;

	[SerializeField]
	private string ringSpriteName;

	[SerializeField]
	private GameObject ringMeshObject;

	[SerializeField]
	private GameObject[] gondolas;

	[SerializeField]
	private float gondolaRotateRadius = 4.5f;

	[SerializeField]
	private float[] gondolaPositionAngle;

	[SerializeField]
	private Vector3 gondolaOffset;

	[SerializeField]
	private float firstGondolaZ = -0.5f;

	[SerializeField]
	private float secondGondolaZ = -0.45f;

	[SerializeField]
	private float thirdGondolaZ = -0.4f;

	[SerializeField]
	private float fourthGondolaZ = -0.4f;

	[SerializeField]
	private float defaultGondolaZ = -0.3f;

	private DeptFerrisGondola[] deptFerrisGondola;

	private Quaternion eyeRotate;

	[SerializeField]
	private Vector2 gondolaScale = new Vector2(0.033f, 0.033f);

	private DeptFerris deptFerris;

	public DeptFerrisGondola[] GetGondolas()
	{
		return deptFerrisGondola;
	}

	private void _Initialize()
	{
		deptFerris = GetComponent<DeptFerris>();
		deptFerrisGondola = new DeptFerrisGondola[gondolas.Length];
		for (int i = 0; i < gondolas.Length; i++)
		{
			deptFerrisGondola[i] = gondolas[i].GetComponent<DeptFerrisGondola>();
			deptFerrisGondola[i].SetSpriteScale(gondolaScale);
		}
	}

	public void SetRotate(float angle)
	{
		bool flag = deptFerris.IsTurned();
		eyeRotate = Quaternion.Euler(30f, 0f, 0f) * ((!flag) ? Quaternion.Euler(0f, -45f, 0f) : Quaternion.Euler(0f, 45f, 0f));
		Quaternion quaternion = eyeRotate * Quaternion.AngleAxis(angle, (!flag) ? new Vector3(0f, 0f, 1f) : new Vector3(0f, 0f, -1f));
		ringMeshObject.transform.localRotation = quaternion;
		Vector3 vector = deptFerris.RevisionTurn(gondolaOffset) + ringMeshObject.transform.localPosition;
		for (int i = 0; i < gondolaPositionAngle.Length; i++)
		{
			deptFerrisGondola[i].Angle = angle + gondolaPositionAngle[i];
			float f = gondolaPositionAngle[i] * ((float)Math.PI / 180f);
			float x = Mathf.Cos(f) * ((!flag) ? gondolaRotateRadius : (0f - gondolaRotateRadius));
			float y = Mathf.Sin(f) * gondolaRotateRadius;
			Vector3 localPosition = quaternion * new Vector3(x, y, 0f) + vector;
			if (deptFerrisGondola[i].Angle >= 0f && deptFerrisGondola[i].Angle < 150f)
			{
				localPosition.z = firstGondolaZ;
			}
			else if (deptFerrisGondola[i].Angle >= 150f && deptFerrisGondola[i].Angle < 170f)
			{
				localPosition.z = secondGondolaZ;
			}
			else if (deptFerrisGondola[i].Angle >= 170f && deptFerrisGondola[i].Angle < 340f)
			{
				localPosition.z = thirdGondolaZ;
			}
			else if (deptFerrisGondola[i].Angle >= 340f && deptFerrisGondola[i].Angle < 360f)
			{
				localPosition.z = fourthGondolaZ;
			}
			else
			{
				localPosition.z = defaultGondolaZ;
			}
			gondolas[i].transform.localPosition = localPosition;
		}
	}

	private void Awake()
	{
		_Initialize();
	}
}
