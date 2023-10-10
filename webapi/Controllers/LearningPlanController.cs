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
                //Week4748(),
                //Week4546(),
                //Week4344(),
                Week4041(),
                Week3839(),
                Week3637(),
                Week3435()
            };
        }

        private LearningPlansByWeekNumbers Week4041()
        {
            var machineLearning = new LearningPlanBySubject
            (
                "Færdiggøre tests",
                "",
                "",
                "",
                "",
                ""
            );

            var softwareSecurity = new LearningPlanBySubject(
                "",
                "",
                "",
                "",
                "",
                ""
                );

            return new LearningPlansByWeekNumbers(
               "Uge 40-41",
               machineLearning,
               softwareSecurity);
        }

        private LearningPlansByWeekNumbers Week3839()
        {
            var machineLearning = new LearningPlanBySubject
            (
                "Teste machine learning modeller.",
                "Indsamle data og afprøve forskellige modeller iht. udvalgte trusler.\nLave overbliksdiagrammer.",
                "En eller flere fungerende machine learning modeller med en accuracy på over 70 %",
                "",
                "",
                ""
            );

            var softwareSecurity = new LearningPlanBySubject(
                "Udvælge hvilke trusler, jeg vil fokusere på.",
                "Afprøve mulige machine learning modeller for forskellige typiske trusler for at se, om det kan lade sig gøre.\nLave overbliksdiagrammer.",
                "Jeg har lagt mig fast på, hvike(n) trussel/trusler, jeg vil opsnappe i min reverse proxy.",
                "",
                "",
                ""
                );

            return new LearningPlansByWeekNumbers(
               "Uge 38-39",
               machineLearning,
               softwareSecurity);
        }

        private LearningPlansByWeekNumbers Week3637()
        {
            var machineLearning = new LearningPlanBySubject
            (
                "Fortsat danne overblik, desuden afprøve framework.",
                "Lave prototype i ML.NET.",
                "Fungerende program, evt. koblet sammen med YARP.",
                "Jeg har ligget syg, og har derfor kun nået at afprøve ML.NET og få det til at virke med testdata fra Microsofts tutorial.",
                "ML.NET har i sig selv været rimelig ligetil. Det er træningsdataen, der kommer til at tage tid, og hvor det måske bliver svært at få fat i noget ordentligt.\n" +
                "Det kører nu i samme projekt som YARP som en middleware, der kun kalder next(), hvis inputtet ser 'ufarligt' ud.",
                "Jeg er sådan set ikke helt tilfreds med, hvad jeg har nået indtil videre, men jeg håber at kunne arbejde mere koncentreret fra nu af uden flere forstyrrelser."
            );

            var softwareSecurity = new LearningPlanBySubject(
                "Fortsat danne overblik, desuden afprøve framework.",
                "Lave prototype i YARP.",
                "Fungerende program, og evt. koblet sammen med ML.NET-prototypen.",
                "Ligesom ML.NET har jeg blot afprøvet YARP og set, at det virker.",
                "Foreløbig bør YARP blot virke, dvs. videreformidle request, når machine learning modellen tillader det.\n" +
                "Først senere giver det mening rent faktisk at videreformidle det rigtige sted hen.",
                "(Se ovenfor)"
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
                "Danne overblik over emnet og fastsætte foreløbige læringsmål.\n" +
                "Skabe sammenhæng til sikker software.",
                "Orientere mig på nettet, se tutorials.",
                "Udkast til læringsmål, struktureret overblik i form af noter (med litteraturhenvisninger), plan for det videre arbejde.",
                "Delvist fuldendt, til gengæld er vi kommet godt fra start med projektarbejdet og jeg har fastlagt mig på at lave en reverse proxy, som vha. machine learning kan 'opsnappe' mulige angreb.",
                "Jeg har været forstyrret af en del andre ting og har haft svært ved at danne mig ordentligt overblik på relativt kort tid, så de næste par uger vil jeg gå lidt mere praktisk til værks og tage udgangspunkt i ML.NET.",
                ""
            );

            var softwareSecurity = new LearningPlanBySubject(
                "Danne overblik over emnet og fastsætte foreløbige læringsmål.\n" +
                "Skabe sammenhæng til machine learning.",
                "Orientere mig på nettet, se tutorials.",
                "Udkast til læringsmål, struktureret overblik i form af noter (med litteraturhenvisninger), plan for det videre arbejde.",
                "(Se ovenfor)",
                "Det samme gælder for sikkerhed, og de næste par uger vil jeg her tage udgangspunkt i YARP.",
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