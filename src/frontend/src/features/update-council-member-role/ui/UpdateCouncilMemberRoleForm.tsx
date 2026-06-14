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
import { updateCouncilMemberRoleAction } from "../api/updateCouncilMemberRoleAction";
import { ErrorAlert } from "@/shared";
import { CouncilMemberRole } from "@/entities";

interface UpdateCouncilMemberRoleFormProps {
  councilMemberRole: CouncilMemberRole;
}

export const UpdateCouncilMemberRoleForm = ({
  councilMemberRole,
}: UpdateCouncilMemberRoleFormProps) => {
  const [problemDetails, formAction, pending] = useActionState(
    updateCouncilMemberRoleAction,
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
          Изменить роль участника совета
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
          <Input type="hidden" name="id" value={councilMemberRole.id} />
          <TextField
            margin="normal"
            required
            slotProps={{ htmlInput: { maxLength: 100 } }}
            fullWidth
            id="name"
            label="Название"
            name="name"
            autoComplete="name"
            defaultValue={councilMemberRole.name}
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
