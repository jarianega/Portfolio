import { Typography } from '@mui/material';
import nolekUi from '/nolek-ui.png';
import arkitekturdiagram from '/arkitekturdiagram.png';
import domænediagram from '/domænediagram.png';
import { useGetRequest } from '../hooks/requests';
import { replaceWithBr } from '../components/BlogPostComponent';
import CircularProgress from '@mui/material/CircularProgress';

export default function Project() {
    const infoText = useGetRequest<TextResponse>("project/info");
    const requirements = useGetRequest<string[]>("project/requirements");
    const groupContract = useGetRequest<TextResponse>("project/group-contract");

    return <>
        <h1>Projekt i samarbejde med Nolek</h1>
        {infoText && requirements && groupContract ?
            <div
                style={{
                    display: "flex"
                }}>
                <div style={{
                    marginRight: "20px"
                }}>
                    <Typography
                        align="left"
                        dangerouslySetInnerHTML={{ __html: replaceWithBr(infoText.text) }}
                        marginBottom="20px" />
                    <h4 style={{ textAlign: "left" }}>Krav til applikationen:</h4>
                    <ul>
                        {requirements.map((requirement) =>
                            <li
                                style={{ textAlign: "left" }}
                                dangerouslySetInnerHTML={{ __html: replaceWithBr(requirement) }} />)}
                    </ul>
                    <h4 style={{ textAlign: "left" }}>Gruppekontrakt:</h4>
                    <Typography
                        align="left"
                        dangerouslySetInnerHTML={{ __html: replaceWithBr(groupContract.text) }}
                        marginBottom="20px" />
                </div>
                <div>
                    <img
                        src={nolekUi}
                        alt="Nolek UI"
                        width="600px"
                        height="300px"
                        style={{ marginBottom: "20px" }} />
                    <img
                        src={arkitekturdiagram}
                        alt="Arkitekturdiagram"
                        width="600px"
                        height="500px"
                        style={{ marginBottom: "20px" }} />
                    <img
                        src={domænediagram}
                        alt="Domønediagram"
                        width="600px"
                        height="600px" />
                </div>
            </div>
            :
            <CircularProgress />
        }
    </>
}

export interface TextResponse {
    text: string;
}
