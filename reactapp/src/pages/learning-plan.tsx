import LearningPlanComponent from "../components/LearningPlanComponent";

export default function LearningPlan() {
    const dates: string[] = ["Uge 34-35", "Uge 36-37"];

    return <>
        <h1>Læringsplan</h1>
        {dates.map((date) => {
            return <>
                <h2>{date}</h2>
                <LearningPlanComponent />
                </>
        })}
    </>
}
