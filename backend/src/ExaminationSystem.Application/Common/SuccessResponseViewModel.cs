using ExaminationSystem.Domain.Enums;

namespace ExaminationSystem.Application.Common
{
    public class SuccessResponseViewModel<T>:ResponseViewModel<T>
    {
        public SuccessResponseViewModel(T data) { 
            Data= data;
            IsError = ErrorCode.NoError;
            IsSuccess = true;
            Message = "";
        }
    }
}
