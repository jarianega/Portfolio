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
            "Overordnede begreber inden for machine learning - herunder feature, label, supervised og unsupervised learning, klassifikation, regression, accuracy og loss",
            "Forskellige typer af algoritmer inden for machine learning - herunder neural netværk, naive bayes, lineær og logistisk regression, k-nearest neighbour, k-means clustering og principal component analysis"
        };

        var skillsMachineLearning = new List<string>
        {
            "Integrering af machine learning i projekt ved brug af ML.NET",
            "Klargøring af data til træning af machine learning modeller i ML.NET",
            "Træning af machine learning modeller i ML.NET"
        };

        var competenciesMachineLearning = new List<string>
        {
            "Vurdering af hvilken type machine learning algoritme, det er fordelagtigt at bruge hvornår",
            "Vurdering af datatype og -mængde"
        };

        var machineLearning = new LearningGoalsBySubject(
            knowledgeMachineLearning,
            skillsMachineLearning,
            competenciesMachineLearning
            );

        var knowledgeSoftwareSecurity = new List<string>
        {
            "Grundlæggende viden om Web Application Firewalls - herunder især reverse proxies",
            "Typer af angreb inden for webapplikationssikkerhed",
            "Typiske sårbarheder inden for webapplikationssikkerhed",
            "Typer af forsvar inden for webapplikationssikkerhed i ASP.NET Core"
        };

        var skillsSoftwareSecurity = new List<string>
        {
            "Identificering og opsnapning af SQL injection, OS command injection, XXE injection, NoSQL injection, XSS, path traversal",
            "Implementering af reverse proxy til sikkerhedsformål med Microsofts YARP (Yet Another Reverse Proxy)"
        };

        var competenciesSoftwareSecurity = new List<string>
        {
            "Vurdering af hvilken løsning, der er fordelagtig til hvilken sårbarhed",
            "Vurdering af, hvor det er fordelagtigt at fokusere på sikkerhed inden for webapplikationsudvikling"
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