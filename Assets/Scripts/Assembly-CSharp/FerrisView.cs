using System;
using UnityEngine;

[ExecuteInEditMode]
public class FerrisView : MonoBehaviour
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
	private float[] gondolaPositionAngle;

	[SerializeField]
	private Vector3 gondolaOffset;

	[SerializeField]
	private float gondolaZ;

	private FerrisGondola[] ferrisGondola;

	private Quaternion eyeRotate;

	[SerializeField]
	private Vector2 gondolaScale = new Vector2(0.033f, 0.033f);

	private Ferris ferris;

	public FerrisGondola[] GetGondolas()
	{
		return ferrisGondola;
	}

	private void _Initialize()
	{
		ferris = GetComponent<Ferris>();
		ferrisGondola = new FerrisGondola[gondolas.Length];
		for (int i = 0; i < gondolas.Length; i++)
		{
			ferrisGondola[i] = gondolas[i].GetComponent<FerrisGondola>();
			if (ferrisGondola[i] != null)
			{
				ferrisGondola[i].SetSpriteScale(gondolaScale);
			}
		}
		ringMeshObject.transform.localRotation = eyeRotate;
	}

	public void SetRotate(float angle)
	{
		bool flag = ferris.IsTurned();
		eyeRotate = Quaternion.Euler(30f, 0f, 0f) * ((!flag) ? Quaternion.Euler(0f, -45f, 0f) : Quaternion.Euler(0f, 45f, 0f));
		Quaternion quaternion = eyeRotate * Quaternion.AngleAxis(angle, (!flag) ? new Vector3(0f, 0f, 1f) : new Vector3(0f, 0f, -1f));
		ringMeshObject.transform.localRotation = quaternion;
		Vector3 vector = ferris.RevisionTurn(gondolaOffset) + ringMeshObject.transform.localPosition;
		for (int i = 0; i < gondolaPositionAngle.Length; i++)
		{
			ferrisGondola[i].Angle = angle + gondolaPositionAngle[i];
			float f = gondolaPositionAngle[i] * ((float)Math.PI / 180f);
			float x = Mathf.Cos(f) * ((!flag) ? ringRadius : (0f - ringRadius));
			float y = Mathf.Sin(f) * ringRadius;
			Vector3 localPosition = quaternion * new Vector3(x, y, 0f) + vector;
			localPosition.z = gondolaZ;
			gondolas[i].transform.localPosition = localPosition;
		}
	}

	private void Awake()
	{
		_Initialize();
	}
}
