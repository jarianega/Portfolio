using Microsoft.AspNetCore.Mvc;

namespace webapi.Controllers
{
    [Route("learning-plans")]
    public class LearningPlanController : ControllerBase
    {
        [HttpGet("")]
        public List<LearningPlansByWeekNumbers> GetLearningPlans()
        {
            var machineLearningW3435 = new LearningPlanBySubject(
                "Orientere mig",
                "Tutorials",
                "Overblik",
                "",
                "",
                ""
                );

            var softwareSecurityW3435 = new LearningPlanBySubject(
                "Orientere mig",
                "Tutorials",
                "Overblik",
                "",
                "",
                ""
                );

            var week3435 = new LearningPlansByWeekNumbers(
                "Uge 34-35",
                machineLearningW3435,
                softwareSecurityW3435);

            return new List<LearningPlansByWeekNumbers>
            {
                week3435
            };
        }
    }
}

public record LearningPlanBySubject(
    string SubTarget,
    string Activities,
    string FulfilmentCriteria,
    string Status,
    string Reflection,
    string Evaluation
    );

public record LearningPlansByWeekNumbers(
    string WeekNumbers,
    LearningPlanBySubject MachineLearning,
    LearningPlanBySubject SoftwareSecurity);