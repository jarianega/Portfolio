using Microsoft.AspNetCore.Mvc;

namespace webapi.Controllers;

[Route("learning-goals")]
public class LearningGoalsController : ControllerBase
{
    [HttpGet("")]
    public LearningsGoalsResponse GetLearningGoals()
    {
        var knowledgeMachineLearning = new List<string>
        {
            "Centrale begreber inden for machine learning",
            "Forskellige typer af algoritmer inden for machine learning"
        };

        var skillsMachineLearning = new List<string>
        {
            "Integrering af machine learning i projekt ved brug af ML.NET",
            "Klargøring af data til træning og træning af machine learning modeller i ML.NET"
        };

        var competenciesMachineLearning = new List<string>
        {
            "Vurdering af hvilken type ML.NET task (og trainer), det er fordelagtigt at bruge hvornår",
            "Vurdering af datatype og -mængde"
        };

        var machineLearning = new LearningGoalsBySubject(
            knowledgeMachineLearning,
            skillsMachineLearning,
            competenciesMachineLearning
            );

        var knowledgeSoftwareSecurity = new List<string>
        {
            "Typiske sårbarheder og angrebstyper inden for webapplikationssikkerhed",
            "Grundlæggende viden om Web Application Firewalls - herunder især reverse proxies",
            "Sikkerhedsfeatures i ASP.NET Core til webapplikationsudvikling"
        };

        var skillsSoftwareSecurity = new List<string>
        {
            "Implementering af en reverse proxy til sikkerhedsformål med Microsofts YARP (Yet Another Reverse Proxy)",
            "Identificering af sårbarheder og angrebflader inden for webapplikationssikkerhed"
        };

        var competenciesSoftwareSecurity = new List<string>
        {
            "Vurdering af, hvorvidt en reverse proxy vil være fordelagtig i forskellige (sikkerhedsmæssige) kontekster"
        };

        var softwareSecurity = new LearningGoalsBySubject(
            knowledgeSoftwareSecurity,
            skillsSoftwareSecurity,
            competenciesSoftwareSecurity
            );

        return new LearningsGoalsResponse(machineLearning, softwareSecurity);
    }
}

public record LearningGoalsBySubject(
    List<string> Knowledge,
    List<string> Skills,
    List<string> Competencies);

public record LearningsGoalsResponse(
    LearningGoalsBySubject MachineLearning,
    LearningGoalsBySubject SoftwareSecurity);