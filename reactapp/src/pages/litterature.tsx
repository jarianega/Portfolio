import { useGetRequest } from "../hooks/requests";
import CircularProgress from '@mui/material/CircularProgress';

export default function Litterature() {
    const litterature = useGetRequest<Reference[]>("litterature", []);

    return <>
        <h1>Litteratur</h1>
        {litterature ?
            <ul style={{
                textAlign: "left",
                listStyleType: "none",
                display: "inline"
            }}>
                {litterature.map((reference) =>
                    <li style={{
                        marginBottom: "20px",
                        textIndent: "-1em"
                    }}>
                        {`${reference.author} (${reference.year}). "${reference.title}." `}
                        {reference.publisher && <i>{reference.publisher}</i>}
                        {reference.publisher && ". "}
                        {"Kan tilgås via: "}
                        <a href={reference.link}>{reference.link}</a>
                    </li>)}
            </ul>
            :
            <CircularProgress />
        }
    </>
}

interface Reference {
    author: string,
    year: string, // (årstal).
    title: string, // "Titel."
    publisher: string | null, // kursiv.
    link: string
}
