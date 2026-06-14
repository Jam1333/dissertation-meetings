import {
  CustomTablePagination,
  PagedList,
  utcStringToLocalDateTime,
} from "@/shared";
import { Council } from "../model/types";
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

interface CouncilsTableProps {
  councils: PagedList<Council>;
  searchTerm?: string;
}

export const CouncilsTable = ({ councils, searchTerm }: CouncilsTableProps) => {
  return (
    <Paper>
      <TableContainer sx={{ overflowX: "auto" }} component={Paper}>
        <Table aria-label="simple table">
          <TableHead>
            <TableRow>
              <TableCell>Шифр</TableCell>
              <TableCell>Название</TableCell>
              <TableCell>Адрес</TableCell>
              <TableCell>Дата создания</TableCell>
              <TableCell>Неактуально</TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {councils.items.map((council) => (
              <TableRow
                key={council.id}
                sx={{ "&:last-child td, &:last-child th": { border: 0 } }}
              >
                <TableCell>
                  <Link
                    href={`/councils/${council.id}`}
                    style={{ textDecoration: "underline" }}
                  >
                    <Highlighter
                      searchWords={[searchTerm ?? ""]}
                      autoEscape={true}
                      textToHighlight={council.cipher}
                    />
                  </Link>
                </TableCell>
                <TableCell>
                  <Highlighter
                    searchWords={[searchTerm ?? ""]}
                    autoEscape={true}
                    textToHighlight={council.name}
                  />
                </TableCell>
                <TableCell>{council.address}</TableCell>
                <TableCell>
                  {utcStringToLocalDateTime(council.createdOnUtc)}
                </TableCell>
                <TableCell>
                  <Checkbox checked={council.irrelevant} disabled />
                </TableCell>
              </TableRow>
            ))}
          </TableBody>
        </Table>
        <CustomTablePagination pagedList={councils} />
      </TableContainer>
    </Paper>
  );
};
