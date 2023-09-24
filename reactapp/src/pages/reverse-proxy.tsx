import { Typography } from '@mui/material';
import { useGetRequest } from '../hooks/requests.ts';
import { TextResponse } from './project.tsx';
import { replaceWithBr } from '../components/BlogPostComponent.tsx';
import sekvensdiagram1 from '/sekvensdiagram1.png';
import sekvensdiagram2 from '/sekvensdiagram2.png';
import CircularProgress from '@mui/material/CircularProgress';

export default function ReverseProxy() {
    const text = useGetRequest<TextResponse>("project/reverse-proxy");

    return <>

        {text ? <>
            <div
            //style={{
            //  display: "flex",

            //}}
            >
                <Typography dangerouslySetInnerHTML={{ __html: replaceWithBr(text.text) }} width="600px" />
                <div style={{
                    marginTop: "20px"
                }}>
                    <img
                        src={sekvensdiagram1}
                        alt="Sekvensdiagram reverse proxy"
                        width="600px"
                        height="300px" />
                </div>
                <div style={{
                    marginTop: "20px"
                }}>
                    <img
                        src={sekvensdiagram2}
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
