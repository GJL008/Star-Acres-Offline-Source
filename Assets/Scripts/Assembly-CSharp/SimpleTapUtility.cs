using System.Collections.Generic;
using UnityEngine;

public class SimpleTapUtility
{
	public delegate void TapDelegate(GameObject obj);

	private List<Camera> cameras = new List<Camera>();

	public bool EnabledTap = true;

	private List<SimpleTapObject> touchingObject = new List<SimpleTapObject>();

	private Vector3 prevPosition = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);

	private TouchPhase prevPhase = TouchPhase.Ended;

	public event TapDelegate OnTapBegin;

	public event TapDelegate OnTapEnd;

	public void AddCamera(Camera camera)
	{
		if (!(camera == null))
		{
			cameras.Add(camera);
		}
	}

	private bool _Tap(out Vector3 outPos, out TouchPhase outPhase)
	{
		TouchPhase touchPhase = TouchPhase.Canceled;
		Vector3 vector = Vector3.zero;
		bool result = true;
		if (Input.touchCount > 0)
		{
			touchPhase = Input.GetTouch(0).phase;
			vector = Input.GetTouch(0).position;
		}
		else
		{
			result = false;
		}
		outPos = vector;
		outPhase = touchPhase;
		prevPhase = touchPhase;
		return result;
	}

	public void CheckTouch()
	{
		if (!EnabledTap)
		{
			return;
		}
		List<SimpleTapObject> list = new List<SimpleTapObject>();
		Vector3 outPos;
		TouchPhase outPhase;
		if (_Tap(out outPos, out outPhase) && outPhase != TouchPhase.Ended && outPhase != TouchPhase.Canceled)
		{
			foreach (Camera camera in cameras)
			{
				if (camera == null)
				{
					continue;
				}
				Ray ray = camera.ScreenPointToRay(outPos);
				RaycastHit[] array = Physics.RaycastAll(ray);
				foreach (RaycastHit raycastHit in array)
				{
					GameObject gameObject = raycastHit.collider.gameObject;
					SimpleTapObject component = gameObject.GetComponent<SimpleTapObject>();
					if (!(component == null))
					{
						list.Add(component);
					}
				}
			}
		}
		List<SimpleTapObject> list2 = new List<SimpleTapObject>();
		foreach (SimpleTapObject item in touchingObject)
		{
			if (!(item == null))
			{
				int num = list.IndexOf(item);
				if (num != -1)
				{
					item.Touching();
					list.RemoveAt(num);
				}
				else
				{
					item.TouchEnd();
					list2.Add(item);
				}
			}
		}
		list2.Add(null);
		foreach (SimpleTapObject item2 in list2)
		{
			touchingObject.Remove(item2);
		}
		foreach (SimpleTapObject item3 in list)
		{
			if (!(item3 == null))
			{
				item3.TouchStart();
				touchingObject.Add(item3);
			}
		}
	}
}
