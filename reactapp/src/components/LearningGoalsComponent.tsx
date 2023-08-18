import './LearningGoalsComponent.css'

export default function LearningGoalsComponent(props: { subject: string, learningGoals: LearningGoalsBySubject }) {
    return <div className="learning-goals">
        <h2>{props.subject}</h2>
        <div>
            <h3>Viden</h3>
            <ul>
                {props.learningGoals.knowledge.map((i) => { return <li>{ i }</li> })}
            </ul>
            <h3>Færdigheder</h3>
            <ul>
                {props.learningGoals.skills.map((i) => { return <li>{i}</li> })}
            </ul>
            <h3>Kompetencer</h3>
            <ul>
                {props.learningGoals.competencies.map((i) => { return <li>{i}</li> })}
            </ul>
        </div>
    </div>
}

export interface LearningGoalsBySubject {
    knowledge: string[],
    skills: string[],
    competencies: string []
}
