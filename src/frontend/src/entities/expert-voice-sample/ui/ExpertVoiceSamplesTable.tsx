import {
  CustomTablePagination,
  PagedList,
  utcStringToLocalDateTime,
} from "@/shared";
import { ExpertVoiceSample } from "../model/types";
import Table from "@mui/material/Table";
import TableBody from "@mui/material/TableBody";
import TableCell from "@mui/material/TableCell";
import TableContainer from "@mui/material/TableContainer";
import TableHead from "@mui/material/TableHead";
import TableRow from "@mui/material/TableRow";
import Paper from "@mui/material/Paper";
import { Checkbox } from "@mui/material";
import mime from "mime";
import Link from "next/link";

interface ExpertVoiceSamplesTableProps {
  expertVoiceSamples: PagedList<ExpertVoiceSample>;
}

export const ExpertVoiceSamplesTable = ({
  expertVoiceSamples,
}: ExpertVoiceSamplesTableProps) => {
  return (
    <Paper>
      <TableContainer sx={{ overflowX: "auto" }} component={Paper}>
        <Table aria-label="simple table">
          <TableHead>
            <TableRow>
              <TableCell>Название</TableCell>
              <TableCell>Файл</TableCell>
              <TableCell>Дата создания</TableCell>
              <TableCell>Неактуально</TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {expertVoiceSamples.items.map((expertVoiceSample) => (
              <TableRow
                key={expertVoiceSample.id}
                sx={{ "&:last-child td, &:last-child th": { border: 0 } }}
              >
                <TableCell>
                  <Link
                    href={`/expert-voice-samples/${expertVoiceSample.id}`}
                    style={{ textDecoration: "underline" }}
                  >
                    {expertVoiceSample.fileName}
                  </Link>
                </TableCell>
                <TableCell>
                  <audio
                    src={`data:${mime.getType(expertVoiceSample.fileName)};base64,${expertVoiceSample.fileContent}`}
                    controls
                    style={{width: "250px"}}
                  />
                </TableCell>
                <TableCell>
                  {utcStringToLocalDateTime(expertVoiceSample.createdOnUtc)}
                </TableCell>
                <TableCell>
                  <Checkbox checked={expertVoiceSample.irrelevant} disabled />
                </TableCell>
              </TableRow>
            ))}
          </TableBody>
        </Table>
        <CustomTablePagination pagedList={expertVoiceSamples} />
      </TableContainer>
    </Paper>
  );
};
