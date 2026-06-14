import {
  CustomTablePagination,
  PagedList,
  utcStringToLocalDateTime,
} from "@/shared";
import { ScienceField } from "../model/types";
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

interface ScienceFieldsListProps {
  scienceFields: PagedList<ScienceField>;
  searchTerm?: string;
}

export const ScienceFieldsTable = ({
  scienceFields,
  searchTerm,
}: ScienceFieldsListProps) => {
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
            {scienceFields.items.map((scienceField) => (
              <TableRow
                key={scienceField.id}
                sx={{ "&:last-child td, &:last-child th": { border: 0 } }}
              >
                <TableCell>
                  <Link
                    href={`/science-fields/${scienceField.id}`}
                    style={{ textDecoration: "underline" }}
                  >
                    <Highlighter
                      searchWords={[searchTerm ?? ""]}
                      autoEscape={true}
                      textToHighlight={scienceField.cipher}
                    />
                  </Link>
                </TableCell>
                <TableCell>
                  <Highlighter
                    searchWords={[searchTerm ?? ""]}
                    autoEscape={true}
                    textToHighlight={scienceField.name}
                  />
                </TableCell>
                <TableCell>
                  {utcStringToLocalDateTime(scienceField.createdOnUtc)}
                </TableCell>
                <TableCell>
                  <Checkbox checked={scienceField.irrelevant} disabled />
                </TableCell>
              </TableRow>
            ))}
          </TableBody>
        </Table>
        <CustomTablePagination pagedList={scienceFields} />
      </TableContainer>
    </Paper>
  );
};
