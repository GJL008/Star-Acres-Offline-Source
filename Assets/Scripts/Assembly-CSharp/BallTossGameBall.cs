using System.Collections;
using UnityEngine;

public class BallTossGameBall : MonoBehaviour
{
	public Bezier2 m_BallPath;

	public float m_Time;

	public void SetBezier(Bezier2 bezier)
	{
		m_BallPath = bezier;
	}

	private void OnUpdateBallPos(float t)
	{
		base.transform.localPosition = m_BallPath.GetPointAtTime(t);
		m_Time = t;
	}

	private void OnCompleteBallPos()
	{
		StartCoroutine(DeleteBall());
	}

	private IEnumerator DeleteBall()
	{
		yield return new WaitForSeconds(1f);
		base.gameObject.SetActive(false);
		Object.Destroy(base.gameObject);
	}
}
