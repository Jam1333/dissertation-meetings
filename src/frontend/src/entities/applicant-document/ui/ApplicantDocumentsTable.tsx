import {
  CustomTablePagination,
  PagedList,
  utcStringToLocalDateTime,
} from "@/shared";
import { ApplicantDocument } from "../model/types";
import Table from "@mui/material/Table";
import TableBody from "@mui/material/TableBody";
import TableCell from "@mui/material/TableCell";
import TableContainer from "@mui/material/TableContainer";
import TableHead from "@mui/material/TableHead";
import TableRow from "@mui/material/TableRow";
import Paper from "@mui/material/Paper";
import { Checkbox, Typography } from "@mui/material";
import Highlighter from "react-highlight-words";
import Link from "next/link";

interface ApplicantDocumentsTableProps {
  applicantDocuments: PagedList<ApplicantDocument>;
  searchTerm?: string;
}

export const ApplicantDocumentsTable = ({
  applicantDocuments,
  searchTerm,
}: ApplicantDocumentsTableProps) => {
  return (
    <Paper>
      <TableContainer sx={{ overflowX: "auto" }} component={Paper}>
        <Table aria-label="simple table">
          <TableHead>
            <TableRow>
              <TableCell>Название документа</TableCell>
              <TableCell>Файл</TableCell>
              <TableCell>Дата создания</TableCell>
              <TableCell>Неактуально</TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {applicantDocuments.items.map((applicantDocument) => (
              <TableRow
                key={applicantDocument.id}
                sx={{ "&:last-child td, &:last-child th": { border: 0 } }}
              >
                <TableCell>
                  <Link
                    href={`/applicant-documents/${applicantDocument.id}`}
                    style={{ textDecoration: "underline" }}
                  >
                    <Highlighter
                      searchWords={[searchTerm ?? ""]}
                      autoEscape={true}
                      textToHighlight={applicantDocument.documentName}
                    />
                  </Link>
                </TableCell>
                <TableCell>
                  <Typography>{applicantDocument.fileName}</Typography>
                </TableCell>
                <TableCell>
                  {utcStringToLocalDateTime(applicantDocument.createdOnUtc)}
                </TableCell>
                <TableCell>
                  <Checkbox checked={applicantDocument.irrelevant} disabled />
                </TableCell>
              </TableRow>
            ))}
          </TableBody>
        </Table>
        <CustomTablePagination pagedList={applicantDocuments} />
      </TableContainer>
    </Paper>
  );
};
