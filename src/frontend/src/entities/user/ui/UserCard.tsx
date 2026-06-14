import {
  Paper,
  Stack,
  Typography,
  Card,
  CardContent,
  CardHeader,
  Avatar,
  Box,
  Divider,
  Chip,
  useTheme,
  alpha,
  Grid,
} from "@mui/material";
import { User } from "../model/types";
import { ReactNode } from "react";
import {
  Person as PersonIcon,
  Email as EmailIcon,
  VerifiedUser as VerifiedUserIcon,
  Settings as SettingsIcon,
} from "@mui/icons-material";

interface UserCardProps {
  user: User;
  children?: ReactNode;
}

export const UserCard = ({ user, children }: UserCardProps) => {
  const theme = useTheme();

  // Generate avatar color based on user email or name
  const stringToColor = (s: string) => {
    let hash = 0;

    for (let i = 0; i < s.length; i++) {
      hash = s.charCodeAt(i) + ((hash << 5) - hash);
    }

    let color = "#";

    for (let i = 0; i < 3; i++) {
      const value = (hash >> (i * 8)) & 0xff;
      
      color += ("00" + value.toString(16)).substr(-2);
    }

    return color;
  };

  const avatarColor = stringToColor(user.email || user.name);
  const initials = user.name
    .split(" ")
    .map((n) => n[0])
    .join("")
    .toUpperCase();

  return (
    <Card
      elevation={3}
      sx={{
        width: "100%",
        borderRadius: 4,
        overflow: "hidden",
        background: `linear-gradient(145deg, ${alpha(theme.palette.background.paper, 0.95)} 0%, ${alpha(theme.palette.primary.light, 0.05)} 100%)`,
        border: `1px solid ${alpha(theme.palette.divider, 0.1)}`,
        position: "relative",
        "&::before": {
          content: '""',
          position: "absolute",
          top: 0,
          left: 0,
          right: 0,
          height: 4,
          background: `linear-gradient(90deg, ${theme.palette.primary.main}, ${theme.palette.secondary.main})`,
        },
      }}
    >
      <CardHeader
        avatar={
          <Avatar
            sx={{
              width: 80,
              height: 80,
              bgcolor: avatarColor,
              fontSize: "2rem",
              fontWeight: "bold",
              border: `4px solid ${alpha(theme.palette.background.paper, 0.8)}`,
              boxShadow: 4,
            }}
          >
            {initials}
          </Avatar>
        }
        title={
          <Typography
            variant="h5"
            fontWeight="bold"
            color="primary"
            sx={{
              textShadow: `0 2px 4px ${alpha(theme.palette.primary.main, 0.2)}`,
            }}
          >
            Профиль пользователя
          </Typography>
        }
        subheader={
          <Chip
            icon={<VerifiedUserIcon />}
            label="Активный профиль"
            size="small"
            color="success"
            variant="outlined"
            sx={{ mt: 1 }}
          />
        }
        sx={{
          pb: 2,
          background: `linear-gradient(90deg, ${alpha(theme.palette.primary.main, 0.08)} 0%, ${alpha(theme.palette.primary.main, 0.03)} 100%)`,
        }}
      />

      <CardContent>
        <Stack spacing={3}>
          {/* User Info Section */}
          <Box
            sx={{
              p: 3,
              borderRadius: 3,
              bgcolor: alpha(theme.palette.background.paper, 0.6),
              border: `1px solid ${alpha(theme.palette.divider, 0.08)}`,
              boxShadow: 1,
            }}
          >
            <Grid container spacing={3}>
              {/* Name Field */}
              <Grid size={{xs: 12, md: 6}}>
                <Box
                  sx={{
                    p: 2,
                    borderRadius: 2,
                    bgcolor: alpha(theme.palette.primary.main, 0.04),
                    border: `1px solid ${alpha(theme.palette.primary.main, 0.1)}`,
                    height: "100%",
                    transition: "all 0.2s ease",
                    "&:hover": {
                      bgcolor: alpha(theme.palette.primary.main, 0.08),
                      transform: "translateY(-2px)",
                      boxShadow: 2,
                    },
                  }}
                >
                  <Stack direction="row" spacing={2} alignItems="center">
                    <Avatar
                      sx={{
                        bgcolor: alpha(theme.palette.primary.main, 0.1),
                        color: theme.palette.primary.main,
                        width: 48,
                        height: 48,
                      }}
                    >
                      <PersonIcon />
                    </Avatar>
                    <Box>
                      <Typography
                        variant="caption"
                        color="text.secondary"
                        fontWeight="medium"
                        sx={{ display: "block", mb: 0.5 }}
                      >
                        Имя пользователя
                      </Typography>
                      <Typography
                        variant="h6"
                        fontWeight="bold"
                        sx={{
                          background: `linear-gradient(45deg, ${theme.palette.primary.main}, ${theme.palette.secondary.main})`,
                          backgroundClip: "text",
                          WebkitBackgroundClip: "text",
                          WebkitTextFillColor: "transparent",
                        }}
                      >
                        {user.name}
                      </Typography>
                    </Box>
                  </Stack>
                </Box>
              </Grid>

              {/* Email Field */}
              <Grid size={{xs: 12, md: 6}}>
                <Box
                  sx={{
                    p: 2,
                    borderRadius: 2,
                    bgcolor: alpha(theme.palette.info.main, 0.04),
                    border: `1px solid ${alpha(theme.palette.info.main, 0.1)}`,
                    height: "100%",
                    transition: "all 0.2s ease",
                    "&:hover": {
                      bgcolor: alpha(theme.palette.info.main, 0.08),
                      transform: "translateY(-2px)",
                      boxShadow: 2,
                    },
                  }}
                >
                  <Stack direction="row" spacing={2} alignItems="center">
                    <Avatar
                      sx={{
                        bgcolor: alpha(theme.palette.info.main, 0.1),
                        color: theme.palette.info.main,
                        width: 48,
                        height: 48,
                      }}
                    >
                      <EmailIcon />
                    </Avatar>
                    <Box>
                      <Typography
                        variant="caption"
                        color="text.secondary"
                        fontWeight="medium"
                        sx={{ display: "block", mb: 0.5 }}
                      >
                        Электронная почта
                      </Typography>
                      <Typography
                        variant="body1"
                        fontWeight="medium"
                        sx={{
                          wordBreak: "break-word",
                          color: theme.palette.info.dark,
                        }}
                      >
                        {user.email}
                      </Typography>
                    </Box>
                  </Stack>
                </Box>
              </Grid>
            </Grid>
          </Box>

          {/* Children Section */}
          {children && (
            <>
              <Divider
                sx={{
                  my: 2,
                  "&::before, &::after": {
                    borderColor: alpha(theme.palette.primary.main, 0.3),
                  },
                }}
              >
                <Chip
                  icon={<SettingsIcon />}
                  label="Управление профилем"
                  sx={{
                    fontWeight: "bold",
                    bgcolor: alpha(theme.palette.primary.main, 0.1),
                    color: theme.palette.primary.dark,
                    "& .MuiChip-icon": {
                      color: theme.palette.primary.main,
                    },
                  }}
                />
              </Divider>

              <Paper
                elevation={0}
                sx={{
                  p: 3,
                  borderRadius: 3,
                  bgcolor: alpha(theme.palette.background.paper, 0.8),
                  border: `1px solid ${alpha(theme.palette.primary.main, 0.15)}`,
                  boxShadow: `0 4px 20px ${alpha(theme.palette.primary.main, 0.08)}`,
                }}
              >
                <Stack spacing={2}>
                  <Typography
                    variant="h6"
                    fontWeight="bold"
                    textAlign="center"
                    sx={{
                      color: theme.palette.primary.dark,
                      display: "flex",
                      alignItems: "center",
                      justifyContent: "center",
                      gap: 1,
                    }}
                  >
                    <span>🔧</span>
                    <span>Доступные функции</span>
                  </Typography>
                  <Stack
                    direction={{ xs: "column", sm: "row" }}
                    spacing={2}
                    justifyContent="center"
                    alignItems="center"
                    flexWrap="wrap"
                    useFlexGap
                  >
                    {children}
                  </Stack>
                </Stack>
              </Paper>
            </>
          )}
        </Stack>
      </CardContent>
    </Card>
  );
};
