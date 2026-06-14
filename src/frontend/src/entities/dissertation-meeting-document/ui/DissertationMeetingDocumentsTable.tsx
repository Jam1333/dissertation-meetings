import {
  CustomTablePagination,
  PagedList,
  utcStringToLocalDateTime,
} from "@/shared";
import { DissertationMeetingDocument } from "../model/types";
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

interface DissertationMeetingDocumentsTableProps {
  dissertationMeetingDocuments: PagedList<DissertationMeetingDocument>;
  searchTerm?: string;
}

export const DissertationMeetingDocumentsTable = ({
  dissertationMeetingDocuments,
  searchTerm,
}: DissertationMeetingDocumentsTableProps) => {
  return (
    <Paper>
      <TableContainer sx={{ overflowX: "auto" }} component={Paper}>
        <Table aria-label="simple table">
          <TableHead>
            <TableRow>
              <TableCell>Название</TableCell>
              <TableCell>Файл</TableCell>
              <TableCell>Дата создания</TableCell>
              <TableCell>Неактуально</TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {dissertationMeetingDocuments.items.map(
              (dissertationMeetingDocument) => (
                <TableRow
                  key={dissertationMeetingDocument.id}
                  sx={{ "&:last-child td, &:last-child th": { border: 0 } }}
                >
                  <TableCell>
                    <Link
                      href={`/dissertation-meeting-documents/${dissertationMeetingDocument.id}`}
                      style={{ textDecoration: "underline" }}
                    >
                      <Highlighter
                        searchWords={[searchTerm ?? ""]}
                        autoEscape={true}
                        textToHighlight={
                          dissertationMeetingDocument.documentName
                        }
                      />
                    </Link>
                  </TableCell>
                  <TableCell>
                    <Highlighter
                      searchWords={[searchTerm ?? ""]}
                      autoEscape={true}
                      textToHighlight={dissertationMeetingDocument.fileName}
                    />
                  </TableCell>
                  <TableCell>
                    {utcStringToLocalDateTime(
                      dissertationMeetingDocument.createdOnUtc,
                    )}
                  </TableCell>
                  <TableCell>
                    <Checkbox
                      checked={dissertationMeetingDocument.irrelevant}
                      disabled
                    />
                  </TableCell>
                </TableRow>
              ),
            )}
          </TableBody>
        </Table>
        <CustomTablePagination pagedList={dissertationMeetingDocuments} />
      </TableContainer>
    </Paper>
  );
};
