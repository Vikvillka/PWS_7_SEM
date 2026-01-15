using lab03.Models;
using lab03.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace lab03.Controllers
{
    [ApiController]
    [Route("/")]
    public class RpcController : ControllerBase
    {
        private readonly ISseService _sseService; 

        public RpcController(ISseService sseService) 
        {
            _sseService = sseService;
        }

        [HttpPost]
        public async Task<IActionResult> HandleRpc()
        {
            using var reader = new StreamReader(Request.Body);
            var jsonText = await reader.ReadToEndAsync();

            try
            {
                var jsonElement = JsonSerializer.Deserialize<JsonElement>(jsonText);

                if (jsonElement.ValueKind == JsonValueKind.Array)
                {
                    var batchArray = JsonSerializer.Deserialize<RpcRequest[]>(jsonText);
                    var responses = new List<RpcResponse>();
                    var processedIds = new HashSet<string>();

                    foreach (var request in batchArray!)
                    {
                        var response = await ProcessSingleRequest(request, processedIds); 
                        if (response.id != null)
                            responses.Add(response);
                    }

                    return Ok(responses);
                }
                else
                {
                    var request = JsonSerializer.Deserialize<RpcRequest>(jsonText);
                    var response = await ProcessSingleRequest(request, null); 
                    return Ok(response);
                }
            }
            catch (JsonException)
            {
                var errorResponse = new RpcResponse
                {
                    error = new RpcError { code = -32700, message = "Parse error" }
                };
                return Ok(errorResponse);
            }
        }
        private async Task<RpcResponse> ProcessSingleRequest(RpcRequest? request, HashSet<string>? processedIds)
        {
            var response = new RpcResponse { id = request?.id };

            if (request == null || request.jsonrpc != "2.0" || string.IsNullOrEmpty(request.method))
            {
                response.error = new RpcError { code = -32600, message = "Invalid Request" };
                return response;
            }

            if (processedIds != null && request.id != null)
            {
                string idString = GetIdAsString(request.id);
                if (processedIds.Contains(idString))
                {
                    response.error = new RpcError { code = -32600, message = "Duplicate ID in batch" };
                    return response;
                }
                processedIds.Add(idString);
            }

            try
            {
                if (!request.@params.HasValue)
                    throw new JsonException("Params missing");

                var paramsElement = request.@params.Value;
                object result;
                string method = request.method.ToUpper();

                if (method == "FACT")
                {
                    var factParams = JsonSerializer.Deserialize<FactorialParams>(paramsElement.GetRawText());
                    if (factParams == null)
                        throw new JsonException("Invalid factorial parameters");

                    result = CalculateFactorial(factParams.x);

          
                    await SendSseEvent(method, result, null);
                }
                else
                {
                    var mathParams = JsonSerializer.Deserialize<MathParams>(paramsElement.GetRawText());
                    if (mathParams == null)
                        throw new JsonException("Invalid math parameters");

                    result = method switch
                    {
                        "SUM" => mathParams.x + mathParams.y,
                        "SUB" => mathParams.x - mathParams.y,
                        "MUL" => mathParams.x * mathParams.y,
                        "DIV" when mathParams.y != 0 => mathParams.x / mathParams.y,
                        "DIV" when mathParams.y == 0 => throw new DivideByZeroException(),
                        _ => throw new InvalidOperationException("Method not found")
                    };

     
                    await SendSseEvent(method, result, null);
                }

                response.result = result;
            }
            catch (DivideByZeroException)
            {
                response.error = new RpcError { code = -32000, message = "Division by zero" };
     
                await SendSseEvent(request.method.ToUpper(), null, "y = 0");
            }
            catch (OverflowException)
            {
                response.error = new RpcError { code = -32000, message = "Arithmetic overflow" };
                await SendSseEvent(request.method.ToUpper(), null, "overflow");
            }
            catch (InvalidOperationException)
            {
                response.error = new RpcError { code = -32601, message = "Method not found" };
            }
            catch (JsonException)
            {
                response.error = new RpcError { code = -32602, message = "Invalid params" };
            }
            catch (Exception)
            {
                response.error = new RpcError { code = -32603, message = "Internal error" };
            }

            return response;
        }

        private async Task SendSseEvent(string method, object? result, string? error)
        {
            var sseMessage = new SseMessage { Event = method };

            if (error != null)
            {
                var errorData = new { error = error };
                sseMessage.Data = JsonSerializer.Serialize(errorData);
            }
            else
            {
                var resultData = new { result = result };
                sseMessage.Data = JsonSerializer.Serialize(resultData);
            }

            await _sseService.SendEventAsync(sseMessage);
        }

        private string GetIdAsString(object id)
        {
            return id switch
            {
                string str => str,
                int num => num.ToString(),
                long num => num.ToString(),
                double num => num.ToString(),
                bool boolean => boolean.ToString(),
                null => "null",
                _ => JsonSerializer.Serialize(id)
            };
        }

        private int CalculateFactorial(int x)
        {
            if (x < 0) throw new ArgumentException("Negative number");
            if (x > 12) throw new OverflowException();

            int result = 1;
            for (int i = 2; i <= x; i++)
            {
                checked { result *= i; }
            }
            return result;
        }
    }
}