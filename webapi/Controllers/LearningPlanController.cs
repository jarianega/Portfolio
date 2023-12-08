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
                Week4748(),
                Week4546(),
                Week4344(),
                Week4041(),
                Week3839(),
                Week3637(),
                Week3435()
            };
        }

        private LearningPlansByWeekNumbers Week4748()
        {
            var machineLearning = new LearningPlanBySubject
            (
                "Fokus på teoretisk fundament og side på porteføljen om teori.",
                "Tegning med sammenhæng til software sikkerhed.\nBruge ML.NET til at afprøve forskellige algoritmer.",
                "Tegning og fungerende modeller.",
                "Jeg har fået afprøvet forskellige modeller og teknikker i ML.NET. Desuden har jeg forsøgt med samme model men forskellig mængde data.",
                "Ud fra disse eksperimenter har jeg fået mere indblik i træning og evaluering af en ML.NET model, og hvilke typer algoritmer, der fungerer godt til hvad. Desuden har det styrket mit overblik at få lavet tegninger."
            );

            var softwareSecurity = new LearningPlanBySubject
            (
                "Fokus på teoretisk fundament og side på porteføljen om teori.",
                "Tegning med sammenhæng til ML.",
                "Tegning.",
                "I mål og klar til at færdiggøre og læse op til eksamen.",
                "Det har styrket mit overblik at lave tegninger."
            );

            return new LearningPlansByWeekNumbers(
               "Uge 47-48",
               machineLearning,
               softwareSecurity);
        }

        private LearningPlansByWeekNumbers Week4546()
        {
            var machineLearning = new LearningPlanBySubject
            (
                "Få de sidste ting på plads ift. ML modellen og middleware for trusselsforudsigelse ift. brugerinput for at få projektet til at virke helt korrekt efter hensigten.",
                "Lave JSON og XML body extractors færdig,\nEvaluere brugerinputs undervejs i stedet for til sidst i middlewaren.",
                "Fungerende test for JSON og XML extractors og en manuel test, som går igennem, og som evaluerer inputs undervejs som den løber dem igennem og extracter dataen.",
                "Begge tests fungerer og inputsne evalueres løbende, som dataen extractes.",
                "Jeg er i mål med, hvad jeg gerne vil ift. machin learning-delen af min reverse proxy. De næste par uger vil jeg derfor fokusere på det teoretiske og evt. lave teoretiske eksperimenter med relation til proxyen."
            );

            var softwareSecurity = new LearningPlanBySubject
            (
                "Få de sidste ting på plads for at få projektet til at virke korrekt og i sammenhæng med de andres applikationer.",
                "Publishe proxyen,\nTilføje middleware NuGet-pakke til API gatewayen,\nTeste hele flowet igennem.",
                "En kørende proxy med forbindelse til API gatewayen, som kun tager imod requests fra proxyen selv.",
                "Proxyen kører og forwarder til gatewayen, som blokerer reqeusts, som ikke kommer fra proxyen.",
                "Proxyen fungerer som den skal. Jeg vil derfor også inden for software sikkerhed fokusere på det teoretiske de sidste par uger."
            );

            return new LearningPlansByWeekNumbers(
               "Uge 45-46",
               machineLearning,
               softwareSecurity);
        }

        private LearningPlansByWeekNumbers Week4344()
        {
            var machineLearning = new LearningPlanBySubject
            (
                "(Fokus på at koble reverse proxy'en sammen med de andres applikationer)",
                "",
                "",
                "",
                ""
            );

            var softwareSecurity = new LearningPlanBySubject
            (
                "Koble vores applikationer sammen.",
                "Undersøge hvordan det giver bedst mening at koble vores applikationer sammen - især ift. API gateway'en. Evt. kode en middleware til API gateway'en el.lign.",
                "Et (fungerende) sammenhængende projekt.",
                "Jeg har lavet en NuGet-pakke til API gatewayen og en middleware til proxyen og testet, at hele flowet virker korrekt vha. en manuel test. NuGet-pakken skal tilføjes til API gatewayen som middleware og proxyen skal publishes for at nå helt i mål med at koble applikationerne sammen. Derudover skal vi teste det i fællesskab.",
                "I løbet af de næste par uger skal vi have testet hele vores fælles flow og forberedt en fælles fremlæggelse for Nolek. Jeg skal fokusere på at få alt færdigt, derefter vil jeg forberede mig til eksamen ved at gå mere i dybden med teorien."
            );

            return new LearningPlansByWeekNumbers(
               "Uge 43-44",
               machineLearning,
               softwareSecurity);
        }

        private LearningPlansByWeekNumbers Week4041()
        {
            var machineLearning = new LearningPlanBySubject
            (
                "Lave data extraction-metoder til ML modellen for brugerinput og tests.",
                "Kode og tegne for mere overblik.",
                "Tests, som går igennem, af \n- ML modellen\n- ML middelwaren\n- Data extraction-metoderne\nSekvensdiagrammer for data extraction-metoderne.",
                "Alle tests går igennem, bortset fra to: JSON body extractor metoden og XML body extractor metoden.",
                "Der var en del bøvl med testene. Desuden brugte jeg en del tid på at afprøve og beslutte, hvordan mine data extraction metoder skulle implementeres.\nJeg er sådan set tilfreds med resultatet, men mangler at få de to extraction-metoder til at virke korrekt. Jeg sætter det på pause indtil om et par uger, da vi i gruppen er begyndt at overveje, hvordan vi kobler vores applikationer sammen, hvorfor det giver mening at fokusere på det de næste par uger."
            );

            var softwareSecurity = new LearningPlanBySubject
            (
                "(Fokus på ML data extraction-metoder og test)",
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
                "Jeg har fastlagt mig på én model og fået den til at virke.",
                "Jeg har valgt at fokusere på én model. Andre eventuelle modeller forholder jeg mig teoretisk til. Hvis der er tid, kunne jeg eventuelt implementere flere.\nJeg fik lagt en lidt for ambitiøs plan ift. at indsamle data mv. til flere modeller. Jeg er desuden ikke nået helt i mål med at få lavet nogle ordentlige overbliksdiagrammer, og jeg vil forsøge at gøre dette mere løbende fremover."
            );

            var softwareSecurity = new LearningPlanBySubject
            (
                "Udvælge hvilke trusler, jeg vil fokusere på.",
                "Afprøve mulige machine learning modeller for forskellige typiske trusler for at se, om det kan lade sig gøre.\nLave overbliksdiagrammer.",
                "Jeg har lagt mig fast på, hvike(n) trussel/trusler, jeg vil opsnappe i min reverse proxy.",
                "Jeg har i forlængelse af den ene machine learning model, som jeg har implementeret, lagt mig fast på blot at opsnappe trusler fra ondsindet brugerinput, dvs. \n- SQL injection\n- XSS\n- Path traversal\n- Command injection\nAndre typer trusler forholder jeg mig teoretisk til.",
                "(Se ovenfor)"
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
                "ML.NET har i sig selv været rimelig ligetil. Det er træningsdataen, der kommer til at tage tid, og hvor det måske bliver svært at få fat i noget ordentligt.\nDet kører nu i samme projekt som YARP som en middleware, der kun kalder next(), hvis inputtet ser 'ufarligt' ud."
            );

            var softwareSecurity = new LearningPlanBySubject
            (
                "Fortsat danne overblik, desuden afprøve framework.",
                "Lave prototype i YARP.",
                "Fungerende program, og evt. koblet sammen med ML.NET-prototypen.",
                "Ligesom ML.NET har jeg blot afprøvet YARP og set, at det virker.",
                "Foreløbig bør YARP blot virke, dvs. videreformidle request, når machine learning modellen tillader det.\nFørst senere giver det mening rent faktisk at videreformidle det rigtige sted hen."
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
                "Orientere mig på nettet, se tutorials. Få portefølje op at køre.",
                "Udkast til læringsmål, struktureret overblik i form af noter (med litteraturhenvisninger), plan for det videre arbejde.",
                "Delvist fuldendt, til gengæld er vi kommet godt fra start med projektarbejdet og jeg har fastlagt mig på at lave en reverse proxy, som vha. machine learning kan 'opsnappe' mulige angreb.",
                "Jeg har brugt en del tid på at få bygget og publishet min portefølje.\nJeg har været forstyrret af en del andre ting og har haft svært ved at danne mig ordentligt overblik på relativt kort tid, så de næste par uger vil jeg gå lidt mere praktisk til værks og tage udgangspunkt i ML.NET."
            );

            var softwareSecurity = new LearningPlanBySubject
            (
                "Danne overblik over emnet og fastsætte foreløbige læringsmål.\n" +
                "Skabe sammenhæng til machine learning.",
                "Orientere mig på nettet, se tutorials. Få portefølje op at køre.",
                "Udkast til læringsmål, struktureret overblik i form af noter (med litteraturhenvisninger), plan for det videre arbejde.",
                "(Se ovenfor)",
                "Det samme gælder for sikkerhed, og de næste par uger vil jeg her tage udgangspunkt i YARP."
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
    string Evaluation
    );

public record LearningPlansByWeekNumbers(
    string WeekNumbers,
    LearningPlanBySubject MachineLearning,
    LearningPlanBySubject SoftwareSecurity);