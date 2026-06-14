import { ScienceBranch, ScientificSpeciality } from "@/entities";
import {
  Checkbox,
  Link,
  Paper,
  Stack,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  TextField,
  Typography,
} from "@mui/material";
import {
  CustomTablePagination,
  PagedList,
  SearchBar,
  utcStringToLocalDateTime,
} from "@/shared";
import Highlighter from "react-highlight-words";
import { CreateSpecialityScienceBranchButton } from "./CreateSpecialityScienceBranchButton";

interface CreateSpecialityScienceBranchFormProps {
  scientificSpeciality: ScientificSpeciality;
  scienceBranches: PagedList<ScienceBranch>;
  searchTerm?: string;
}

export const CreateSpecialityScienceBranchForm = ({
  scientificSpeciality,
  scienceBranches,
  searchTerm,
}: CreateSpecialityScienceBranchFormProps) => {
  return (
    <Stack width={"100%"} gap={2}>
      <Paper
        sx={{
          width: "100%",
          padding: 4,
          display: "flex",
          flexDirection: "column",
          alignItems: "center",
          gap: 2,
        }}
      >
        <Typography
          component="h1"
          variant="h5"
          fontWeight={"bold"}
          textAlign={"center"}
        >
          Добавить отрасль науки
        </Typography>
        <Stack
          direction={"column"}
          width={"100%"}
          justifyContent={"center"}
          alignItems={"center"}
          spacing={2}
          sx={{ mt: 1 }}
        >
          <TextField
            margin="normal"
            required
            slotProps={{ htmlInput: { maxLength: 100 } }}
            fullWidth
            id="scientific-speciality"
            label="Научная специальность"
            name="scientific-speciality"
            defaultValue={`${scientificSpeciality.cipher} ${scientificSpeciality.name}`}
            disabled
          />
        </Stack>
      </Paper>
      <SearchBar title="Отрасли науки" />
      <Paper>
        <TableContainer sx={{ overflowX: "auto" }} component={Paper}>
          <Table aria-label="simple table">
            <TableHead>
              <TableRow>
                <TableCell>Название</TableCell>
                <TableCell>Дата создания</TableCell>
                <TableCell>Неактуально</TableCell>
                <TableCell>Действие</TableCell>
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
                  <TableCell>
                    <CreateSpecialityScienceBranchButton
                      scientificSpecialityId={scientificSpeciality.id}
                      scienceBranchId={scienceBranch.id}
                    />
                  </TableCell>
                </TableRow>
              ))}
            </TableBody>
          </Table>
          <CustomTablePagination pagedList={scienceBranches} />
        </TableContainer>
      </Paper>
    </Stack>
  );
};
