using Grpc.Net.Client;
using GrpcMath;

var channel = GrpcChannel.ForAddress("http://localhost:5030");
var client = new MathService.MathServiceClient(channel);

try
{
    var sum = await client.SumAsync(new BinaryRequest { X = 3, Y = 4 });
    Console.WriteLine($"SUM(3,4) = {sum.Result}");

    var sub = await client.SubAsync(new BinaryRequest { X = 10, Y = 5 });
    Console.WriteLine($"SUB(10,5) = {sub.Result}");

    var mul = await client.MulAsync(new BinaryRequest { X = 6, Y = 7 });
    Console.WriteLine($"MUL(6,7) = {mul.Result}");

    var div = await client.DivAsync(new BinaryRequest { X = 8, Y = 2 });
    Console.WriteLine($"DIV(8,2) = {div.Result}");

    var fact = await client.FactAsync(new UnaryRequest { X = 5 });
    Console.WriteLine($"FACT(5) = {fact.Result}");

    await client.DivAsync(new BinaryRequest { X = 8, Y = 0 });
}
catch (Grpc.Core.RpcException ex)
{
    Console.WriteLine($"Ошибка: {ex.Status.Detail}");
}

try
{
    await client.FactAsync(new UnaryRequest { X = 20 });
}
catch (Grpc.Core.RpcException ex)
{
    Console.WriteLine($"Ошибка FACT: {ex.Status.Detail}");
}