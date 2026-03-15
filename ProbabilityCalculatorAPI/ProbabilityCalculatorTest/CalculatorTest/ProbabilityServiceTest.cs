using ProabilityCalculatorAPI.Models;
using ProabilityCalculatorAPI.Services;

namespace ProbabilityCalculatorTest;

[TestClass]
public class ProbabilityServiceTests
{


        private readonly IProbabilityServices _service;
        public ProbabilityServiceTests()
        {
            _service = new ProbabilityService();
        }
        [TestMethod]
        public void CalculateProbability_CombinedWith_ReturnsData()
        {
            var details = new ProbabilityDetails
            {
                OperationType = ProbabilityEnum.ProbabilityFunctionType.CombinedWith,
                ProbabilityValueA = 0.5,
                ProbabilityValueB = 0.5
            };

            var result = _service.CalculateProbability(details);

            Assert.AreEqual(0.10, result);
        }
        [TestMethod]
        public void CalculateProbability_Either_ReturnsData()
        {
            var details = new ProbabilityDetails
            {
                OperationType = ProbabilityEnum.ProbabilityFunctionType.Either,
                ProbabilityValueA = 0.5,
                ProbabilityValueB = 0.5
            };

            var result = _service.CalculateProbability(details);

            Assert.AreEqual(0.75, result);
        }

        [TestMethod]
        public void CalculateProbability_NullDetails_ReturnsZero()
        {
        
            var result = _service.CalculateProbability(null);

            Assert.AreEqual(0.0, result);
        }

}
