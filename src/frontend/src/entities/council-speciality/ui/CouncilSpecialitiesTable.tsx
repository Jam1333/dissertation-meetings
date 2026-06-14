import {
  CustomTablePagination,
  PagedList,
  utcStringToLocalDateTime,
} from "@/shared";
import { CouncilSpeciality } from "../model/types";
import Table from "@mui/material/Table";
import TableBody from "@mui/material/TableBody";
import TableCell from "@mui/material/TableCell";
import TableContainer from "@mui/material/TableContainer";
import TableHead from "@mui/material/TableHead";
import TableRow from "@mui/material/TableRow";
import Paper from "@mui/material/Paper";
import { Checkbox } from "@mui/material";
import Link from "next/link";

interface CouncilSpecialitiesTableProps {
  councilSpecialities: PagedList<CouncilSpeciality>;
}

export const CouncilSpecialitiesTable = ({
  councilSpecialities,
}: CouncilSpecialitiesTableProps) => {
  return (
    <Paper>
      <TableContainer sx={{ overflowX: "auto" }} component={Paper}>
        <Table aria-label="simple table">
          <TableHead>
            <TableRow>
              <TableCell>Научная специальность</TableCell>
              <TableCell>Отрасль науки</TableCell>
              <TableCell>Дата создания</TableCell>
              <TableCell>Неактуально</TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {councilSpecialities.items.map((councilSpeciality) => (
              <TableRow
                key={councilSpeciality.id}
                sx={{ "&:last-child td, &:last-child th": { border: 0 } }}
              >
                <TableCell>
                  <Link
                    href={`/council-specialities/${councilSpeciality.id}`}
                    style={{ textDecorationLine: "underline" }}
                  >
                    {
                      councilSpeciality.specialityScienceBranch
                        .scientificSpeciality.name
                    }
                  </Link>
                </TableCell>
                <TableCell>
                  {councilSpeciality.specialityScienceBranch.scienceBranch.name}
                </TableCell>
                <TableCell>
                  {utcStringToLocalDateTime(councilSpeciality.createdOnUtc)}
                </TableCell>
                <TableCell>
                  <Checkbox checked={councilSpeciality.irrelevant} disabled />
                </TableCell>
              </TableRow>
            ))}
          </TableBody>
        </Table>
        <CustomTablePagination pagedList={councilSpecialities} />
      </TableContainer>
    </Paper>
  );
};
