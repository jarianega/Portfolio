import Typography from "@mui/material/Typography";
import { useGetRequest } from "../hooks/requests";
import { TextResponse } from "./project";
import { replaceWithBr } from "../components/BlogPostComponent";
import foranstaltninger from '/sårbarheder og sikkerhedsforanstaltninger.png';
import Spinner from "../components/Spinner";

export default function SoftwareSecurity() {
    const securityText = useGetRequest<TextResponse>("subjects/software-security");

    return <>
        <h1>Software sikkerhed</h1>
        {securityText ? <>
            <div
            style={{
             display: "flex",

            }}
            >
                <Typography dangerouslySetInnerHTML={{ __html: replaceWithBr(securityText.text.substring(0, 1830)) }} width="600px" align="left" />
                <div style={{
                    marginLeft: "20px"
                }}>
                    <img
                        src={foranstaltninger}
                        alt="Sårbarheder og sikkerhedsforanstaltninger"
                        width="500px"
                        height="600px" />
                </div>
            </div>
            <Typography dangerouslySetInnerHTML={{ __html: replaceWithBr(securityText.text.substring(1830, 200000)) }} width="1140px" align="left" />
        </>
            :
            <Spinner />
        }
    </>
}
