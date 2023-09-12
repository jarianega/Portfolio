import { Typography } from '@mui/material';
import domænediagram from '/domænediagram.png';
import { useGetRequest } from '../../hooks/requests';
import { TextResponse } from './index.tsx';
import { replaceWithBr } from '../../components/BlogPostComponent.tsx';

export default function Backend() {
    const text = useGetRequest<TextResponse>("project/backend");

    return <>
        <div
            style={{
                display: "flex",

            }}>
            {text && <Typography
                align="left"
                dangerouslySetInnerHTML={{ __html: replaceWithBr(text.text) }} />}
            <div>
                <img
                    src={domænediagram}
                    alt="Domænediagram"
                    width="750px"
                    height="700px" />
            </div>
        </div>
    </>
}
