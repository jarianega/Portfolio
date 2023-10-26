import './App.css'
import MenuLayoutComponent from '../components/MenuLayoutComponent'
import Blog from '../pages/blog';
import LearningPlan from '../pages/learning-plan';
import Litterature from '../pages/litterature';
import LearningGoals from '../pages/learning-goals';
import { ThemeProvider, createTheme } from '@mui/material/styles';
import CssBaseline from '@mui/material/CssBaseline';
import Project from '../pages/project';
import ReverseProxy from '../pages/reverse-proxy';
import Home from '../pages';
import MachineLearning from '../pages/machine-learning';
import SoftwareSecurity from '../pages/software-security';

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
                {window.location.pathname == "/" && <Home />}
                {window.location.pathname == "/blog" && <Blog />}
                {window.location.pathname == "/laeringsplan" && <LearningPlan />}
                {window.location.pathname == "/laeringsmaal" && <LearningGoals />}
                {window.location.pathname == "/litteratur" && <Litterature />}
                {window.location.pathname == "/projekt" && <Project />}
                {window.location.pathname == "/reverse-proxy" && <ReverseProxy />}
                {window.location.pathname == "/software-security" && <SoftwareSecurity />}
                {window.location.pathname == "/machine-learning" && <MachineLearning />}
            </MenuLayoutComponent>
        </ThemeProvider>
    )
}

//function Home() {
//    return <>Github links</>
//}
