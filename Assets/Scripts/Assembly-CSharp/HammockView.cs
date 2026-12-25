using UnityEngine;

[ExecuteInEditMode]
public class HammockView : MonoBehaviour
{
	[SerializeField]
	public GameObject net;

	[SerializeField]
	private BalancoCord[] frontCords;

	[SerializeField]
	private BalancoCord[] backCords;

	public Vector3 frontAnchor;

	public Vector3 backAnchor;

	public Vector3[] frontCordAnchor;

	public Vector3[] backCordAnchor;

	private DecopartsManager decoparts;

	private float netZ;

	private void Start()
	{
		decoparts = GetComponent<DecopartsManager>();
		netZ = net.transform.localPosition.z;
		SetCordPosition();
	}

	public void SetHammockNetPositoin(Vector3 offset)
	{
		offset.z = netZ;
		net.transform.localPosition = offset;
		SetCordPosition();
	}

	public void SetCordPosition()
	{
		Transform transform = net.transform;
		Vector3 localPosition = transform.localPosition;
		for (int i = 0; i < frontCords.Length; i++)
		{
			frontCords[i].SetPoint(decoparts.RevisionTurn(frontCordAnchor[i]) + localPosition, decoparts.RevisionTurn(frontAnchor));
		}
		for (int j = 0; j < backCords.Length; j++)
		{
			backCords[j].SetPoint(decoparts.RevisionTurn(backCordAnchor[j]) + localPosition, decoparts.RevisionTurn(backAnchor));
		}
	}
}
