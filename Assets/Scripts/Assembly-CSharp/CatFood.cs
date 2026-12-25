using UnityEngine;

public class CatFood : MonoBehaviour
{
	public static CatFood sInstance;

	private bool isTouched;

	private void Awake()
	{
		sInstance = this;
	}

	public void Tap()
	{
		if (!isTouched)
		{
			isTouched = true;
			TouchController.m_TouchableFlag = false;
			WebRequest.sInstance.GetCatfoodItem((CatfoodGetItemModel result) =>
			{
				UIController.OpenNekocanDialog(result);
				TouchController.m_TouchableFlag = true;
			}, () =>
			{
				isTouched = false;
				TouchController.m_TouchableFlag = true;
			});
		}
	}

	public void Remove()
	{
		ObjectManager component = base.gameObject.GetComponent<ObjectManager>();
		MapController.SetObjectType(component.m_MapId, 1, -1, component, string.Empty);
		Object.Destroy(base.gameObject);
	}
}
