"use client";

import React, { useActionState, useEffect } from "react";
import {
  TextField,
  Button,
  Box,
  Typography,
  Paper,
  CircularProgress,
  Stack,
} from "@mui/material";

// This is just an example
export const SimpleForm = () => {
  const action = async (
    prevState: { name: string; email: string } | null,
    formData: FormData
  ) => {
    await new Promise((resolve) => setTimeout(resolve, 1000));

    const name = formData.get("name") as string;
    const email = formData.get("email") as string;

    return { name: name, email: email };
  };

  const [state, formAction, pending] = useActionState(action, null);

  useEffect(() => {
    if (state) {
      alert(`${state.name} ${state.email}`);
    }
  }, [state]);

  return (
    <Box width={"20vw"} minWidth={325}>
      <Paper
        sx={{
          marginTop: 8,
          padding: 4,
          display: "flex",
          flexDirection: "column",
          alignItems: "center",
        }}
      >
        <Typography component="h1" variant="h5">
          Sign In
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
            slotProps={{ htmlInput: { minLength: 3, maxLength: 10 } }}
            fullWidth
            id="name"
            label="Name"
            name="name"
            autoComplete="name"
            autoFocus
          />
          <TextField
            margin="normal"
            required
            slotProps={{ htmlInput: { minLength: 3, maxLength: 10 } }}
            fullWidth
            id="email"
            label="Email Address"
            name="email"
            autoComplete="email"
          />
          {pending ? (
            <CircularProgress />
          ) : (
            <Button type="submit" fullWidth variant="contained">
              Submit
            </Button>
          )}
        </Stack>
      </Paper>
    </Box>
  );
};
