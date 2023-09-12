import { Typography } from '@mui/material';
import { useGetRequest } from '../../hooks/requests';
import { TextResponse } from './index.tsx';
import { replaceWithBr } from '../../components/BlogPostComponent.tsx';

export default function ReverseProxy() {
    const text = useGetRequest<TextResponse>("project/reverse-proxy");

    return <>
        <div
            style={{
                display: "flex",

            }}>
            {text && <Typography dangerouslySetInnerHTML={{ __html: replaceWithBr(text.text) }} />}
            <div>
                {/*<img*/}
                {/*    src={nolekUi}*/}
                {/*    alt="Nolek UI"*/}
                {/*    width="850px"*/}
                {/*    height="370px" />*/}
            </div>
        </div>
    </>
}
