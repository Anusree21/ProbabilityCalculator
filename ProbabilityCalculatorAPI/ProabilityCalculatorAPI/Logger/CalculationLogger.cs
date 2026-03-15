using static ProabilityCalculatorAPI.Models.ProbabilityEnum;

namespace ProabilityCalculatorAPI.Logger
{
    public static class CalculationLogger
    {
        public static void LogCalculation(ProbabilityFunctionType operationType,double a,double b,double result)
        {
            var logMessage = $"Performed {operationType} operation with inputs: {a}, {b}. Result: {result}";
            File.AppendAllText("calculation_log.txt", logMessage + Environment.NewLine);
        }
    }
}
