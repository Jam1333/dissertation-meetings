import { Alert, List, ListItem, ListItemText, Typography } from "@mui/material";
import { ProblemDetails } from "../model/error";

interface ErrorAlertProps {
  problemDetails: ProblemDetails;
}

export const ErrorAlert = ({ problemDetails }: ErrorAlertProps) => {
  return (
    <Alert severity="error" sx={{ width: "fit-content", textAlign: "center" }}>
      <Typography sx={{ wordBreak: "break-word" }}>
        {problemDetails.status}: {problemDetails.detail}
      </Typography>
      {problemDetails.messages && (
        <List component="ul">
          {problemDetails.messages.map((m, i) => (
            <ListItem key={i} component="li" sx={{ wordBreak: "break-word" }}>
              <ListItemText primary={m} />
            </ListItem>
          ))}
        </List>
      )}
    </Alert>
  );
};
