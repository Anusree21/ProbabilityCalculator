using ProabilityCalculatorAPI.Models;

namespace ProabilityCalculatorAPI.Services
{

        public interface IProbabilityServices
        {
              double CalculateProbability(ProbabilityDetails details);
        }

}
