using ProabilityCalculatorAPI.Models;

namespace ProabilityCalculatorAPI.Services
{
    public class ProbabilityService : IProbabilityServices
    {
        public double CalculateProbability(ProbabilityDetails details)
        {
            double probability = 0.0;
            if (details != null)
            {
                switch (details.OperationType)
                {
                    case ProbabilityEnum.ProbabilityFunctionType.CombinedWith:
                        probability = details.ProbabilityValueA * details.ProbabilityValueB;
                        break;
                    case ProbabilityEnum.ProbabilityFunctionType.Either:
                        probability = details.ProbabilityValueA + details.ProbabilityValueB - details.ProbabilityValueA * details.ProbabilityValueB;
                        break;
                    default:
                        probability = 0.0; 
                        break;
                }
                return probability;


            }
            return probability;
        }
    }
}

