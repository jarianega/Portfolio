import LearningPlanComponent, { LearningPlansByWeekNumbers } from "../components/LearningPlanComponent";
import Spinner from "../components/Spinner";
import { useGetRequest } from "../hooks/requests";

export default function LearningPlan() {
    const learningPlans = useGetRequest<LearningPlansByWeekNumbers[]>("learning-plans");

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
            <Spinner />
        }
    </>
}
