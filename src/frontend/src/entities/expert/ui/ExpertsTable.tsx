import {
  CustomTablePagination,
  PagedList,
  utcStringToLocalDateTime,
} from "@/shared";
import { Expert } from "../model/types";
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

interface ExpertsTableProps {
  experts: PagedList<Expert>;
  searchTerm?: string;
}

export const ExpertsTable = ({
  experts,
  searchTerm,
}: ExpertsTableProps) => {
  return (
    <Paper>
      <TableContainer sx={{ overflowX: "auto" }} component={Paper}>
        <Table aria-label="simple table">
          <TableHead>
            <TableRow>
              <TableCell>ФИО</TableCell>
              <TableCell>Степень</TableCell>
              <TableCell>Дата создания</TableCell>
              <TableCell>Неактуально</TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {experts.items.map((expert) => (
              <TableRow
                key={expert.id}
                sx={{ "&:last-child td, &:last-child th": { border: 0 } }}
              >
                <TableCell>
                  <Link
                    href={`/experts/${expert.id}`}
                    style={{ textDecoration: "underline" }}
                  >
                    <Highlighter
                      searchWords={[searchTerm ?? ""]}
                      autoEscape={true}
                      textToHighlight={expert.fullName}
                    />
                  </Link>
                </TableCell>
                <TableCell>
                  {expert.degree ?? "Не указано"}
                </TableCell>
                <TableCell>
                  {utcStringToLocalDateTime(expert.createdOnUtc)}
                </TableCell>
                <TableCell>
                  <Checkbox checked={expert.irrelevant} disabled />
                </TableCell>
              </TableRow>
            ))}
          </TableBody>
        </Table>
        <CustomTablePagination pagedList={experts} />
      </TableContainer>
    </Paper>
  );
};
