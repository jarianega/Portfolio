import { useState } from "react";
import BlogPostComponent from "../components/BlogPostComponent";
import TagFilterComponent from "../components/TagFilterComponent";
import { useGetRequest } from "../hooks/requests";
import CircularProgress from '@mui/material/CircularProgress';

export default function Blog() {
    const blogPosts = useGetRequest<BlogPost[]>("blog/posts");
    const [selectedTag, setSelectedTag] = useState<string>();

    return <>
        <h1>Blog</h1>
        {blogPosts ? <>
            <TagFilterComponent
                data={blogPosts}
                selected={selectedTag}
                onChange={(e) => setSelectedTag(e.target.value)} />
            <div
                style={{
                    marginTop: "50px",
                    display: "grid"
                }}>
                {blogPosts.map((blogPost) => {
                    if (!selectedTag || blogPost.tags.includes(selectedTag)) {
                        return <BlogPostComponent
                            blogPost={blogPost}
                            isOpen={false} />;
                    }
                })}
            </div>
        </>
            :
            <CircularProgress />
        }
    </>
}

export interface BlogPost {
    date: string,
    text: string,
    tags: string[],
    images: Image[] | null
}

export interface Image {
    relativePath: string,
    title: string
}
