using System.Text.Json;

namespace lab03.Models
{
    public class RpcRequest
    {
        public string? jsonrpc { get; set; }
        public string? method { get; set; }
        public JsonElement? @params { get; set; }
        public object? id { get; set; }
    }

    public class MathParams
    {
        public double x { get; set; }
        public double y { get; set; }
    }

    public class FactorialParams
    {
        public int x { get; set; }
    }

    public class RpcResponse
    {
        public string jsonrpc { get; set; } = "2.0";
        public object? result { get; set; }
        public RpcError? error { get; set; }
        public object? id { get; set; }
    }

    public class RpcError
    {
        public int code { get; set; }
        public string message { get; set; } = string.Empty;
    }
}