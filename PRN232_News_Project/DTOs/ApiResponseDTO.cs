namespace PRN232_News_Project.DTOs
{
    public class ApiResponseDTO
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
        public object? Data { get; set; }
        public List<string>? Errors { get; set; }

        public static ApiResponseDTO Success(string message = "Thao tác thành công", object? data = null)
        {
            return new ApiResponseDTO
            {
                IsSuccess = true,
                Message = message,
                Data = data
            };
        }

        public static ApiResponseDTO Failure(string message = "Thao tác thất bại", object? data = null, List<string>? errors = null)
        {
            return new ApiResponseDTO
            {
                IsSuccess = false,
                Message = message,
                Data = data,
                Errors = errors
            };
        }
    }
} 