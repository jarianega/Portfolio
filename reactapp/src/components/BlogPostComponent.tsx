import Button from '@mui/material/Button';
import Divider from '@mui/material/Divider';
import Container from '@mui/material/Container';
import { useState } from 'react';
import { BlogPost } from '../pages/blog';

export default function BlogPostComponent(props: { blogPost: BlogPost, isOpen: boolean }) {
    const [isOpen, setIsOpen] = useState(props.isOpen);
    const blogPost = props.blogPost;

    return <Container
        style={{
            paddingBottom: "50px",
            width: "750px"
        }}>
        <Divider
            style={{
                backgroundColor: "white",
                width: "100%",
                marginBottom: "50px"
            }} />
        <h3>{blogPost.date}</h3>
        {isOpen ?
            <h4
                style={{
                    fontWeight: "normal",
                    textAlign: "justify"
                }}
                dangerouslySetInnerHTML={{ __html: replaceWithBr(blogPost.text) }} />
            :
            <h4
                style={{
                    fontWeight: "normal",
                    textAlign: "justify"
                }}>{`${blogPost.text.substring(0, 270)}...`}</h4>}
        {isOpen && blogPost.images &&
            blogPost.images.map((image, index) =>
                <img
                    key={index}
                    src={`/${image.relativePath}`}
                    alt={image.title}
                    width="100%" />)}
        {isOpen &&
            <h6
                style={{
                    display: "flex",
                    //justifyContent: "center",
                    marginBottom: "5px"
                }}>
                {`Tags: ${blogPost.tags.join(", ")}`}
            </h6>
        }
        <Button
            variant="text"
            onClick={() => setIsOpen(!isOpen)}
        >
            {isOpen ? "Læs mindre" : "Læs mere"}
        </Button>
    </Container>
}

export function replaceWithBr(text: string) {
    return text.replace(/\n/g, "<br />").replace(/\t/g, "&nbsp;")
}
