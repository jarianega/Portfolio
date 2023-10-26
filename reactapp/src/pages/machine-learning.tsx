import { CircularProgress, Typography } from "@mui/material";
import { useGetRequest } from "../hooks/requests";
import { TextResponse } from "./project";
import { replaceWithBr } from "../components/BlogPostComponent";

export default function MachineLearning() {
    const MlText = useGetRequest<TextResponse>("subjects/machine-learning");

    return <>
        <h1>Machine learning</h1>
        {MlText ? <>
            <div
            //style={{
            //  display: "flex",

            //}}
            >
                <Typography dangerouslySetInnerHTML={{ __html: replaceWithBr(MlText.text) }} width="600px" />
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
