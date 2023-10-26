using Microsoft.AspNetCore.Mvc;
using webapi.Models;

namespace webapi.Controllers;

[Route("learning-goals")]
public class LearningGoalsController : ControllerBase
{
    [HttpGet("")]
    public LearningsGoalsResponse GetLearningGoals()
    {
        var knowledgeMachineLearning = new List<string>
        {
            "Overordnede begreber inden for machine learning",
            "Forskellige typer af algoritmer inden for machine learning"
        };

        var skillsMachineLearning = new List<string>
        {
            "Brug af ML.NET",
            "Udvikling af machine learning modeller",
            "Træning af machine learning modeller"
        };

        var competenciesMachineLearning = new List<string>
        {
            "Vurdering af hvilken type algoritme det er fordelagtigt at bruge hvornår",
            "Vurdering af datatype/-mængde"
        };

        var machineLearning = new LearningGoalsBySubject(
            knowledgeMachineLearning,
            skillsMachineLearning,
            competenciesMachineLearning
            );

        var knowledgeSoftwareSecurity = new List<string>
        {
            "Grundlæggende viden om firewalls - herunder isør/med fokus på WAFs (Web Application Firewalls)/reverse proxies",
            "Typer af angreb inden for webapplikationssikkerhed",
            "Typiske sårbarheder inden for webapplikationssikkerhed",
            "Typer af forsvar inden for webapplikationssikkerhed"
        };

        var skillsSoftwareSecurity = new List<string>
        {
            "Identificering og opsnapning af *specifikke sårbarheder*",
            "Reverse proxy med YARP"
        };

        var competenciesSoftwareSecurity = new List<string>
        {
            "Vurdering af hvilken løsning, der er fordelagtig til hvilken sårbarhed",
            "Vurdering af, hvor det er fordelagtigt at fokusere på sikkerhed"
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