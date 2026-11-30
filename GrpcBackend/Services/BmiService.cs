using Grpc.Core;

namespace GrpcBackend.Services;

public class BmiService(ILogger<BmiService> logger) : BmiCalculator.BmiCalculatorBase
{
    public override Task<BmiReply> CalculateBmi(BmiRequest request, ServerCallContext context)
    {
        if (request.HeightCm <= 0 || request.WeightKg <= 0)
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument,
                "Рост и вес должны быть больше нуля."));
        }

        var heightMeters = request.HeightCm / 100.0;
        var bmi = request.WeightKg / (heightMeters * heightMeters);
        var category = bmi switch
        {
            < 16.0 => "Выраженный дефицит массы тела",
            < 18.5 => "Недостаточная масса тела",
            < 25.0 => "Норма",
            < 30.0 => "Избыточная масса тела (предожирение)",
            < 35.0 => "Ожирение I степени",
            < 40.0 => "Ожирение II степени",
            _ => "Ожирение III степени"
        };

        logger.LogInformation(
            "Calculated BMI {Bmi:F2} for height {Height} cm and weight {Weight} kg",
            bmi,
            request.HeightCm,
            request.WeightKg);

        return Task.FromResult(new BmiReply
        {
            Bmi = bmi,
            Category = category
        });
    }
}
