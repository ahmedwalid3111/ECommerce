using System.Text.Json.Serialization;

namespace ECommerce.UseCases.Common
{
    public sealed record Error(string Code, string Description, ErrorType ErrorType=ErrorType.Failure)
    {
        public static Error Failure(string code="General.Failure", string description="General failure has occurred.")
            =>new Error(code, description);

        public static Error Validation(string code = "General.Validation", string description = "Validation failure has occurred.")
            => new Error(code, description, ErrorType.Validation);
        public static Error NotFound(string code = "General.NotFound", string description = "Resource not found.")
            =>new Error(code, description, ErrorType.NotFound);

        public static Error Conflict(string code = "General.Conflict", string description = "Resource conflict has occurred.")
            => new Error(code, description, ErrorType.Conflict);
        public static Error Unauthorized(string code = "General.Unauthorized", string description = "Unauthorized access has occurred.")
            => new Error(code, description, ErrorType.Unauthorized);
        public static Error Forbidden(string code = "General.Forbidden", string description = "Access forbidden.")
            => new Error(code, description, ErrorType.Forbidden);
        public static Error InvalidCredentials(string code = "General.InvalidCredentials", string description = "Invalid credentials provided.")
            => new Error(code, description, ErrorType.InvalidCredentials);



    }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ErrorType
    {
        Failure=0,
        Validation = 1,
        NotFound = 2,
        Conflict = 3,
        Unauthorized = 4,
        Forbidden = 5,
        InvalidCredentials = 6

    }
}