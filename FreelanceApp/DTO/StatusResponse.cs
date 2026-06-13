namespace FreelanceApp.DTO
{
    public class StatusResponse
    {
        public bool Status { get; set; }
        public string? Message { get; set; }


    }

    public class ValidateRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Otp { get; set; } = string.Empty;
    }
}
