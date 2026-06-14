import {
  CustomTablePagination,
  PagedList,
  utcStringToLocalDateTime,
} from "@/shared";
import {
  MeetingMember,
  participationStatusRU,
  presenceStatusRU,
} from "../model/types";
import Table from "@mui/material/Table";
import TableBody from "@mui/material/TableBody";
import TableCell from "@mui/material/TableCell";
import TableContainer from "@mui/material/TableContainer";
import TableHead from "@mui/material/TableHead";
import TableRow from "@mui/material/TableRow";
import Paper from "@mui/material/Paper";
import { Checkbox } from "@mui/material";
import Link from "next/link";

interface MeetingMembersTableProps {
  meetingMembers: PagedList<MeetingMember>;
}

export const MeetingMembersTable = ({
  meetingMembers,
}: MeetingMembersTableProps) => {
  return (
    <Paper>
      <TableContainer sx={{ overflowX: "auto" }} component={Paper}>
        <Table aria-label="simple table">
          <TableHead>
            <TableRow>
              <TableCell>Участник заседания</TableCell>
              <TableCell>Роль</TableCell>
              <TableCell>Присутствие</TableCell>
              <TableCell>Участие</TableCell>
              <TableCell>Дата создания</TableCell>
              <TableCell>Неактуально</TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {meetingMembers.items.map((meetingMember) => (
              <TableRow
                key={meetingMember.id}
                sx={{ "&:last-child td, &:last-child th": { border: 0 } }}
              >
                <TableCell>
                  <Link
                    href={`/meeting-members/${meetingMember.id}`}
                    style={{ textDecoration: "underline" }}
                  >
                    {meetingMember.councilMember.expert.fullName} (
                    {meetingMember.councilMember.councilMemberRole.name})
                  </Link>
                </TableCell>
                <TableCell>{meetingMember.meetingMemberRole.name}</TableCell>
                <TableCell>
                  {presenceStatusRU[meetingMember.presenceInPerson]}
                </TableCell>
                <TableCell>
                  {participationStatusRU[meetingMember.participationStatus]}
                </TableCell>
                <TableCell>
                  {utcStringToLocalDateTime(meetingMember.createdOnUtc)}
                </TableCell>
                <TableCell>
                  <Checkbox checked={meetingMember.irrelevant} disabled />
                </TableCell>
              </TableRow>
            ))}
          </TableBody>
        </Table>
        <CustomTablePagination pagedList={meetingMembers} />
      </TableContainer>
    </Paper>
  );
};
