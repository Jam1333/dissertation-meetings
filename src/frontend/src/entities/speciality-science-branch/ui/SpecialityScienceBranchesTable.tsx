import {
  CustomTablePagination,
  PagedList,
  utcStringToLocalDateTime,
} from "@/shared";
import { SpecialityScienceBranch } from "../model/types";
import Table from "@mui/material/Table";
import TableBody from "@mui/material/TableBody";
import TableCell from "@mui/material/TableCell";
import TableContainer from "@mui/material/TableContainer";
import TableHead from "@mui/material/TableHead";
import TableRow from "@mui/material/TableRow";
import Paper from "@mui/material/Paper";
import { Checkbox, Typography } from "@mui/material";
import Link from "next/link";

interface SpecialityScienceBranchesTableProps {
  specialityScienceBranches: PagedList<SpecialityScienceBranch>;
  searchTerm?: string;
}

export const SpecialityScienceBranchesTable = ({
  specialityScienceBranches,
}: SpecialityScienceBranchesTableProps) => {
  return (
    <Paper>
      <TableContainer sx={{ overflowX: "auto" }} component={Paper}>
        <Table aria-label="simple table">
          <TableHead>
            <TableRow>
              <TableCell>Шифр</TableCell>
              <TableCell>Название</TableCell>
              <TableCell>Дата создания</TableCell>
              <TableCell>Неактуально</TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {specialityScienceBranches.items.map((specialityScienceBranch) => (
              <TableRow
                key={specialityScienceBranch.id}
                sx={{ "&:last-child td, &:last-child th": { border: 0 } }}
              >
                <TableCell>
                  <Typography>
                    {specialityScienceBranch.scientificSpeciality.cipher}
                  </Typography>
                </TableCell>
                <TableCell>
                  <Link
                    href={`/speciality-science-branches/${specialityScienceBranch.id}`}
                    style={{ textDecoration: "underline" }}
                  >
                    <Typography>
                      {specialityScienceBranch.scienceBranch.name}
                    </Typography>
                  </Link>
                </TableCell>
                <TableCell>
                  {utcStringToLocalDateTime(
                    specialityScienceBranch.createdOnUtc,
                  )}
                </TableCell>
                <TableCell>
                  <Checkbox
                    checked={specialityScienceBranch.irrelevant}
                    disabled
                  />
                </TableCell>
              </TableRow>
            ))}
          </TableBody>
        </Table>
        <CustomTablePagination pagedList={specialityScienceBranches} />
      </TableContainer>
    </Paper>
  );
};
