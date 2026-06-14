"use client";

import { ScienceBranch } from "@/entities";
import { useActionState } from "react";
import { updateScienceBranchAction } from "../api/updateScienceBranchAction";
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

interface UpdateScienceBranchFormProps {
  scienceBranch: ScienceBranch;
}

export const UpdateScienceBranchForm = ({
  scienceBranch,
}: UpdateScienceBranchFormProps) => {
  const [problemDetails, formAction, pending] = useActionState(
    updateScienceBranchAction,
    null,
  );

  return (
    <Stack
      width={"27.5vw"}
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
          Изменить отрасль науки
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
          <Input type="hidden" id="id" name="id" value={scienceBranch.id} />
          <TextField
            margin="normal"
            required
            slotProps={{ htmlInput: { maxLength: 100 } }}
            fullWidth
            id="name"
            label="Название"
            name="name"
            autoComplete="name"
            defaultValue={scienceBranch.name}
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
