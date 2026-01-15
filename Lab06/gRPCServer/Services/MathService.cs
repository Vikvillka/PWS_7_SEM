using Grpc.Core;
using GrpcMath;

namespace gRPCServer.Services;

public sealed class MathServiceImpl : MathService.MathServiceBase
{
    public override Task<DoubleReply> Sum(BinaryRequest request, ServerCallContext context) =>
            Task.FromResult(new DoubleReply { Result = request.X + request.Y });

    public override Task<DoubleReply> Sub(BinaryRequest request, ServerCallContext context) =>
        Task.FromResult(new DoubleReply { Result = request.X - request.Y });

    public override Task<DoubleReply> Mul(BinaryRequest request, ServerCallContext context) =>
        Task.FromResult(new DoubleReply { Result = request.X * request.Y });

    public override Task<DoubleReply> Div(BinaryRequest request, ServerCallContext context)
    {
        if (request.Y == 0)
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Division by zero"));
        return Task.FromResult(new DoubleReply { Result = request.X / request.Y });
    }

    public override Task<IntReply> Fact(UnaryRequest request, ServerCallContext context)
    {
        try
        {
            checked
            {
                int x = request.X;
                if (x < 0)
                    throw new RpcException(new Status(StatusCode.InvalidArgument, "Negative factorial"));

                int result = 1;
                for (int i = 2; i <= x; i++) result *= i;
                return Task.FromResult(new IntReply { Result = result });
            }
        }
        catch (OverflowException)
        {
            throw new RpcException(new Status(StatusCode.OutOfRange, "Overflow"));
        }
    }
}