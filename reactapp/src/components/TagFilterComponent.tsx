
import { FormControl, InputLabel, MenuItem, Select } from '@mui/material';
import { BlogPost } from '../pages/blog';

export default function TagFilterComponent(props: { data: BlogPost[], selected: string | undefined, onChange: (e: any) => void }) {
    const tags = props.data.flatMap((blogPost) => blogPost.tags.map((tag) => tag));

    return <FormControl
        style={{
            width: "30%"
        }}>
        <InputLabel>Tag</InputLabel>
        <Select
            value={props.selected}
            onChange={props.onChange}
        >
            {tags.map((tag) => <MenuItem value={tag}>{tag}</MenuItem>)}
        </Select>
    </FormControl>
}
