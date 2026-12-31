namespace Aux_Claviers_Citoyens.Api.Results
{
    public class OperationResult<T>
    {
        public bool IsSuccess { get; set; }
        public T? Data { get; set; }
        public string? ErrorCode { get; set; }
    }
    public class OperationResult
    {
        public bool IsSuccess { get; set; }
        public string? ErrorCode { get; set; }
    }

}