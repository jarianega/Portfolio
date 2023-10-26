import Typography from "@mui/material/Typography";
import { useGetRequest } from "../hooks/requests";
import { TextResponse } from "./project";
import CircularProgress from "@mui/material/CircularProgress";
import { replaceWithBr } from "../components/BlogPostComponent";

export default function SoftwareSecurity() {
    const securityText = useGetRequest<TextResponse>("subjects/software-security");

    return <>
        <h1>Software security</h1>
        {securityText ? <>
            <div
            //style={{
            //  display: "flex",

            //}}
            >
                <Typography dangerouslySetInnerHTML={{ __html: replaceWithBr(securityText.text) }} width="600px" />
                <div style={{
                    marginTop: "20px"
                }}>
                    <img
                        src={""}
                        alt="Sekvensdiagram reverse proxy"
                        width="600px"
                        height="300px" />
                </div>
            </div>
        </>
            :
            <CircularProgress />
        }
    </>
}
