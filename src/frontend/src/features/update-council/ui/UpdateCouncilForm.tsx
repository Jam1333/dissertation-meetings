"use client";

import { Council } from "@/entities";
import { useActionState } from "react";
import { updateCouncilAction } from "../api/updateCouncilAction";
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

interface UpdateCouncilFormProps {
  council: Council;
}

export const UpdateCouncilForm = ({ council }: UpdateCouncilFormProps) => {
  const [problemDetails, formAction, pending] = useActionState(
    updateCouncilAction,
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
          Изменить диссертационный совет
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
          <Input type="hidden" id="id" name="id" value={council.id} />
          <TextField
            margin="normal"
            slotProps={{ htmlInput: { maxLength: 12 } }}
            fullWidth
            id="cipher"
            label="Шифр"
            name="cipher"
            autoComplete="cipher"
            defaultValue={council.cipher}
          />
          <TextField
            margin="normal"
            slotProps={{ htmlInput: { maxLength: 12 } }}
            fullWidth
            id="name"
            label="Название"
            name="name"
            autoComplete="name"
            defaultValue={council.name}
          />
          <TextField
            margin="normal"
            slotProps={{ htmlInput: { maxLength: 12 } }}
            fullWidth
            id="address"
            label="Адрес"
            name="address"
            autoComplete="address"
            defaultValue={council.address}
          />
          {pending ? (
            <CircularProgress />
          ) : (
            <Button type="submit" fullWidth variant="contained">
              Изменить
            </Button>
          )}
        </Stack>
      </Paper>
      {problemDetails && <ErrorAlert problemDetails={problemDetails} />}
    </Stack>
  );
};
