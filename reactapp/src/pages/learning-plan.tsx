import LearningPlanComponent, { LearningPlansByWeekNumbers } from "../components/LearningPlanComponent";
import { useGetRequest } from "../hooks/requests";
import CircularProgress from '@mui/material/CircularProgress';

export default function LearningPlan() {
    const learningPlans = useGetRequest<LearningPlansByWeekNumbers[]>("learning-plans", []);

    return <>
        <h1>Læringsplan</h1>
        {learningPlans ? <>
            {learningPlans.map((learningPlan) => {
                return <>
                    <LearningPlanComponent learningPlan={learningPlan} />
                </>
            })}
        </>
            :
            <CircularProgress />
        }
    </>
}
