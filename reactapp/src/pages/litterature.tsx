import { useGetRequest } from "../hooks/requests";

export default function Litterature() {
    const litterature = useGetRequest<string[]>("litterature", []);

    return <>
        <h1>Litteratur</h1>
        <ul style={{
            textAlign: "left",
            listStyleType: "none"
        }}>
            {litterature && litterature.map((l) => <li>{ l }</li>)}
        </ul>
    </>
}
