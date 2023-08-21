import './App.css'
import MenuLayoutComponent from '../components/MenuLayoutComponent'
import Blog from '../pages/blog';
import LearningPlan from '../pages/learning-plan';
import Litterature from '../pages/litterature';
import LearningGoals from '../pages/learning-goals';
import { ThemeProvider, createTheme } from '@mui/material/styles';
import CssBaseline from '@mui/material/CssBaseline';

const darkTheme = createTheme({
    palette: {
        mode: 'dark',
    },
});

export default function App() {

    return (
        <ThemeProvider theme={darkTheme}>
            <CssBaseline />
            <MenuLayoutComponent>
                {window.location.pathname == "/" && <h1>Velkommen</h1>}
                {window.location.pathname == "/blog" && <Blog />}
                {window.location.pathname == "/laeringsplan" && <LearningPlan />}
                {window.location.pathname == "/laeringsmaal" && <LearningGoals />}
                {window.location.pathname == "/litteratur" && <Litterature />}
            </MenuLayoutComponent>
        </ThemeProvider>
    )
}
