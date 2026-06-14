"use client";

import {
  Box,
  Button,
  CircularProgress,
  Paper,
  Stack,
  TextField,
  Typography,
} from "@mui/material";
import { useActionState } from "react";
import { createScientificSpecialityGroupAction } from "../api/createScientificSpecialityGroupAction";
import { ErrorAlert } from "@/shared";
import { ScienceField } from "@/entities";

export interface CreateScientificSpecialityGroupFormProps {
  scienceField: ScienceField;
}

export const CreateScientificSpecialityGroupForm = ({
  scienceField,
}: CreateScientificSpecialityGroupFormProps) => {
  const [problemDetails, formAction, pending] = useActionState(
    createScientificSpecialityGroupAction,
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
          Создать группу специальностей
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
            value={`${scienceField.cipher} ${scienceField.name}`}
            disabled
          />
          <TextField
            margin="normal"
            required
            slotProps={{ htmlInput: { maxLength: 100 } }}
            fullWidth
            id="science-field-id"
            label="Область науки"
            name="scienceFieldId"
            value={scienceField.id}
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
