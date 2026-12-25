using System.Collections.Generic;
using UnityEngine;

public class LocalCacheManager : Singleton<LocalCacheManager>
{
	private LocalCache<UserMyModel> m_My = new LocalCache<UserMyModel>("/user/my");

	private LocalCache<UserMyExtModel> m_MyExt = new LocalCache<UserMyExtModel>("/user/myext");

	public LocalCache<UserMyModel> My
	{
		get
		{
			return m_My;
		}
	}

	public LocalCache<UserMyExtModel> MyExt
	{
		get
		{
			return m_MyExt;
		}
	}

	protected override void Initialize()
	{
		Object.DontDestroyOnLoad(base.gameObject);
	}

	public void ClearAllCaches()
	{
		List<string> list = new List<string>();
		list.Add("My");
		list.Add("MyExt");
		list.Add("UserChara");
		list.Add("Equipments");
		list.Add("Items");
		list.Add("Recipes");
		list.Add("UserSettings");
		list.Add("UserHome");
		list.Add("Tips");
		list.Add("Element");
		list.Add("ElementCategories");
		List<string> list2 = list;
		list2.ForEach((string model) =>
		{
			ClearCache(model);
		});
	}

	public void ClearCache(string modelName)
	{
	}
}
