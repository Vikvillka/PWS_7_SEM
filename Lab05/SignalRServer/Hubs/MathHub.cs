using Microsoft.AspNetCore.SignalR;

namespace SignalRServer.Hubs;

public class MathHub : Hub
{
    public double Sum(double x, double y) => x + y;
    public double Sub(double x, double y) => x - y;
    public double Mul(double x, double y) => x * y;

    public double Div(double x, double y)
    {
        if (y == 0) throw new HubException("Division by zero");
        return x / y;
    }

    public int Fact(int x)
    {
        try
        {
            checked
            {
                if (x < 0) throw new HubException("Negative factorial");
                int result = 1;
                for (int i = 2; i <= x; i++) result *= i;
                return result;
            }
        }
        catch (OverflowException)
        {
            throw new HubException("Overflow");
        }
    }
}