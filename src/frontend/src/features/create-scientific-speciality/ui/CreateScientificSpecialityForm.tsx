"use client";

import {
  Button,
  CircularProgress,
  Paper,
  Stack,
  TextField,
  Typography,
} from "@mui/material";
import { useActionState } from "react";
import { createScientificSpecialityAction } from "../api/createScientificSpecialityAction";
import { ErrorAlert } from "@/shared";
import { ScientificSpecialityGroup } from "@/entities";

export interface CreateScientificSpecialityFormProps {
  scientificSpecialityGroup: ScientificSpecialityGroup;
}

export const CreateScientificSpecialityForm = ({
  scientificSpecialityGroup,
}: CreateScientificSpecialityFormProps) => {
  const [problemDetails, formAction, pending] = useActionState(
    createScientificSpecialityAction,
    null,
  );

  return (
    <Stack
      width={"30vw"}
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
          Создать научную специальность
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
          <TextField
            margin="normal"
            required
            fullWidth
            id="cipher"
            label="Шифр"
            name="cipher"
            autoComplete="cipher"
            autoFocus
          />
          <TextField
            margin="normal"
            required
            slotProps={{ htmlInput: { maxLength: 100 } }}
            fullWidth
            id="name"
            label="Название"
            name="name"
            autoComplete="name"
          />
          <TextField
            margin="normal"
            slotProps={{ htmlInput: { maxLength: 100 } }}
            fullWidth
            value={`${scientificSpecialityGroup.cipher} ${scientificSpecialityGroup.name}`}
            disabled
          />
          <TextField
            margin="normal"
            required
            slotProps={{ htmlInput: { maxLength: 100 } }}
            fullWidth
            id="scientific-speciality-group-id"
            label="Группа научных специальностей"
            name="scientific-speciality-group-id"
            value={scientificSpecialityGroup.id}
            hidden
          />
          {pending ? (
            <CircularProgress />
          ) : (
            <Button type="submit" fullWidth variant="contained">
              Создать
            </Button>
          )}
        </Stack>
      </Paper>
      {problemDetails && <ErrorAlert problemDetails={problemDetails} />}
    </Stack>
  );
};
