import './LearningGoalsComponent.css'

export default function LearningGoalsComponent(props: { subject: string, knowledge: string[], skills: string[], competencies: string[] }) {
    return <div className="learning-goals">
        <h2>{props.subject}</h2>
        <div>
            <h3>Viden</h3>
            <ul>
                {props.knowledge.map((i) => { return <li>{ i }</li> })}
            </ul>
            <h3>Færdigheder</h3>
            <ul>
                {props.skills.map((i) => { return <li>{i}</li> })}
            </ul>
            <h3>Kompetencer</h3>
            <ul>
                {props.competencies.map((i) => { return <li>{i}</li> })}
            </ul>
        </div>
    </div>
}
