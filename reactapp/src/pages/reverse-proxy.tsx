import { Typography } from '@mui/material';
import { useGetRequest } from '../hooks/requests.ts';
import { TextResponse } from './project.tsx';
import { replaceWithBr } from '../components/BlogPostComponent.tsx';
import sekvensdiagram1 from '/sekvensdiagram1.png';
import sekvensdiagram2 from '/sekvensdiagram2.png';
import forbindelser from '/forbindelser ml sikkerhed og mlnet.png';
import reverseProxy from '/reverse proxy.png';
import Spinner from '../components/Spinner.tsx';

export default function ReverseProxy() {
    const proxyText = useGetRequest<TextResponse>("project/reverse-proxy");

    return <>
        <h1>Reverse proxy</h1>
        {proxyText ? <>
            <div
                style={{
                    display: "flex",
                    gap: "20px"
                }}>

                <Typography dangerouslySetInnerHTML={{ __html: replaceWithBr(proxyText.text) }} width="600px" align="left" />

                <div>
                    <div>
                        <Typography
                            width="600px"
                            style={{ fontSize: "0.8rem" }}>
                            Nedenfor ses en tegning (hentet fra wikipedia) af hvordan en reverse proxy helt overordnet fungerer/er placeret.
                        </Typography>
                        <img
                            src={reverseProxy}
                            alt="Reverse proxy"
                            width="600px"
                            height="300px" />
                    </div>

                    <div style={{
                        marginTop: "20px"
                    }}>
                        <Typography
                            width="600px"
                            style={{ fontSize: "0.8rem" }}>
                            Nedenfor ses sekvensdiagrammer af, hvordan min proxy med ML modellen overordnet fungerer.
                        </Typography>
                        <img
                            src={sekvensdiagram1}
                            alt="Sekvensdiagram reverse proxy"
                            width="600px"
                            height="300px" />
                    </div>
                    <div style={{
                        marginTop: "10px"
                    }}>
                        <img
                            src={sekvensdiagram2}
                            alt="Sekvensdiagram reverse proxy"
                            width="600px"
                            height="300px" />
                    </div>
                </div>

            </div>

            <div style={{
                marginTop: "40px"
            }}>
                <Typography>
                    Nedenfor ses en tegning af mulige webapplikationstrusler koblet sammen med ML.NET 'tasks' (machine learning modeller), som eventuelt ville kunne bruges til at opsnappe trusler i en reverse proxy som min. For mere info om hver af emnerne se menupunkterne Software sikkerhed og Machine learning.
                </Typography>
                <div style={{
                    marginTop: "10px"
                }}>
                    <img
                        src={forbindelser}
                        alt="Idéer til mulige ML modeller til at opsnappe mulige webapplikationstrusler"
                        width="600px"
                        height="520px" />
                </div>
            </div>
        </>
            :
            <Spinner />
        }
    </>
}
