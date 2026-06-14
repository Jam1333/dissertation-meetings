"use client";

import { Applicant, CouncilSpeciality } from "@/entities";
import {
  BaseForm,
  CustomTablePagination,
  PagedList,
  SearchBar,
  useDynamicSearchParams,
  utcStringToLocalDateTime,
} from "@/shared";
import { createDissertationMeetingAction } from "../api/createDissertationMeetingAction";
import {
  Button,
  Checkbox,
  Input,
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
import Highlighter from "react-highlight-words";

interface CreateDissertationMeetingFormProps {
  councilSpeciality: CouncilSpeciality;
  applicant?: Applicant;
  applicants?: PagedList<Applicant>;
  searchTerm?: string;
}

export const CreateDissertationMeetingForm = ({
  councilSpeciality,
  applicant,
  applicants,
  searchTerm,
}: CreateDissertationMeetingFormProps) => {
  const { setSearchParam } = useDynamicSearchParams();

  return (
    <Stack minWidth={345} width={"45vw"} gap={2}>
      <BaseForm
        title="Создать заседание"
        submitText="Создать"
        action={createDissertationMeetingAction}
        width="100%"
        disabled={!applicant}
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
          defaultValue={councilSpeciality.council.cipher}
          disabled
        />
        <Input
          id="council-speciality-id"
          name="council-speciality-id"
          defaultValue={councilSpeciality.id}
          hidden
        />
        <TextField
          margin="normal"
          required
          slotProps={{ htmlInput: { maxLength: 100 } }}
          fullWidth
          id="council-speciality"
          label="Направление диссертационного совета"
          name="council-speciality"
          autoComplete="council-speciality"
          defaultValue={`${councilSpeciality.specialityScienceBranch.scientificSpeciality.cipher} ${councilSpeciality.specialityScienceBranch.scientificSpeciality.name} (${councilSpeciality.specialityScienceBranch.scienceBranch.name})`}
          disabled
        />
        <Input
          id="applicant-id"
          name="applicant-id"
          defaultValue={applicant?.id}
          hidden
        />
        <TextField
          margin="normal"
          required
          slotProps={{ htmlInput: { maxLength: 100 } }}
          fullWidth
          id="council-speciality"
          label="Направление диссертационного совета"
          name="council-speciality"
          autoComplete="council-speciality"
          defaultValue={applicant?.researcher.fullName}
          disabled
        />
        <TextField
          margin="normal"
          required
          slotProps={{ htmlInput: { maxLength: 512 } }}
          fullWidth
          id="topic"
          label="Тема"
          name="topic"
          autoComplete="topic"
          disabled={!applicant}
        />
        <TextField
          margin="normal"
          required
          slotProps={{ htmlInput: { maxLength: 100 } }}
          fullWidth
          id="dissertation-type"
          label="Тип диссертации"
          name="dissertation-type"
          autoComplete="dissertation-type"
          disabled={!applicant}
        />
        <TextField
          margin="normal"
          required
          slotProps={{ htmlInput: { maxLength: 512 } }}
          fullWidth
          id="defence-place"
          label="Место защиты"
          name="defence-place"
          autoComplete="defence-place"
          disabled={!applicant}
        />
        <Typography>Дата защиты</Typography>
        <TextField
          type="datetime-local"
          margin="normal"
          required
          fullWidth
          id="defence-date-time"
          // label="Дата защиты"
          name="defence-date-time"
          autoComplete="defence-date-time"
          disabled={!applicant}
        />
      </BaseForm>
      {!applicant && applicants && (
        <Stack gap={2} width={"100%"}>
          <SearchBar title="Соискатели" />
          <Paper>
            <TableContainer sx={{ overflowX: "auto" }} component={Paper}>
              <Table aria-label="simple table">
                <TableHead>
                  <TableRow>
                    <TableCell>Научная степень</TableCell>
                    <TableCell>Исследователь</TableCell>
                    <TableCell>Дата создания</TableCell>
                    <TableCell>Неактуально</TableCell>
                    <TableCell>Действие</TableCell>
                  </TableRow>
                </TableHead>
                <TableBody>
                  {applicants.items.map((applicant) => (
                    <TableRow
                      key={applicant.id}
                      sx={{ "&:last-child td, &:last-child th": { border: 0 } }}
                    >
                      <TableCell>
                        <Link
                          href={`/applicants/${applicant.id}`}
                          style={{ textDecoration: "underline" }}
                        >
                          <Highlighter
                            searchWords={[searchTerm ?? ""]}
                            autoEscape={true}
                            textToHighlight={applicant.degree}
                          />
                        </Link>
                      </TableCell>
                      <TableCell>{applicant.researcher.fullName}</TableCell>
                      <TableCell>
                        {utcStringToLocalDateTime(applicant.createdOnUtc)}
                      </TableCell>
                      <TableCell>
                        <Checkbox checked={applicant.irrelevant} disabled />
                      </TableCell>
                      <TableCell>
                        <Button
                          onClick={() =>
                            setSearchParam("applicantId", applicant.id)
                          }
                          color="info"
                        >
                          Выбрать
                        </Button>
                      </TableCell>
                    </TableRow>
                  ))}
                </TableBody>
              </Table>
              <CustomTablePagination pagedList={applicants} />
            </TableContainer>
          </Paper>
        </Stack>
      )}
    </Stack>
  );
};
