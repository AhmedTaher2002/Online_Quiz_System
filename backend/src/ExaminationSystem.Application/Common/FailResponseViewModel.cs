using ExaminationSystem.Domain.Enums;

namespace ExaminationSystem.Application.Common
{
    public class FailResponseViewModel<T> : ResponseViewModel<T>
    {
        public FailResponseViewModel(string message, ErrorCode errorCode)
        {
            IsSuccess = false;
            IsError = errorCode;
            Message = message;
            Data = default;
        }
    }
}
