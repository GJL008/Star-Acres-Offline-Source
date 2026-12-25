using System.Collections;
using Nyanko;
using UnityEngine;

public class LocationManager : Singleton<LocationManager>
{
	public enum STATUS
	{
		NONE = -1,
		ACQUIRING = 0,
		TIME_OUT = 1,
		FAILED = 2,
		COMPLETE = 3
	}

	private const int time_out_secound = 30;

	private const float desiredAccuracyInMeters = 50f;

	[SerializeField]
	private STATUS m_CurrentStatus = STATUS.NONE;

	[SerializeField]
	private double m_Latitude;

	[SerializeField]
	private double m_Longitude;

	public STATUS CurrentStatus
	{
		get
		{
			return m_CurrentStatus;
		}
		private set
		{
			m_CurrentStatus = value;
		}
	}

	public double Latitude
	{
		get
		{
			return m_Latitude;
		}
		private set
		{
			m_Latitude = value;
		}
	}

	public double Longitude
	{
		get
		{
			return m_Longitude;
		}
		private set
		{
			m_Longitude = value;
		}
	}

	protected override void Initialize()
	{
	}

	private void Start()
	{
		Object.DontDestroyOnLoad(base.gameObject);
	}

	public void InitStatus()
	{
		CurrentStatus = STATUS.NONE;
	}

	public IEnumerator StartAcquiringLocation()
	{
		Latitude = 0.0;
		Longitude = 0.0;
		CurrentStatus = STATUS.FAILED;
		yield break;
	}

	public YieldInstruction IsCompleted()
	{
		return StartCoroutine(WaitCompleteAcquringLocation());
	}

	private IEnumerator WaitCompleteAcquringLocation()
	{
		while (CurrentStatus == STATUS.ACQUIRING)
		{
			yield return new WaitForSeconds(1f);
		}
	}

	public string GenerateLocationDataHash()
	{
		return MD5.GenerateHash(Latitude.ToString() + Longitude);
	}

	public void LocationChanged(string jsonString)
	{
		if (jsonString != null)
		{
			LocationDataModel locationDataModel = Nyanko.JSONSerializer.Deserialize<LocationDataModel>(jsonString);
			double latitude = double.Parse(locationDataModel.lat);
			double longitude = double.Parse(locationDataModel.lon);
			Singleton<LocationManager>.I.Latitude = latitude;
			Singleton<LocationManager>.I.Longitude = longitude;
			Singleton<LocationManager>.I.CurrentStatus = STATUS.COMPLETE;
		}
	}

	public void LocationUpdateFailed(string jsonString)
	{
		Singleton<LocationManager>.I.CurrentStatus = STATUS.FAILED;
	}

	public static void StartLocationUpdate()
	{
		if (Property.release)
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass(Property.BundleIdentifier + ".AppHelper");
			if (androidJavaClass != null)
			{
				androidJavaClass.CallStatic("startLocationUpdate");
			}
		}
	}

	public static void StopLocationUpdate()
	{
		if (Property.release)
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass(Property.BundleIdentifier + ".AppHelper");
			if (androidJavaClass != null)
			{
				androidJavaClass.CallStatic("stopLocationUpdate");
			}
		}
	}
}
