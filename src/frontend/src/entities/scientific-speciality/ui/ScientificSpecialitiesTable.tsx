import {
  CustomTablePagination,
  PagedList,
  utcStringToLocalDateTime,
} from "@/shared";
import { ScientificSpeciality } from "../model/types";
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

interface ScientificSpecialitiesTableProps {
  scientificSpecialities: PagedList<ScientificSpeciality>;
  searchTerm?: string;
}

export const ScientificSpecialitiesTable = ({
  scientificSpecialities,
  searchTerm,
}: ScientificSpecialitiesTableProps) => {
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
            {scientificSpecialities.items.map(
              (scientificSpeciality) => (
                <TableRow
                  key={scientificSpeciality.id}
                  sx={{ "&:last-child td, &:last-child th": { border: 0 } }}
                >
                  <TableCell>
                    <Link
                      href={`/scientific-specialities/${scientificSpeciality.id}`}
                      style={{ textDecoration: "underline" }}
                    >
                      <Highlighter
                        searchWords={[searchTerm ?? ""]}
                        autoEscape={true}
                        textToHighlight={scientificSpeciality.cipher}
                      />
                    </Link>
                  </TableCell>
                  <TableCell>
                    <Highlighter
                      searchWords={[searchTerm ?? ""]}
                      autoEscape={true}
                      textToHighlight={scientificSpeciality.name}
                    />
                  </TableCell>
                  <TableCell>
                    {utcStringToLocalDateTime(
                      scientificSpeciality.createdOnUtc,
                    )}
                  </TableCell>
                  <TableCell>
                    <Checkbox
                      checked={scientificSpeciality.irrelevant}
                      disabled
                    />
                  </TableCell>
                </TableRow>
              ),
            )}
          </TableBody>
        </Table>
        <CustomTablePagination pagedList={scientificSpecialities} />
      </TableContainer>
    </Paper>
  );
};
