export default function Litterature() {
    const litterature = ["a", "b", "c"];
    return <>
        <h1>Litteratur</h1>
        <ul style={{
            textAlign: "left",
            listStyleType: "none"
        }}>
            {litterature.map((l) => <li>{ l }</li>)}
        </ul>
    </>
}
