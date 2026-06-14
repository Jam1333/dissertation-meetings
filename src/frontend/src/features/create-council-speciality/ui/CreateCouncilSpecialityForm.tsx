"use client";

import {
  Checkbox,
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
import { createCouncilSpecialityAction } from "../api/createCouncilSpecialityAction";
import {
  ActionButton,
  CustomTablePagination,
  PagedList,
  utcStringToLocalDateTime,
} from "@/shared";
import { Council, SpecialityScienceBranch } from "@/entities";

interface CreateCouncilSpecialityFormProps {
  council: Council;
  specialityScienceBranches: PagedList<SpecialityScienceBranch>;
}

export const CreateCouncilSpecialityForm = ({
  council,
  specialityScienceBranches,
}: CreateCouncilSpecialityFormProps) => {
  return (
    <Stack
      width={"40vw"}
      minWidth={345}
      direction={"column"}
      justifyContent={"center"}
      alignItems={"center"}
      spacing={2}
    >
      <Paper
        sx={{
          width: "100%",
          marginTop: 8,
          padding: 4,
          display: "flex",
          flexDirection: "column",
          alignItems: "center",
        }}
      >
        <Typography
          component="h1"
          variant="h5"
          fontWeight={"bold"}
          textAlign={"center"}
        >
          Добавить направление диссертационного совета
        </Typography>
        <Stack
          direction={"column"}
          width={"100%"}
          component="form"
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
            id="council"
            label="Диссертационный совет"
            name="council"
            autoComplete="council"
            defaultValue={council.cipher}
            disabled
          />
        </Stack>
      </Paper>
      <Paper sx={{ width: "100%" }}>
        <TableContainer sx={{ overflowX: "auto" }} component={Paper}>
          <Table aria-label="simple table">
            <TableHead>
              <TableRow>
                <TableCell>Научная специальность</TableCell>
                <TableCell>Отрасль науки</TableCell>
                <TableCell>Дата создания</TableCell>
                <TableCell>Неактуально</TableCell>
                <TableCell>Действие</TableCell>
              </TableRow>
            </TableHead>
            <TableBody>
              {specialityScienceBranches.items.map(
                (specialityScienceBranch) => (
                  <TableRow
                    key={specialityScienceBranch.id}
                    sx={{ "&:last-child td, &:last-child th": { border: 0 } }}
                  >
                    <TableCell>
                      <Typography>
                        {specialityScienceBranch.scientificSpeciality.name}
                      </Typography>
                    </TableCell>
                    <TableCell>
                      <Typography>
                        {specialityScienceBranch.scienceBranch.name}
                      </Typography>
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
                    <TableCell>
                      <ActionButton
                        title="Добавить"
                        action={() =>
                          createCouncilSpecialityAction(
                            council.id,
                            specialityScienceBranch.id,
                          )
                        }
                        color="info"
                      />
                    </TableCell>
                  </TableRow>
                ),
              )}
            </TableBody>
          </Table>
          <CustomTablePagination pagedList={specialityScienceBranches} />
        </TableContainer>
      </Paper>
    </Stack>
  );
};
