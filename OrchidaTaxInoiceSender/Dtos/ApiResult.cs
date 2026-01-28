using System;
using System.Collections.Generic;
using System.Text;

namespace OrchidaTaxInoiceSender.Dtos
{
    public class ApiResult
    {
        public bool IsSuccess { get; }
        public string ErrorMessage { get; }

        private ApiResult(bool isSuccess, string errorMessage = null)
        {
            IsSuccess = isSuccess;
            ErrorMessage = errorMessage;
        }

        public static ApiResult Success()
            => new ApiResult(true);

        public static ApiResult Fail(string error)
            => new ApiResult(false, error);
    }
}