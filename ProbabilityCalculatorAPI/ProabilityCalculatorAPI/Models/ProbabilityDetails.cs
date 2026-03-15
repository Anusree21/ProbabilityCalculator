using static ProabilityCalculatorAPI.Models.ProbabilityEnum;

namespace ProabilityCalculatorAPI.Models
{
    public class ProbabilityDetails
    {
        public double ProbabilityValueA { get; set; }
        public double ProbabilityValueB { get; set; }
        public ProbabilityFunctionType OperationType { get; set; }
    }
}
