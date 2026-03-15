using Microsoft.AspNetCore.Mvc;
using ProabilityCalculatorAPI.Logger;
using ProabilityCalculatorAPI.Models;
using ProabilityCalculatorAPI.Services;

namespace ProabilityCalculatorAPI.Controllers
{
    [ApiController]
    [Route("api/v1/investment/probabilty-calculator")]
    public class ProbabiltyCalulatorController(IProbabilityServices probabilityServices) : ControllerBase
    {

        #region CALCULATOR


        [HttpPost]
        [Route("calculate")]
        public IActionResult CalculateProbability(ProbabilityDetails probabilityDetails)
        {
            var validationResult = probabilityServices.CalculateProbability(probabilityDetails);
            CalculationLogger.LogCalculation(probabilityDetails.OperationType,probabilityDetails.ProbabilityValueA, probabilityDetails.ProbabilityValueB,validationResult);

            return Ok(validationResult);
        }

        #endregion
    }
}
