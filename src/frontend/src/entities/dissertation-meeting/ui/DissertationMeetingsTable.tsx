import {
  CustomTablePagination,
  PagedList,
  utcStringToLocalDateTime,
} from "@/shared";
import { DissertationMeeting } from "../model/types";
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

interface DissertationMeetingsTableProps {
  dissertationMeetings: PagedList<DissertationMeeting>;
  searchTerm?: string;
}

export const DissertationMeetingsTable = ({
  dissertationMeetings,
  searchTerm,
}: DissertationMeetingsTableProps) => {
  return (
    <Paper>
      <TableContainer sx={{ overflowX: "auto" }} component={Paper}>
        <Table aria-label="simple table">
          <TableHead>
            <TableRow>
              <TableCell>Тема</TableCell>
              <TableCell>Соискатель</TableCell>
              <TableCell>Диссертационный совет</TableCell>
              <TableCell>Дата защиты</TableCell>
              <TableCell>Дата создания</TableCell>
              <TableCell>Неактуально</TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {dissertationMeetings.items.map((dissertationMeeting) => (
              <TableRow
                key={dissertationMeeting.id}
                sx={{ "&:last-child td, &:last-child th": { border: 0 } }}
              >
                <TableCell>
                  <Link
                    href={`/dissertation-meetings/${dissertationMeeting.id}`}
                    style={{ textDecoration: "underline" }}
                  >
                    <Highlighter
                      searchWords={[searchTerm ?? ""]}
                      autoEscape={true}
                      textToHighlight={dissertationMeeting.topic}
                    />
                  </Link>
                </TableCell>
                <TableCell>
                  {`${dissertationMeeting.applicant.researcher.fullName} (${dissertationMeeting.applicant.degree})`}
                </TableCell>
                <TableCell>
                  {dissertationMeeting.councilSpeciality.council.cipher}
                </TableCell>
                <TableCell>
                  {utcStringToLocalDateTime(
                    dissertationMeeting.defenceDateTime,
                  )}
                </TableCell>
                <TableCell>
                  {utcStringToLocalDateTime(dissertationMeeting.createdOnUtc)}
                </TableCell>
                <TableCell>
                  <Checkbox checked={dissertationMeeting.irrelevant} disabled />
                </TableCell>
              </TableRow>
            ))}
          </TableBody>
        </Table>
        <CustomTablePagination pagedList={dissertationMeetings} />
      </TableContainer>
    </Paper>
  );
};
