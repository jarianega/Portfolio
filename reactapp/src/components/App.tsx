import './App.css'
import MenuLayoutComponent from '../components/MenuLayoutComponent'
import Blog from '../pages/blog';
import LearningPlan from '../pages/learning-plan';
import Litterature from '../pages/litterature';
import LearningGoals from '../pages/learning-goals';

export default function App() {

    return (
        <MenuLayoutComponent>
            {window.location.pathname == "/" && <h1>Velkommen</h1>}
            {window.location.pathname == "/blog" && <Blog />}
            {window.location.pathname == "/laeringsplan" && <LearningPlan />}
            {window.location.pathname == "/laeringsmaal" && <LearningGoals />}
            {window.location.pathname == "/litteratur" && <Litterature />}
        </MenuLayoutComponent>
    )
}
