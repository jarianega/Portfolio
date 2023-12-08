import { useGetRequest } from "../hooks/requests";
import { TextResponse } from "./project";
import { replaceWithBr } from "../components/BlogPostComponent";
import tasks from '/mlnet tasks.png';
import algoritmer from '/ml algoritmer.png';
import Spinner from "../components/Spinner";
import Typography from "@mui/material/Typography/Typography";

export default function MachineLearning() {
    const MlText = useGetRequest<TextResponse>("subjects/machine-learning");

    return <>
        <h1>Machine learning</h1>
        {MlText ? <>
            <div
            style={{
             display: "flex",

            }}
            >
                <Typography
                    dangerouslySetInnerHTML={{ __html: replaceWithBr(MlText.text) }} 
                    width="600px" 
                    align="left" 
                    //textAlign="justify"
                    flexBasis="100%"
                    />
                <div style={{
                    marginLeft: "20px"
                }}>
                    <img
                        src={algoritmer}
                        alt="Machine learning algoritmer"
                        width="500px"
                        height="350px" />

                    <img
                        src={tasks}
                        alt="ML.NET tasks"
                        width="500px"
                        height="415px" />
                </div>
            </div>
        </>
            :
            <Spinner />
        }
    </>
}
