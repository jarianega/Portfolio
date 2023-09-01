using Microsoft.AspNetCore.Mvc;

namespace webapi.Controllers
{
    [Route("learning-plans")]
    public class LearningPlanController : ControllerBase
    {
        [HttpGet("")]
        public List<LearningPlansByWeekNumbers> GetLearningPlans()
        {
            return new List<LearningPlansByWeekNumbers>
            {
                //Week3637(),
                Week3435()
            };
        }

        private LearningPlansByWeekNumbers Week3637()
        {
            var machineLearning = new LearningPlanBySubject
            (
                "Fortsat danne overblik, desuden afprøve framework",
                "Lave 'prototype' i ML.NET",
                "Fungerende program",
                "",
                "",
                ""
            );

            var softwareSecurity = new LearningPlanBySubject(
                "Fortsat danne overblik, desuden afprøve framework",
                "Lave 'prototype' i YARP",
                "Fungerende program",
                "",
                "",
                ""
                );

            return new LearningPlansByWeekNumbers(
               "Uge 36-37",
               machineLearning,
               softwareSecurity);
        }

        private LearningPlansByWeekNumbers Week3435()
        {
            var machineLearning = new LearningPlanBySubject
            (
                "Danne overblik over emnet og fastsætte foreløbige læringsmål" +
                "Skabe sammenhæng til sikker software",
                "Orientere mig på nettet, se tutorials",
                "Struktureret overblik i form af noter (med litteraturhenvisninger)",
                "",
                "",
                ""
            );

            var softwareSecurity = new LearningPlanBySubject(
                "Danne overblik over emnet og fastsætte foreløbige læringsmål" +
                "Skabe sammenhæng til machine learning",
                "Orientere mig på nettet, se tutorials",
                "Struktureret overblik i form af noter (med litteraturhenvisninger)",
                "",
                "",
                ""
                );

             return new LearningPlansByWeekNumbers(
                "Uge 34-35",
                machineLearning,
                softwareSecurity);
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