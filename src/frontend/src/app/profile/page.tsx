import { UserProfile } from "@/widgets";
import { Box } from "@mui/material";

export default function ProfilePage() {
  return (
    <Box
      maxWidth={650}
      minWidth={325}
      width={"65vw"}
    >
      <UserProfile />
    </Box>
  );
}
