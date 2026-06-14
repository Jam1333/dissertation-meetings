import {
  CustomTablePagination,
  PagedList,
  utcStringToLocalDateTime,
} from "@/shared";
import { CouncilMember } from "../model/types";
import Table from "@mui/material/Table";
import TableBody from "@mui/material/TableBody";
import TableCell from "@mui/material/TableCell";
import TableContainer from "@mui/material/TableContainer";
import TableHead from "@mui/material/TableHead";
import TableRow from "@mui/material/TableRow";
import Paper from "@mui/material/Paper";
import { Checkbox } from "@mui/material";
import Link from "next/link";

interface CouncilMembersTableProps {
  councilMembers: PagedList<CouncilMember>;
}

export const CouncilMembersTable = ({
  councilMembers,
}: CouncilMembersTableProps) => {
  return (
    <Paper>
      <TableContainer sx={{ overflowX: "auto" }} component={Paper}>
        <Table aria-label="simple table">
          <TableHead>
            <TableRow>
              <TableCell>Эксперт</TableCell>
              <TableCell>Роль</TableCell>
              <TableCell>Дата создания</TableCell>
              <TableCell>Неактуально</TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {councilMembers.items.map((councilMember) => (
              <TableRow
                key={councilMember.id}
                sx={{ "&:last-child td, &:last-child th": { border: 0 } }}
              >
                <TableCell>
                  <Link
                    href={`/council-members/${councilMember.id}`}
                    style={{ textDecorationLine: "underline" }}
                  >
                    {councilMember.expert.fullName}
                  </Link>
                </TableCell>
                <TableCell>{councilMember.councilMemberRole.name}</TableCell>
                <TableCell>
                  {utcStringToLocalDateTime(councilMember.createdOnUtc)}
                </TableCell>
                <TableCell>
                  <Checkbox checked={councilMember.irrelevant} disabled />
                </TableCell>
              </TableRow>
            ))}
          </TableBody>
        </Table>
        <CustomTablePagination pagedList={councilMembers} />
      </TableContainer>
    </Paper>
  );
};
