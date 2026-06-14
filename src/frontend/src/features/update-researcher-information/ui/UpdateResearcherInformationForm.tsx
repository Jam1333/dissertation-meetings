"use client";

import { Researcher } from "@/entities";
import { useActionState } from "react";
import { updateResearcherInformationAction } from "../api/updateResearcherInformationAction";
import {
  Button,
  CircularProgress,
  Input,
  Paper,
  Stack,
  TextField,
  Typography,
} from "@mui/material";
import { ErrorAlert } from "@/shared";

interface UpdateResearcherInformationFormProps {
  researcher: Researcher;
}

export const UpdateResearcherInformationForm = ({
  researcher,
}: UpdateResearcherInformationFormProps) => {
  const [problemDetails, formAction, pending] = useActionState(
    updateResearcherInformationAction,
    null,
  );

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
          Обновить информацию исследователя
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
          <Input type="hidden" id="id" name="id" value={researcher.id} />
          <TextField
            margin="normal"
            required
            slotProps={{ htmlInput: { maxLength: 100 } }}
            fullWidth
            id="name"
            label="Имя"
            name="name"
            autoComplete="name"
            defaultValue={researcher.name}
          />
          <TextField
            margin="normal"
            required
            slotProps={{ htmlInput: { maxLength: 100 } }}
            fullWidth
            id="surname"
            label="Фамилия"
            name="surname"
            autoComplete="surname"
            defaultValue={researcher.surname}
          />
          <TextField
            margin="normal"
            required
            slotProps={{ htmlInput: { maxLength: 100 } }}
            fullWidth
            id="patronymic"
            label="Отчество"
            name="patronymic"
            autoComplete="patronymic"
            defaultValue={researcher.patronymic}
          />
          {pending ? (
            <CircularProgress />
          ) : (
            <Button type="submit" fullWidth variant="contained">
              Обновить
            </Button>
          )}
        </Stack>
      </Paper>
      {problemDetails && <ErrorAlert problemDetails={problemDetails} />}
    </Stack>
  );
};
