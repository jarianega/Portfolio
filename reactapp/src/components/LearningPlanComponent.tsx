import Table from '@mui/material/Table';
import TableBody from '@mui/material/TableBody';
import TableCell from '@mui/material/TableCell';
import TableContainer from '@mui/material/TableContainer';
import TableHead from '@mui/material/TableHead';
import TableRow from '@mui/material/TableRow';
import Paper from '@mui/material/Paper';
import Container from '@mui/material/Container/Container';
import { replaceWithBr } from './BlogPostComponent';
export default function LearningPlanComponent(props: { learningPlan: LearningPlansByWeekNumbers }) {
    function createData(
        subject: string,
        subTarget: string,
        activities: string,
        fulfilmentCriteria: string,
        status: string,
        reflection: string,
        evaluation: string
    ) {
        return {
            subject, subTarget, activities, fulfilmentCriteria, status, reflection, evaluation
        };
    }

    const machineLearning = props.learningPlan.machineLearning;
    const softwareSecurity = props.learningPlan.softwareSecurity;

    const rows = [
        createData("Machine learning",
            machineLearning.subTarget,
            machineLearning.activities,
            machineLearning.fulfilmentCriteria,
            machineLearning.status,
            machineLearning.reflection,
            machineLearning.evaluation),
        createData("Software sikkerhed",
            softwareSecurity.subTarget,
            softwareSecurity.activities,
            softwareSecurity.fulfilmentCriteria,
            softwareSecurity.status,
            softwareSecurity.reflection,
            softwareSecurity.evaluation),
    ];

    return <Container style={{ paddingBlockEnd: "50px" }}>
        <h2>{props.learningPlan.weekNumbers}</h2>
        <TableContainer component={Paper}>
            <Table sx={{ minWidth: 650 }} aria-label="simple table">
                <TableHead>
                    <TableRow>
                        <TableCell align="center">Fag</TableCell>
                        <TableCell align="center">Delmål</TableCell>
                        <TableCell align="center">Aktiviteter</TableCell>
                        <TableCell align="center">Opfyldelseskriterier</TableCell>
                        <TableCell align="center">Status</TableCell>
                        <TableCell align="center">Refleksion</TableCell>
                        <TableCell align="center">Evaluering</TableCell>
                    </TableRow>
                </TableHead>
                <TableBody>
                    {rows.map((row) => (
                        <>
                            <TableRow
                                key={row.subject}
                                sx={{ '&:last-child td, &:last-child th': { border: 0 } }}
                            >
                                <TableCell component="th" scope="row">
                                    {row.subject}
                                </TableCell>
                                <TableCell dangerouslySetInnerHTML={{ __html: replaceWithBr(row.subTarget) }} />
                                <TableCell dangerouslySetInnerHTML={{ __html: replaceWithBr(row.activities) }} />
                                <TableCell dangerouslySetInnerHTML={{ __html: replaceWithBr(row.fulfilmentCriteria) }} />
                                <TableCell dangerouslySetInnerHTML={{ __html: replaceWithBr(row.status) }} />
                                <TableCell dangerouslySetInnerHTML={{ __html: replaceWithBr(row.reflection) }} />
                                <TableCell dangerouslySetInnerHTML={{ __html: replaceWithBr(row.evaluation) }} />
                            </TableRow>
                        </>))}
                </TableBody >
            </Table>
        </TableContainer >
    </Container >
}

interface LearningPlanBySubject {
    subTarget: string,
    activities: string,
    fulfilmentCriteria: string,
    status: string,
    reflection: string,
    evaluation: string
}

export interface LearningPlansByWeekNumbers {
    weekNumbers: string,
    machineLearning: LearningPlanBySubject,
    softwareSecurity: LearningPlanBySubject
}
