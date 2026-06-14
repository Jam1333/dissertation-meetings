import {
  base64ToFileString,
  CustomTablePagination,
  PagedList,
  utcStringToLocalDateTime,
} from "@/shared";
import { ResearcherVoiceSample } from "../model/types";
import Table from "@mui/material/Table";
import TableBody from "@mui/material/TableBody";
import TableCell from "@mui/material/TableCell";
import TableContainer from "@mui/material/TableContainer";
import TableHead from "@mui/material/TableHead";
import TableRow from "@mui/material/TableRow";
import Paper from "@mui/material/Paper";
import { Checkbox } from "@mui/material";
import Link from "next/link";

interface ResearcherVoiceSamplesTableProps {
  researcherVoiceSamples: PagedList<ResearcherVoiceSample>;
}

export const ResearcherVoiceSamplesTable = ({
  researcherVoiceSamples,
}: ResearcherVoiceSamplesTableProps) => {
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
            {researcherVoiceSamples.items.map((researcherVoiceSample) => (
              <TableRow
                key={researcherVoiceSample.id}
                sx={{ "&:last-child td, &:last-child th": { border: 0 } }}
              >
                <TableCell>
                  <Link
                    href={`/researcher-voice-samples/${researcherVoiceSample.id}`}
                    style={{ textDecoration: "underline" }}
                  >
                    {researcherVoiceSample.fileName}
                  </Link>
                </TableCell>
                <TableCell>
                  <audio
                    src={base64ToFileString(
                      researcherVoiceSample.fileContent,
                      researcherVoiceSample.fileName,
                    )}
                    controls
                    style={{ width: "250px" }}
                  />
                </TableCell>
                <TableCell>
                  {utcStringToLocalDateTime(researcherVoiceSample.createdOnUtc)}
                </TableCell>
                <TableCell>
                  <Checkbox
                    checked={researcherVoiceSample.irrelevant}
                    disabled
                  />
                </TableCell>
              </TableRow>
            ))}
          </TableBody>
        </Table>
        <CustomTablePagination pagedList={researcherVoiceSamples} />
      </TableContainer>
    </Paper>
  );
};
