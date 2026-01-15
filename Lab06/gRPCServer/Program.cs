using gRPCServer.Services;

namespace gRPCServer
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddGrpc();

            var app = builder.Build();

            app.MapGrpcService<MathServiceImpl>();

            app.Run();
        }
    }
}