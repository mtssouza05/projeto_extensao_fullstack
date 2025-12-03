namespace Wheater.API.DTOs
{
    public record ApiResponse<T>
    {
        public string Message { get; set; }
        public T Data { get; set; }
    }
}
