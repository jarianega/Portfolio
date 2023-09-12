import { Typography } from '@mui/material';
import nolekUi from '/nolek-ui.png';
import domænediagram from '/domænediagram.png';
import { useGetRequest } from '../../hooks/requests';
import { TextResponse } from './index.tsx';
import { replaceWithBr } from '../../components/BlogPostComponent.tsx';

export default function Frontend() {
    const text = useGetRequest<TextResponse>("project/frontend");

    return <>
        <div
            style={{
                display: "flex"
            }}>
            {text && <Typography
                align="left"
                dangerouslySetInnerHTML={{ __html: replaceWithBr(text.text) }} />}
            <div
                style={{
                    marginLeft: "20px"
                }}>
                <img
                    src={nolekUi}
                    alt="Nolek UI"
                    width="650px"
                    height="400px"
                    style={{
                        marginBottom: "20px"
                    } } />
                <img
                    src={domænediagram}
                    alt="Domænediagram"
                    width="550px"
                    height="500px" />
            </div>
        </div>
    </>
}
