using Grpc.Net.Client;
using GrpcBackend;

var address = Environment.GetEnvironmentVariable("GRPC_SERVER_ADDRESS")
    ?? "http://localhost:8081";

using var channel = GrpcChannel.ForAddress(address);
var client = new BmiCalculator.BmiCalculatorClient(channel);
var reply = await client.CalculateBmiAsync(new BmiRequest
{
    HeightCm = 180,
    WeightKg = 75
});

Console.WriteLine(
    $"gRPC ответ: ИМТ={reply.Bmi:F2}, категория={reply.Category}");
