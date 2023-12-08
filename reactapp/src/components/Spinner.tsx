import CircularProgress from "@mui/material/CircularProgress/CircularProgress";
import Typography from "@mui/material/Typography/Typography";

export default function Spinner() {
    return <>
    <CircularProgress />
    <Typography>
        (Serveren kan være kold, det kan derfor tage lidt tid)
    </Typography>
    </>
}