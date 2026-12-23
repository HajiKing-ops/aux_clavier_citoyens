namespace Aux_Claviers_Citoyens.Api.Results
{
    public class ServiceResult<T>
    {
        public bool IsSuccess{get; set;}
        public T? Data {get; set;}
        public string? ErrorCode {get;set;}
    }
    public class ServiceResult
    {
        public bool IsSuccess{get; set;}
        public string? ErrorCode {get;set;}
    }

}