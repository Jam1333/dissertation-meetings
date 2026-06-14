import {
  CustomTablePagination,
  PagedList,
  utcStringToLocalDateTime,
} from "@/shared";
import { jobStatusRU, TranscriptJob } from "../model/types";
import Table from "@mui/material/Table";
import TableBody from "@mui/material/TableBody";
import TableCell from "@mui/material/TableCell";
import TableContainer from "@mui/material/TableContainer";
import TableHead from "@mui/material/TableHead";
import TableRow from "@mui/material/TableRow";
import Paper from "@mui/material/Paper";
import { Checkbox } from "@mui/material";
import Highlighter from "react-highlight-words";
import Link from "next/link";

interface TranscriptJobsTableProps {
  transcriptJobs: PagedList<TranscriptJob>;
  searchTerm?: string;
}

export const TranscriptJobsTable = ({
  transcriptJobs,
  searchTerm,
}: TranscriptJobsTableProps) => {
  return (
    <Paper>
      <TableContainer sx={{ overflowX: "auto" }} component={Paper}>
        <Table aria-label="simple table">
          <TableHead>
            <TableRow>
              <TableCell>Аудиофайл</TableCell>
              <TableCell>Статус</TableCell>
              <TableCell>Дата создания</TableCell>
              <TableCell>Неактуально</TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {transcriptJobs.items.map((transcriptJob) => (
              <TableRow
                key={transcriptJob.id}
                sx={{ "&:last-child td, &:last-child th": { border: 0 } }}
              >
                <TableCell>
                  <Link
                    href={`/transcript-jobs/${transcriptJob.id}`}
                    style={{ textDecoration: "underline" }}
                  >
                    <Highlighter
                      searchWords={[searchTerm ?? ""]}
                      autoEscape={true}
                      textToHighlight={transcriptJob.audioFileName}
                    />
                  </Link>
                </TableCell>
                <TableCell>{jobStatusRU[transcriptJob.status]}</TableCell>
                <TableCell>
                  {utcStringToLocalDateTime(transcriptJob.createdOnUtc)}
                </TableCell>
                <TableCell>
                  <Checkbox checked={transcriptJob.irrelevant} disabled />
                </TableCell>
              </TableRow>
            ))}
          </TableBody>
        </Table>
        <CustomTablePagination pagedList={transcriptJobs} />
      </TableContainer>
    </Paper>
  );
};
