import LearningGoalsComponent, { LearningGoalsBySubject } from "../components/LearningGoalsComponent"
import { useGetRequest } from "../hooks/requests";
import CircularProgress from '@mui/material/CircularProgress';

export default function LearningGoals() {
    const learningGoals = useGetRequest<LearningsGoalsResponse>("learning-goals");

    return <>
        <h1>Læringsmål</h1>
        {learningGoals ?
            <div
                style={{
                    display: "flex",
                    flex: "0, 0, auto" //virker ikke når parent element er dispaly: block
                }}>
                <LearningGoalsComponent
                    subject="Machine learning"
                    learningGoals={learningGoals.machineLearning} />
                <LearningGoalsComponent
                    subject="Software sikkerhed"
                    learningGoals={learningGoals.softwareSecurity} />
            </div>
            :
            <CircularProgress />
        }
    </>
}

interface LearningsGoalsResponse {
    machineLearning: LearningGoalsBySubject,
    softwareSecurity: LearningGoalsBySubject
}
