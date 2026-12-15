using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneClickWebAndApi.Responses
{
    public class ApiResponse<T>
    {
        public string Message { get; set; }
        public int Status { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public T Data { get; set; }

        public static ApiResponse<T> Ok(T data, string message = null, int status = 200)
        {
            return new ApiResponse<T>
            {
                Data = data,
                Message = message,
                Status = status
            };
        }
        public static ApiResponse<T> Ok(string message = null, int status = 200)
        {
            return new ApiResponse<T>
            {
                Message = message,
                Status = status
            };
        }
        public static ApiResponse<T> Fail(string message, int status)
        {
            return new ApiResponse<T>
            {
                Message = message,
                Data = default(T),
                Status = status
            };
        }
    }
}
