"use client";

import {
  Button,
  Checkbox,
  CircularProgress,
  Input,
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
import { useActionState } from "react";
import { createCouncilMemberAction } from "../api/createCouncilMemberAction";
import {
  CustomTablePagination,
  ErrorAlert,
  PagedList,
  SearchBar,
  useDynamicSearchParams,
  utcStringToLocalDateTime,
} from "@/shared";
import { Council, CouncilMemberRole, Expert } from "@/entities";

interface CreateCouncilFormProps {
  council: Council;
  expert?: Expert;
  councilMemberRole?: CouncilMemberRole;
  experts?: PagedList<Expert>;
  councilMemberRoles?: PagedList<CouncilMemberRole>;
}

export const CreateCouncilMemberForm = ({
  council,
  expert,
  councilMemberRole,
  experts,
  councilMemberRoles,
}: CreateCouncilFormProps) => {
  const [problemDetails, formAction, pending] = useActionState(
    createCouncilMemberAction,
    null,
  );

  const { setSearchParam } = useDynamicSearchParams();

  return (
    <Stack
      width={"35vw"}
      minWidth={325}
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
          Создать члена диссертационного совета
        </Typography>
        <Stack
          direction={"column"}
          width={"100%"}
          component="form"
          action={formAction}
          justifyContent={"center"}
          alignItems={"center"}
          spacing={2}
          sx={{ mt: 1 }}
        >
          <Input type="hidden" name="council-id" value={council.id} />
          <TextField
            margin="normal"
            required
            slotProps={{ htmlInput: { maxLength: 100 } }}
            fullWidth
            id="council-id-label"
            label="Диссертационный совет"
            name="council-id-label"
            autoComplete="council-id-labelh"
            defaultValue={council.cipher}
            defaultChecked
            disabled
          />
          <Input type="hidden" name="expert-id" value={expert?.id ?? ""} />
          <TextField
            margin="normal"
            required
            slotProps={{ htmlInput: { maxLength: 100 } }}
            fullWidth
            id="expert-id-label"
            label="Эксперт"
            name="expert-id-label"
            autoComplete="expert-id-label"
            defaultValue={expert?.fullName ?? "Нет"}
            defaultChecked
            disabled
          />
          <Input
            type="hidden"
            name="council-member-role-id"
            value={councilMemberRole?.id ?? ""}
          />
          <TextField
            margin="normal"
            required
            slotProps={{ htmlInput: { maxLength: 100 } }}
            fullWidth
            id="council-member-role-id-label"
            label="Роль"
            name="council-member-role-id-label"
            autoComplete="council-member-role-id-label"
            defaultValue={councilMemberRole?.name ?? "Нет"}
            defaultChecked
            disabled
          />
          {pending ? (
            <CircularProgress />
          ) : (
            <Button
              type="submit"
              fullWidth
              variant="contained"
              disabled={!council || !expert || !councilMemberRole}
            >
              Создать
            </Button>
          )}
        </Stack>
      </Paper>
      {!expert && experts && (
        <>
          <SearchBar title="Эксперты" />
          <Paper sx={{ minWidth: "100%" }}>
            <TableContainer sx={{ overflowX: "auto" }} component={Paper}>
              <Table aria-label="simple table">
                <TableHead>
                  <TableRow>
                    <TableCell>ФИО</TableCell>
                    <TableCell>Степень</TableCell>
                    <TableCell>Дата создания</TableCell>
                    <TableCell>Неактуально</TableCell>
                    <TableCell>Действие</TableCell>
                  </TableRow>
                </TableHead>
                <TableBody>
                  {experts.items.map((expert) => (
                    <TableRow
                      key={expert.id}
                      sx={{ "&:last-child td, &:last-child th": { border: 0 } }}
                    >
                      <TableCell>{expert.fullName}</TableCell>
                      <TableCell>{expert.degree ?? "Не указано"}</TableCell>
                      <TableCell>
                        {utcStringToLocalDateTime(expert.createdOnUtc)}
                      </TableCell>
                      <TableCell>
                        <Checkbox checked={expert.irrelevant} disabled />
                      </TableCell>
                      <TableCell>
                        <Button
                          onClick={() => {
                            setSearchParam("expertId", expert.id);
                          }}
                          color="info"
                        >
                          Выбрать
                        </Button>
                      </TableCell>
                    </TableRow>
                  ))}
                </TableBody>
              </Table>
              <CustomTablePagination pagedList={experts} />
            </TableContainer>
          </Paper>
        </>
      )}
      {!councilMemberRole && councilMemberRoles && (
        <>
        <SearchBar title="Роли" />
          <Paper sx={{ minWidth: "100%" }}>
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
                  {councilMemberRoles.items.map((councilMemberRole) => (
                    <TableRow
                      key={councilMemberRole.id}
                      sx={{ "&:last-child td, &:last-child th": { border: 0 } }}
                    >
                      <TableCell>{councilMemberRole.name}</TableCell>
                      <TableCell>
                        {utcStringToLocalDateTime(
                          councilMemberRole.createdOnUtc,
                        )}
                      </TableCell>
                      <TableCell>
                        <Checkbox
                          checked={councilMemberRole.irrelevant}
                          disabled
                        />
                      </TableCell>
                      <TableCell>
                        <Button
                          onClick={() => {
                            setSearchParam(
                              "councilMemberRoleId",
                              councilMemberRole.id,
                            );
                          }}
                          color="info"
                        >
                          Выбрать
                        </Button>
                      </TableCell>
                    </TableRow>
                  ))}
                </TableBody>
              </Table>
              <CustomTablePagination pagedList={councilMemberRoles} />
            </TableContainer>
          </Paper>
        </>
      )}
      {problemDetails && <ErrorAlert problemDetails={problemDetails} />}
    </Stack>
  );
};
