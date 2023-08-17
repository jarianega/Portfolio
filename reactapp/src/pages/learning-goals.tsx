import LearningGoalsComponent from "../components/LearningGoalsComponent"

export default function LearningGoals() {
    const knowledgeML = [
        "Overordnede begreber inden for machine learning",
        "Forskellige typer af algoritmer inden for machine learning",
        "Forskellige typer af frameworks til brug af udvikling af machine learning"
    ];
    const skillsML = [
        "Brug af *et framework*",
        "Udvikling af machine learning modeller",
        "Træning af machine learning modeller"
    ];
    const competenciesML = [
        "Vurdering af hvilken type algoritme det er fordelagtigt at bruge hvornår",
        "Vurdering af datatype/-mængde"
    ];
    const knowledgeSecurity = [
        "Typer af angreb",
        "Typiske sårbarheder"
    ];
    const skillsSecurity = [
        "Identificering af * specifikke sårbarheder *",
        "Kode løsninger"
    ];
    const competenciesSecurity = [
        "Vurdering af hvilken løsning, der er fordelagtigt til hvilken sårbarhed",
        "Vurdering af, hvor det er fordelagtigt at fokusere på sikkerhed"];

    return <div>
        <h1>Læringsmål</h1>
        <div
            style={{
                display: "flex"
            }}>
            <LearningGoalsComponent
                subject="Machine learning"
                knowledge={knowledgeML}
                skills={skillsML}
                competencies={competenciesML} />
            <LearningGoalsComponent
                subject="Software sikkerhed"
                knowledge={knowledgeSecurity}
                skills={skillsSecurity}
                competencies={competenciesSecurity} />
        </div>
    </div>
}
