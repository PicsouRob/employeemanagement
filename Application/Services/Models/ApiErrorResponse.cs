namespace Application.Services.Models
{
    public class ApiErrorResponse
    {
        public string Message { get; set; } = null!;

        public bool Success { get; set; } = false;
    }
}
