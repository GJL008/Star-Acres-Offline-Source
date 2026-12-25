using System;
using System.Collections.Generic;

[Serializable]
public class BaseModel<T> : IErrorResponseModel where T : BaseModel<T>
{
	public List<string> error;

	public List<string> clearCache;

	public string message;

	public Maintenance maintenance;

	public string update;

	public int id;

	public string uhkey;

	public int sd;

	public int serverDate
	{
		get
		{
			return sd;
		}
	}

	public string Serialize()
	{
		return JSONSerializer.Serialize(this as T);
	}

	public bool IsError()
	{
		return error != null && error.Count > 0;
	}

	public ErrorCode GetErrorCode()
	{
		if (IsError())
		{
			return (ErrorCode)int.Parse(error[0]);
		}
		return ErrorCode.NON_ERROR;
	}

	public string GetErrorNumber()
	{
		if (IsError())
		{
			return error[0];
		}
		return string.Empty;
	}

	public string GetErrorMessage()
	{
		if (IsError())
		{
			if (error.Count > 1)
			{
				return error[1];
			}
			return GameString.GetString("NETWORK_ERROR_FATAL");
		}
		return string.Empty;
	}

	public bool IsErrorHarmless()
	{
		if (!IsError())
		{
			return true;
		}
		ErrorCode errorCode = ErrorCode.ERR_UNKNOWN;
		int num = int.Parse(GetErrorNumber());
		if (Enum.IsDefined(typeof(ErrorCode), num))
		{
			errorCode = (ErrorCode)num;
		}
		return APIModelErrorDefinition.IsHarmlessError(errorCode);
	}

	private bool IsKnownError(ErrorCode errorCode)
	{
		return APIModelErrorDefinition.IsKnownError(GetType(), errorCode);
	}

	public void UpdateCache()
	{
		ServerDateModel serverDateModel = new ServerDateModel(serverDate);
		serverDateModel.Updated();
		UpdateCacheImpl();
	}

	protected virtual void UpdateCacheImpl()
	{
	}

	public virtual void Remove(int id)
	{
	}
}
