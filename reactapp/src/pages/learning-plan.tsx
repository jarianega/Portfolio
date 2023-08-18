import LearningPlanComponent, { LearningPlansByWeekNumbers } from "../components/LearningPlanComponent";
import { useGetRequest } from "../hooks/requests";

export default function LearningPlan() {
    const learningPlans = useGetRequest<LearningPlansByWeekNumbers[]>("learning-plans", []);

    return <>
        <h1>Læringsplan</h1>
        {learningPlans.map((learningPlan) => {
            return <>
                <h2>{learningPlan.weekNumbers}</h2>
                <LearningPlanComponent learningPlan={learningPlan} />
            </>
        })}
    </>
}
