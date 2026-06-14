import {
  Container,
  Typography,
  Grid,
  Card,
  CardContent,
  Button,
  Box,
  Paper,
} from "@mui/material";
import MeetingRoomIcon from "@mui/icons-material/MeetingRoom";
import PeopleIcon from "@mui/icons-material/People";
import MicIcon from "@mui/icons-material/Mic";
import Link from "next/link";

export default function HomePage() {
  const features = [
    {
      icon: <MeetingRoomIcon fontSize="large" color="primary" />,
      title: "Собрания",
      description:
        "Управляйте заседаниями диссертационных советов: создавайте, редактируйте и просматривайте повестки, протоколы и результаты голосований.",
    },
    {
      icon: <PeopleIcon fontSize="large" color="primary" />,
      title: "Участники",
      description:
        "Ведите учёт членов совета, их ролей и явки. Просматривайте историю участия в заседаниях.",
    },
    {
      icon: <MicIcon fontSize="large" color="primary" />,
      title: "Транскрибация",
      description:
        "Автоматическая расшифровка аудиозаписей собраний с привязкой к повестке. Быстрый поиск по тексту выступлений.",
    },
  ];

  return (
    <Box
      sx={{
        bgcolor: "background.default",
        maxWidth: "80vw",
        minWidth: "325px",
        minHeight: "100vh",
        py: 8,
      }}
    >
      <Container maxWidth="lg">
        <Paper
          elevation={3}
          sx={{
            p: 6,
            mb: 6,
            textAlign: "center",
            background: "linear-gradient(135deg, #667eea 0%, #764ba2 100%)",
            color: "white",
            borderRadius: 4,
          }}
        >
          <Typography
            variant="h2"
            component="h1"
            gutterBottom
            fontWeight="bold"
            sx={{ wordBreak: "break-all" }}
          >
            Диссертационные советы
          </Typography>
          <Typography variant="h5" component="p" sx={{ opacity: 0.9, mb: 2 }}>
            Учёт собраний, участников и транскрибация
          </Typography>
          <Typography
            variant="body1"
            sx={{ maxWidth: 700, mx: "auto", opacity: 0.8 }}
          >
            Единая система для планирования заседаний, контроля состава совета и
            автоматической обработки аудиозаписей.
          </Typography>
          <Link href={"/councils"}>
            <Button
              variant="contained"
              size="large"
              sx={{
                mt: 4,
                bgcolor: "white",
                color: "primary.main",
                "&:hover": { bgcolor: "grey.100" },
              }}
            >
              Перейти к советам
            </Button>
          </Link>
        </Paper>

        <Typography
          variant="h4"
          component="h2"
          align="center"
          gutterBottom
          sx={{ mb: 4, fontWeight: 500 }}
        >
          Возможности приложения
        </Typography>
        <Grid container spacing={4}>
          {features.map((feature, index) => (
            <Grid key={index} size={{ xs: 12, sm: 6, md: 4 }}>
              <Card
                sx={{
                  height: "100%",
                  display: "flex",
                  flexDirection: "column",
                  borderRadius: 3,
                  transition: "transform 0.2s",
                  "&:hover": { transform: "scale(1.02)" },
                }}
              >
                <CardContent sx={{ flexGrow: 1, textAlign: "center" }}>
                  <Box sx={{ mb: 2 }}>{feature.icon}</Box>
                  <Typography gutterBottom variant="h5" component="h3">
                    {feature.title}
                  </Typography>
                  <Typography variant="body2" color="text.secondary">
                    {feature.description}
                  </Typography>
                </CardContent>
              </Card>
            </Grid>
          ))}
        </Grid>

        <Box sx={{ mt: 8, textAlign: "center" }}>
          <Typography variant="h5" gutterBottom>
            Почему стоит выбрать нас?
          </Typography>
          <Typography variant="body1" color="text.secondary" paragraph>
            Мы объединили всё необходимое для эффективной работы диссертационных
            советов в одном месте.
          </Typography>
          <Grid container spacing={3} sx={{ mt: 4 }}>
            <Grid size={{ xs: 12, sm: 4 }}>
              <Paper
                variant="outlined"
                sx={{
                  height: "100%",
                  paddingY: 2,
                  display: "flex",
                  flexDirection: "column",
                  justifyContent: "center",
                }}
              >
                <Typography variant="h6">🔒 Безопасность</Typography>
                <Typography variant="body2" color="text.secondary">
                  Данные надёжно защищены, разграничение прав доступа.
                </Typography>
              </Paper>
            </Grid>
            <Grid size={{ xs: 12, sm: 4 }}>
              <Paper
                variant="outlined"
                sx={{
                  height: "100%",
                  paddingY: 2,
                  display: "flex",
                  flexDirection: "column",
                  justifyContent: "center",
                }}
              >
                <Typography variant="h6">⚡ Быстрота</Typography>
                <Typography variant="body2" color="text.secondary">
                  Мгновенный поиск по транскрибациям и протоколам.
                </Typography>
              </Paper>
            </Grid>
            <Grid size={{ xs: 12, sm: 4 }}>
              <Paper
                variant="outlined"
                sx={{
                  height: "100%",
                  paddingY: 2,
                  display: "flex",
                  flexDirection: "column",
                  justifyContent: "center",
                }}
              >
                <Typography variant="h6">📊 Аналитика</Typography>
                <Typography variant="body2" color="text.secondary">
                  Отчёты по активности участников и ходу заседаний.
                </Typography>
              </Paper>
            </Grid>
          </Grid>
        </Box>

        <Box
          sx={{
            mt: 6,
            pt: 4,
            borderTop: 1,
            borderColor: "divider",
            textAlign: "center",
          }}
        >
          <Typography variant="body2" color="text.secondary">
            © {new Date().getFullYear()} Диссертационные советы. Все права
            защищены.
          </Typography>
        </Box>
      </Container>
    </Box>
  );
}
