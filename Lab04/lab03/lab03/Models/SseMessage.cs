namespace lab03.Models
{
    public class SseMessage
    {
        public string Event { get; set; } = string.Empty; 
        public string Data { get; set; } = string.Empty;   
    }

    public class OperationResult
    {
        public double? Result { get; set; }
    }

    public class OperationError
    {
        public string Error { get; set; } = string.Empty;
    }
}