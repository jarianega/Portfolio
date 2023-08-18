import Button from '@mui/material/Button';
import Divider from '@mui/material/Divider';
import Container from '@mui/material/Container';
import { useGetRequest } from '../hooks/requests';
import { useState } from 'react';

export default function BlogPostSnippetsComponent() {
    const blogPosts = useGetRequest<BlogPost[]>("blog/posts", []);

    return < div
        style={{
            display: "grid"
        }}>
        {blogPosts.map((blogPost) => {
            return <BlogPostComponent
                date={blogPost.date}
                text={blogPost.text}
                isOpen={false} />
        })}
    </div>
}

function BlogPostComponent(props: { date: string, text: string, isOpen: boolean }) {
    const [isOpen, setIsOpen] = useState(props.isOpen);

    return <Container
        style={{
            paddingBottom: "50px",
            width: "1000px"
        }}>
        <Divider
            style={{
                backgroundColor: "white",
                width: "100%",
                marginBottom: "50px"
            }} />
        <h3>{props.date}</h3>
        <h4>{isOpen ? props.text : props.text.substring(0, 100)}</h4>
        <Button
            variant="text"
            onClick={() => setIsOpen(!isOpen)}
        >
            {isOpen ? "Læs mindre" : "Læs mere"}
        </Button>
    </Container>
}

interface BlogPost {
    date: string,
    text: string
}
