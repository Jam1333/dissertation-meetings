"use client";

import {
  Button,
  CircularProgress,
  Input,
  Paper,
  Stack,
  TextField,
  Typography,
} from "@mui/material";
import { useActionState } from "react";
import { createExpertVoiceSampleAction } from "../api/createExpertVoiceSampleAction";
import { ErrorAlert } from "@/shared";
import { Expert } from "@/entities";

interface CreateExpertVoiceSampleFormProps {
  expert: Expert;
}

export const CreateExpertVoiceSampleForm = ({
  expert,
}: CreateExpertVoiceSampleFormProps) => {
  const [problemDetails, formAction, pending] = useActionState(
    createExpertVoiceSampleAction,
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
          Создать пример голоса эксперта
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
          <Input
            type="hidden"
            id="expert-id"
            name="expert-id"
            autoComplete="expert-id"
            value={expert.id}
          />
          <TextField
            margin="normal"
            required
            slotProps={{ htmlInput: { maxLength: 100 } }}
            fullWidth
            id="expert"
            label="Эксперт"
            name="expert"
            autoComplete="expert"
            defaultValue={expert.fullName}
            disabled
          />
          <TextField
            type="file"
            id="file"
            name="file"
            autoComplete="file"
            slotProps={{
              input: {
                inputProps: { accept: ".mp3, .wav, audio/mpeg, audio/wav" },
              },
              htmlInput: { minLength: 100 },
            }}
            style={{ cursor: "pointer", width: "100%" }}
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
