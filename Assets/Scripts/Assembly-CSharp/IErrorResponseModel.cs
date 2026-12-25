public interface IErrorResponseModel
{
	ErrorCode GetErrorCode();

	string GetErrorNumber();

	string GetErrorMessage();

	bool IsError();

	bool IsErrorHarmless();
}
