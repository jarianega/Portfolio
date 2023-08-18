import Table from '@mui/material/Table';
import TableBody from '@mui/material/TableBody';
import TableCell from '@mui/material/TableCell';
import TableContainer from '@mui/material/TableContainer';
import TableHead from '@mui/material/TableHead';
import TableRow from '@mui/material/TableRow';
import Paper from '@mui/material/Paper';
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
            machineLearning.fulFilmentCriteria,
            machineLearning.status,
            machineLearning.reflection,
            machineLearning.evaluation),
        createData("Software sikkerhed",
            softwareSecurity.subTarget,
            softwareSecurity.activities,
            softwareSecurity.fulFilmentCriteria,
            softwareSecurity.status,
            softwareSecurity.reflection,
            softwareSecurity.evaluation),
    ];

    return (
        <TableContainer component={Paper}>
            <Table sx={{ minWidth: 650 }} aria-label="simple table">
                <TableHead>
                    <TableRow>
                        <TableCell>Fag</TableCell>
                        <TableCell align="right">Delmål</TableCell>
                        <TableCell align="right">Aktiviteter</TableCell>
                        <TableCell align="right">Opfyldelseskriterier</TableCell>
                        <TableCell align="right">Status</TableCell>
                        <TableCell align="right">Refleksion</TableCell>
                        <TableCell align="right">Evaluering</TableCell>
                    </TableRow>
                </TableHead>
                <TableBody>
                    {rows.map((row) => (
                        <TableRow
                            key={row.subject}
                            sx={{ '&:last-child td, &:last-child th': { border: 0 } }}
                        >
                            <TableCell component="th" scope="row">
                                {row.subject}
                            </TableCell>
                            <TableCell align="right">{row.subTarget}</TableCell>
                            <TableCell align="right">{row.activities}</TableCell>
                            <TableCell align="right">{row.fulfilmentCriteria}</TableCell>
                            <TableCell align="right">{row.status}</TableCell>
                            <TableCell align="right">{row.reflection}</TableCell>
                            <TableCell align="right">{row.evaluation}</TableCell>
                        </TableRow>
                    ))}
                </TableBody>
            </Table>
        </TableContainer>
    );
}

interface LearningPlanBySubject {
    subTarget: string,
    activities: string,
    fulFilmentCriteria: string,
    status: string,
    reflection: string,
    evaluation: string
}

export interface LearningPlansByWeekNumbers {
    weekNumbers: string,
    machineLearning: LearningPlanBySubject,
    softwareSecurity: LearningPlanBySubject
}
