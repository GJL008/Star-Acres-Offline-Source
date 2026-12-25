using System.Collections.Generic;
using UnityEngine;

public class FlowerBedController
{
	private static FlowerBedController m_Instance;

	[SerializeField]
	private Dictionary<int, FlowerBedModel.FlowerRecord> m_Record = new Dictionary<int, FlowerBedModel.FlowerRecord>();

	[SerializeField]
	private Dictionary<string, FlowerBedModel.FlowerRecord> m_NewRecord = new Dictionary<string, FlowerBedModel.FlowerRecord>();

	public static FlowerBedController I
	{
		get
		{
			return GetInstance();
		}
	}

	public Dictionary<int, FlowerBedModel.FlowerRecord> Record
	{
		get
		{
			return m_Record;
		}
		set
		{
			m_Record = value;
		}
	}

	public Dictionary<string, FlowerBedModel.FlowerRecord> NEW_Recoard
	{
		get
		{
			return m_NewRecord;
		}
		set
		{
			m_NewRecord = value;
		}
	}

	private FlowerBedController()
	{
	}

	private static FlowerBedController GetInstance()
	{
		if (m_Instance == null)
		{
			m_Instance = new FlowerBedController();
		}
		return m_Instance;
	}

	public void ConvertRecord()
	{
		foreach (KeyValuePair<int, FlowerBedModel.FlowerRecord> item in m_Record)
		{
			ItemList key = (ItemList)item.Key;
			if (!m_NewRecord.ContainsKey(key.ToString()))
			{
				m_NewRecord.Add(key.ToString(), item.Value);
			}
		}
		m_Record = new Dictionary<int, FlowerBedModel.FlowerRecord>();
	}

	public void AddTotalCount(ItemList item, int count = 1)
	{
		if (m_NewRecord.ContainsKey(item.ToString()))
		{
			m_NewRecord[item.ToString()].count += count;
			return;
		}
		FlowerBedModel.FlowerRecord flowerRecord = new FlowerBedModel.FlowerRecord();
		flowerRecord.count = count;
		m_NewRecord.Add(item.ToString(), flowerRecord);
	}

	public bool IsFirstGet(ItemList item)
	{
		if (m_NewRecord.ContainsKey(item.ToString()))
		{
			return m_NewRecord[item.ToString()].count == 0;
		}
		return true;
	}
}
