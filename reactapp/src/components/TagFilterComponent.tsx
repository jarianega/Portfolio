
import { FormControl, InputLabel, MenuItem, Select } from '@mui/material';
import { BlogPost } from '../pages/blog';
import { uniq } from 'lodash';

export default function TagFilterComponent(props: { data: BlogPost[], selected: string | undefined, onChange: (e: any) => void }) {
    const tags = props.data.flatMap((blogPost) => blogPost.tags);
    const uniqueTags = uniq(tags);

    return <FormControl
        style={{
            width: "30%"
        }}>
        <InputLabel>Tag</InputLabel>
        <Select
            value={props.selected}
            onChange={props.onChange}
        >
            {uniqueTags.map((tag) => <MenuItem value={tag}>{tag}</MenuItem>)}
        </Select>
    </FormControl>
}
