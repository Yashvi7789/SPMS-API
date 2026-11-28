namespace SPMSAPI.GenericResponce
{
    
    public class ResponseResult<T>
    {
        public T? Data { get; set; }
        public string? Message { get; set; }
        public bool Status { get; set; }
        public int StatusCode { get; set; }

        public static ResponseResult<T> Success(T? data, string message, int statusCode) =>
            new()
            {
                Status = true,
                Data = data,
                Message = message,
                StatusCode = statusCode,
            };

        public static ResponseResult<T> Failure(T? data, string message, int statusCode) =>
            new()
            {
                Status = false,
                Data = data,
                Message = message,
                StatusCode = statusCode,
            };
    }
}
