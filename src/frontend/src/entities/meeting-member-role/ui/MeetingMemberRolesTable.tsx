import {
  CustomTablePagination,
  PagedList,
  utcStringToLocalDateTime,
} from "@/shared";
import { MeetingMemberRole } from "../model/types";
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

interface MeetingMemberRolesTableProps {
  meetingMemberRoles: PagedList<MeetingMemberRole>;
  searchTerm?: string;
}

export const MeetingMemberRolesTable = ({
  meetingMemberRoles: councilMemberRoles,
  searchTerm,
}: MeetingMemberRolesTableProps) => {
  return (
    <Paper>
      <TableContainer sx={{ overflowX: "auto" }} component={Paper}>
        <Table aria-label="simple table">
          <TableHead>
            <TableRow>
              <TableCell>Название</TableCell>
              <TableCell>Дата создания</TableCell>
              <TableCell>Неактуально</TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {councilMemberRoles.items.map((councilMemberRole) => (
              <TableRow
                key={councilMemberRole.id}
                sx={{ "&:last-child td, &:last-child th": { border: 0 } }}
              >
                <TableCell>
                  <Link
                    href={`/meeting-member-roles/${councilMemberRole.id}`}
                    style={{ textDecoration: "underline" }}
                  >
                    <Highlighter
                      searchWords={[searchTerm ?? ""]}
                      autoEscape={true}
                      textToHighlight={councilMemberRole.name}
                    />
                  </Link>
                </TableCell>
                <TableCell>
                  {utcStringToLocalDateTime(councilMemberRole.createdOnUtc)}
                </TableCell>
                <TableCell>
                  <Checkbox checked={councilMemberRole.irrelevant} disabled />
                </TableCell>
              </TableRow>
            ))}
          </TableBody>
        </Table>
        <CustomTablePagination pagedList={councilMemberRoles} />
      </TableContainer>
    </Paper>
  );
};
