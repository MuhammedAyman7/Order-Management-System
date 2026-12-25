using OMS_Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS_Application.Common
{
    public class ResultResponse<T>
    {
        public AppStatusCodesEnum StatusCode { get; set; }
        public string? Message { get; set; }
        public T? Data { get; set; }
        public List<string>? Errors { get; set; }

        public static ResultResponse<T> Success (T data)
        { 
        
            return new ResultResponse<T>
            {

                Data = data,
                StatusCode = AppStatusCodesEnum.Success
            };

        }    

        public static ResultResponse<T> NotFound(string message)
        {

            return new ResultResponse<T>
            {
                Message = message,
                StatusCode = AppStatusCodesEnum.NotFound
            };
        }

        public static ResultResponse<T> InvalidData(string message)
        {
            return new ResultResponse<T>
            {
                Message = message,
                StatusCode = AppStatusCodesEnum.InvalidData
            };
        }

        public static ResultResponse<T> Conflict(string message)
        {
            return new ResultResponse<T>
            {
                Message = message,
                StatusCode = AppStatusCodesEnum.Conflict
            };
        }

    }
}
