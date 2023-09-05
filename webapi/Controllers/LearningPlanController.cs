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
                Week3637(),
                Week3435()
            };
        }

        private LearningPlansByWeekNumbers Week3637()
        {
            var machineLearning = new LearningPlanBySubject
            (
                "Fortsat danne overblik, desuden afprøve framework",
                "Lave prototype i ML.NET",
                "Fungerende program, evt. koblet sammen med YARP",
                "",
                "",
                ""
            );

            var softwareSecurity = new LearningPlanBySubject(
                "Fortsat danne overblik, desuden afprøve framework",
                "Lave prototype i YARP",
                "Fungerende program, og evt. koblet sammen med ML.NET-prototypen",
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
                "Udkast til læringsmål, struktureret overblik i form af noter (med litteraturhenvisninger), plan for det videre arbejde",
                "Delvist fuldendt, til gengæld er vi kommet godt fra start med projektarbejdet og jeg har fastlagt mig på at lave en reverse proxy, som vha. machine learning kan 'opsnappe' mulige angreb",
                "Jeg har været forstyrret af en del andre ting og har haft svært ved at danne mig ordentligt overblik på relativt kort tid, så de næste par uger vil jeg gå lidt mere praktisk til værks og tage udgangspunkt i ML.NET",
                ""
            );

            var softwareSecurity = new LearningPlanBySubject(
                "Danne overblik over emnet og fastsætte foreløbige læringsmål" +
                "Skabe sammenhæng til machine learning",
                "Orientere mig på nettet, se tutorials",
                "Udkast til læringsmål, struktureret overblik i form af noter (med litteraturhenvisninger), plan for det videre arbejde",
                "(Se ovenfor)",
                "Det samme gælder for sikkerhed, og de næste par uger vil jeg her tage udgangspunkt i YARP",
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