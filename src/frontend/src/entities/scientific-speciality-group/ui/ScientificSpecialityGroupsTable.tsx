import {
  CustomTablePagination,
  PagedList,
  utcStringToLocalDateTime,
} from "@/shared";
import { ScientificSpecialityGroup } from "../model/types";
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
  scientificSpecialityGroups: PagedList<ScientificSpecialityGroup>;
  searchTerm?: string;
}

export const ScientificSpecialityGroupsTable = ({
  scientificSpecialityGroups,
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
            {scientificSpecialityGroups.items.map((scientificSpecialityGroup) => (
              <TableRow
                key={scientificSpecialityGroup.id}
                sx={{ "&:last-child td, &:last-child th": { border: 0 } }}
              >
                <TableCell>
                  <Link
                    href={`/scientific-speciality-groups/${scientificSpecialityGroup.id}`}
                    style={{ textDecoration: "underline" }}
                  >
                    <Highlighter
                      searchWords={[searchTerm ?? ""]}
                      autoEscape={true}
                      textToHighlight={scientificSpecialityGroup.cipher}
                    />
                  </Link>
                </TableCell>
                <TableCell>
                  <Highlighter
                    searchWords={[searchTerm ?? ""]}
                    autoEscape={true}
                    textToHighlight={scientificSpecialityGroup.name}
                  />
                </TableCell>
                <TableCell>
                  {utcStringToLocalDateTime(scientificSpecialityGroup.createdOnUtc)}
                </TableCell>
                <TableCell>
                  <Checkbox checked={scientificSpecialityGroup.irrelevant} disabled />
                </TableCell>
              </TableRow>
            ))}
          </TableBody>
        </Table>
        <CustomTablePagination pagedList={scientificSpecialityGroups} />
      </TableContainer>
    </Paper>
  );
};
