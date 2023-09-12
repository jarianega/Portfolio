import LearningGoalsComponent, { LearningGoalsBySubject } from "../components/LearningGoalsComponent"
import { useGetRequest } from "../hooks/requests";

export default function LearningGoals() {
    const emptyLearningsGoalsResponse: LearningsGoalsResponse = {
        machineLearning: {
            knowledge: [],
            skills: [],
            competencies: []
        }, softwareSecurity: {
            knowledge: [],
            skills: [],
            competencies: []
        }
    }

    const learningGoals = useGetRequest<LearningsGoalsResponse>("learning-goals", emptyLearningsGoalsResponse);

    return <div>
        <h1>Læringsmål</h1>
        {learningGoals && < div
            style={{
                display: "flex"
            }}>
            <LearningGoalsComponent
                subject="Machine learning"
                learningGoals={learningGoals.machineLearning} />
            <LearningGoalsComponent
                subject="Software sikkerhed"
                learningGoals={learningGoals.softwareSecurity} />
        </div>}
    </div>
}

interface LearningsGoalsResponse {
    machineLearning: LearningGoalsBySubject,
    softwareSecurity: LearningGoalsBySubject
}
