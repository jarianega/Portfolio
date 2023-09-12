import { Typography } from '@mui/material';
import arkitekturdiagramFrontend from '/arkitekturdiagram-frontend.png';
import arkitekturdiagramReverseProxy from '/arkitekturdiagram-reverse-proxy.png';
import arkitekturdiagramBackend from '/arkitekturdiagram-backend.png';
import { useGetRequest } from '../../hooks/requests';
import { replaceWithBr } from '../../components/BlogPostComponent';

export default function Project() {
    const infoText = useGetRequest<TextResponse>("project/info");
    const requirements = useGetRequest<TextResponse>("project/requirements");

    return <>
        <h1>Projekt i samarbejde med Nolek</h1>
        <div
            style={{
                display: "flex",

            }}>
            <div>
                {infoText && <Typography
                    align="left"
                    dangerouslySetInnerHTML={{ __html: replaceWithBr(infoText.text) }}
                    marginBottom="20px" />}
                {requirements && <Typography
                    align="left"
                    dangerouslySetInnerHTML={{ __html: replaceWithBr(requirements.text) }} />}
            </div>
            <div>
                {/*<a href="/projekt/frontend">*/}
                    <img
                        src={arkitekturdiagramFrontend}
                        alt="Arkitekturdiagram frontend"
                        width="850px"
                        height="200px" />
                {/*</a>*/}
                {/*<a href="/projekt/reverse-proxy">*/}
                    <img
                        src={arkitekturdiagramReverseProxy}
                        alt="Arkitekturdiagram revers proxy"
                        width="850px"
                        height="190px" />
                {/*</a>*/}
                {/*<a href="/projekt/backend">*/}
                    <img
                        src={arkitekturdiagramBackend}
                        alt="Arkitekturdiagram backend"
                        width="850px"
                        height="370px" />
                {/*</a>*/}
            </div>
        </div>
    </>
}

export interface TextResponse {
    text: string;
}
