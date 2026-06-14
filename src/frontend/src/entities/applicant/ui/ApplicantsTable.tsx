import {
  CustomTablePagination,
  PagedList,
  utcStringToLocalDateTime,
} from "@/shared";
import { Applicant } from "../model/types";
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

interface ApplicantsTableProps {
  applicants: PagedList<Applicant>;
  searchTerm?: string;
}

export const ApplicantsTable = ({
  applicants,
  searchTerm,
}: ApplicantsTableProps) => {
  return (
    <Paper>
      <TableContainer sx={{ overflowX: "auto" }} component={Paper}>
        <Table aria-label="simple table">
          <TableHead>
            <TableRow>
              <TableCell>Научная степень</TableCell>
              <TableCell>Дата создания</TableCell>
              <TableCell>Неактуально</TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {applicants.items.map((applicant) => (
              <TableRow
                key={applicant.id}
                sx={{ "&:last-child td, &:last-child th": { border: 0 } }}
              >
                <TableCell>
                  <Link
                    href={`/applicants/${applicant.id}`}
                    style={{ textDecoration: "underline" }}
                  >
                    <Highlighter
                      searchWords={[searchTerm ?? ""]}
                      autoEscape={true}
                      textToHighlight={applicant.degree}
                    />
                  </Link>
                </TableCell>
                <TableCell>
                  {utcStringToLocalDateTime(applicant.createdOnUtc)}
                </TableCell>
                <TableCell>
                  <Checkbox checked={applicant.irrelevant} disabled />
                </TableCell>
              </TableRow>
            ))}
          </TableBody>
        </Table>
        <CustomTablePagination pagedList={applicants} />
      </TableContainer>
    </Paper>
  );
};
