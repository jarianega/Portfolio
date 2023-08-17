import Button from '@mui/material/Button';
import Divider from '@mui/material/Divider';
import Container from '@mui/material/Container';
import { useState } from 'react';
export default function BlogPostSnippetsComponent() {
    const blogTexts = [
        "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa",
        "bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb",
        "ccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccc"
    ];

    return < div
        style={{
            display: "grid"
        }}>
        {blogTexts.map((text) => {
            return <BlogPostComponent
                text={text}
                isOpen={false} />
        })}
    </div>
}

function BlogPostComponent(props: { text: string, isOpen: boolean }) {
    const [isOpen, setIsOpen] = useState(props.isOpen);

    return <Container
        style={{
            paddingBottom: "50px",
            width: "1000px"
        } }>
        <Divider
            style={{
                backgroundColor: "white",
                width: "100%",
                marginBottom: "50px"
            }} />
        <h4>{isOpen ? props.text : props.text.substring(0, 100)}</h4>
        <Button
            variant="text"
            onClick={() => setIsOpen(!isOpen)}
        >
            {isOpen ? "Læs mindre" : "Læs mere"}
        </Button>
    </Container>
}
