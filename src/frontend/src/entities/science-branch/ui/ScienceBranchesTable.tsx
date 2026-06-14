import {
  CustomTablePagination,
  PagedList,
  utcStringToLocalDateTime,
} from "@/shared";
import { ScienceBranch } from "../model/types";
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

interface ScienceBranchesTableProps {
  scienceBranches: PagedList<ScienceBranch>;
  searchTerm?: string;
}

export const ScienceBranchesTable = ({
  scienceBranches,
  searchTerm,
}: ScienceBranchesTableProps) => {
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
            {scienceBranches.items.map((scienceBranch) => (
              <TableRow
                key={scienceBranch.id}
                sx={{ "&:last-child td, &:last-child th": { border: 0 } }}
              >
                <TableCell>
                  <Link
                    href={`/science-branches/${scienceBranch.id}`}
                    style={{ textDecoration: "underline" }}
                  >
                    <Highlighter
                      searchWords={[searchTerm ?? ""]}
                      autoEscape={true}
                      textToHighlight={scienceBranch.name}
                    />
                  </Link>
                </TableCell>
                <TableCell>
                  {utcStringToLocalDateTime(scienceBranch.createdOnUtc)}
                </TableCell>
                <TableCell>
                  <Checkbox checked={scienceBranch.irrelevant} disabled />
                </TableCell>
              </TableRow>
            ))}
          </TableBody>
        </Table>
        <CustomTablePagination pagedList={scienceBranches} />
      </TableContainer>
    </Paper>
  );
};
