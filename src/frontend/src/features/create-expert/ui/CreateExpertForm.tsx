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
import { createExpertAction } from "../api/createExpertAction";
import { ErrorAlert } from "@/shared";

export const CreateExpertForm = () => {
  const [problemDetails, formAction, pending] = useActionState(
    createExpertAction,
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
          Создать эксперта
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
            slotProps={{ htmlInput: { maxLength: 100 } }}
            fullWidth
            id="name"
            label="Имя"
            name="name"
            autoComplete="name"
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
          />
          <TextField
            margin="normal"
            slotProps={{ htmlInput: { maxLength: 100 } }}
            fullWidth
            id="degree"
            label="Степень"
            name="degree"
            autoComplete="degree"
          />
          <TextField
            margin="normal"
            slotProps={{ htmlInput: { maxLength: 12 } }}
            fullWidth
            id="phone-number"
            label="Номер телефона"
            name="phone-number"
            autoComplete="phone-number"
          />
          <TextField
            margin="normal"
            slotProps={{ htmlInput: { maxLength: 200 } }}
            fullWidth
            id="address"
            label="Адрес"
            name="address"
            autoComplete="address"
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
