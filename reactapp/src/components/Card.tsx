import Card from '@mui/material/Card';
import GitHubIcon from '@mui/icons-material/GitHub';
import CardContent from '@mui/material/CardContent';
import Typography from '@mui/material/Typography';
import { CardActionArea } from '@mui/material';

export default function BasicCard(props: { projectName: string, tags: string, link: string }) {
    return (
        <Card sx={{ minWidth: 275 }}>
            <CardActionArea href={ props.link}>
                <CardContent>
                    <GitHubIcon sx={{ mt: 1.5 }} />
                    <Typography variant="h5" component="div">
                        {props.projectName}
                    </Typography>
                    <Typography sx={{ mb: 1.5 }} color="text.secondary">
                        {props.tags}
                    </Typography>
                </CardContent>
            </CardActionArea>
        </Card>
    );
}
