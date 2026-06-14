# Dissertation Meetings 🎓

> **Automated transcript generation and meeting management system for Dissertation Councils**

[![License](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)
[![.NET 9](https://img.shields.io/badge/.NET-9.0-512BD4.svg)](https://dotnet.microsoft.com/)
[![Next.js](https://img.shields.io/badge/Next.js-14-000000.svg)](https://nextjs.org/)
[![Docker](https://img.shields.io/badge/Docker-Compose-2496ED.svg)](https://docs.docker.com/compose/)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-17-336791.svg)](https://www.postgresql.org/)

---

## 📋 Overview

**DissertationMeetings** is a comprehensive platform designed to automate the workflow of Dissertation Council secretaries. The system processes noisy audio recordings from council meetings, performs speaker diarization, speech-to-text transcription, speaker identification, and generates formatted meeting minutes compliant with academic standards.

### ✨ Key Features

- 🎙️ **AI-Powered Transcription**: Leverages WhisperX and PyAnnote for accurate speech recognition and speaker diarization in noisy environments
- 👤 **Speaker Identification**: Matches voices against registered participant profiles using cosine similarity analysis
- 🤖 **LLM Enhancement**: Integrates DeepSeek for context-aware transcript refinement and speaker attribution
- 📝 **VAK-Compliant Output**: Generates formatted `.docx` transcripts following Higher Attestation Commission requirements
- 🔐 **Enterprise Authentication**: Keycloak-based RBAC with OIDC support
- 🐳 **Containerized Deployment**: Full Docker Compose setup for easy local development and production deployment
- 🔄 **Real-time Processing**: Asynchronous task handling for long-running transcription jobs

---

### Tech Stack

| Layer | Technology |
|-------|-----------|
| **Frontend** | Next.js 14, React 18, TypeScript, TailwindCSS |
| **Backend** | ASP.NET Core 9, C#, Entity Framework Core |
| **Speech Processing** | Flask, WhisperX, PyAnnote, PyTorch |
| **Database** | PostgreSQL 17 |
| **Authentication** | Keycloak, OpenID Connect, JWT |
| **LLM Integration** | DeepSeek API (OpenAI-compatible) |
| **DevOps** | Docker, Docker Compose, Nginx |

---

## 🚀 Quick Start

### Prerequisites

- Docker & Docker Compose v2.20+
- .NET 9 SDK (for local development)
- Node.js 20+ & npm/yarn (for frontend development)
- NVIDIA GPU with CUDA support (optional, for local WhisperX inference)

### 1. Clone the Repository

```bash
git clone https://github.com/Jam1333/dissertation-meetings.git
cd dissertationmeetings
```

### 2. Configure Environment Variables

Copy the example environment file and adjust values:

#### .env example

```env
# Database
POSTGRES_DB=dissertation_meetings
POSTGRES_USER=postgres
POSTGRES_PASSWORD=postgres
POSTGRES_CONNECTION_STRING="Host=postgres;Port=5432;Database=dissertation_meetings;Username=postgres;Password=postgres;Include Error Detail=true"

PGADMIN_DEFAULT_EMAIL=admin@admin.com
PGADMIN_DEFAULT_PASSWORD=password123

# Keycloak
KC_BOOTSTRAP_ADMIN_USERNAME=admin
KC_BOOTSTRAP_ADMIN_PASSWORD=admin
KC_AUTHORITY=http://identity:8080/keycloak/realms/dissertation-meetings
KC_ISSUER=http://localhost/keycloak/realms/dissertation-meetings
KC_AUDIENCE=web-api
KEYCLOAK_FRONTEND_URL=http://localhost/keycloak

# Frontend
AUTH_URL=http://localhost
AUTH_URL_INTERNAL=http://frontend:3000
AUTH_KEYCLOAK_ID=next-client
AUTH_KEYCLOAK_SECRET=...
AUTH_KEYCLOAK_ISSUER=http://localhost/keycloak/realms/dissertation-meetings
AUTH_SECRET=...

AUTH_SERVER_URL=http://identity:8080/keycloak/realms/dissertation-meetings
JWK_SET_URI=http://identity:8080/keycloak/realms/dissertation-meetings/protocol/openid-connect/certs

# Speech Recognition
SPEECH_SERVICE_URL=http://host.docker.internal:5100

# Deepseek
DEEPSEEK_URL=http://host.docker.internal:1234/v1/
DEEPSEEK_API_KEY=123
DEEPSEEK_MODEL=lmstudio-community/deepseek-r1-distill-qwen-14b
```

#### src/frontend/.env.local example

```env
BACKEND_URL=http://localhost:5000
NEXTAUTH_URL=http://localhost:3000
AUTH_KEYCLOAK_ID=next-client
AUTH_KEYCLOAK_SECRET=...
AUTH_KEYCLOAK_ISSUER=http://localhost/keycloak/realms/dissertation-meetings
NEXTAUTH_SECRET=...
KEYCLOAK_AUTH_SERVER_URL=http://localhost:8080/keycloak/realms/dissertation-meetings
JWK_SET_URI=http://localhost:8080/keycloak/realms/dissertation-meetings/protocol/openid-connect/certs

# Public
NEXT_PUBLIC_BACKEND_URL=http://localhost:5000
```

#### src/backend/SpeechRecognition/SpeechRecognition.Api/.env example

```env
DEVICE=cuda
COMPUTE_TYPE=float16
MODEL_TYPE=large-v3
HF_AUTH_TOKEN=...
```

> ⚠️ **Important**: Update sensitive values (`POSTGRES_PASSWORD`, `AUTH_SECRET`, API keys) before deployment.

### 3. Initialize Keycloak

Import the realm configuration:

```bash
# Via Keycloak Admin UI:
# 1. Start the stack: docker compose up -d keycloak
# 2. Login to http://localhost:8080/keycloak (admin/admin)
# 3. Go to "Realm settings" → "Partial import"
# 4. Upload: keycloak/realm-export.json
```

### 4. Start the Application

```bash
# Start all services
docker compose up -d

# View logs
docker compose logs -f

# Stop services
docker compose down
```

### 5. Access the Application

| Service | URL | Credentials |
|---------|-----|-------------|
| 🌐 Frontend | http://localhost | Via Keycloak login |
| 🔑 Keycloak Admin | http://localhost:8080/keycloak | `admin` / `admin` |
| 🗄️ pgAdmin | http://localhost:8180 | `admin@admin.com` / `password123` |
| ⚙️ API Swagger | http://localhost:5000/scalar/v1 | Bearer token required |

---

## ⚙️ Configuration Guide

### Core Services

#### PostgreSQL
```env
POSTGRES_DB=dissertation_meetings
POSTGRES_USER=postgres
POSTGRES_PASSWORD=your_secure_password
```

#### Keycloak
```env
KC_BOOTSTRAP_ADMIN_USERNAME=admin
KC_BOOTSTRAP_ADMIN_PASSWORD=your_admin_password
KC_AUTHORITY=http://identity:8080/keycloak/realms/dissertation-meetings
KC_ISSUER=http://localhost/keycloak/realms/dissertation-meetings
```

#### Speech Recognition (WhisperX)
```env
# Local GPU inference
SPEECH_SERVICE_URL=http://host.docker.internal:5100

# WhisperX configuration (src/backend/SpeechRecognition/.env)
DEVICE=cuda                    # or 'cpu'
COMPUTE_TYPE=float16           # or 'int8', 'float32'
MODEL_TYPE=large-v3            # Whisper model variant
HF_AUTH_TOKEN=your_hf_token    # HuggingFace token for gated models
```

#### LLM Integration (DeepSeek)
```env
DEEPSEEK_URL=http://host.docker.internal:1234/v1/
DEEPSEEK_API_KEY=your_api_key
DEEPSEEK_MODEL=lmstudio-community/deepseek-r1-distill-qwen-14b
```

> 💡 **Tip**: For local LLM testing, use [LM Studio](https://lmstudio.ai/) or [Ollama](https://ollama.ai/) with OpenAI-compatible API endpoint.

---

## 🔧 Development

### Backend (ASP.NET 9)

```bash
cd src/backend/DissertationMeetings/DissertationMeetings.Api
dotnet restore
dotnet run
```

### Frontend (Next.js)

```bash
cd src/frontend
npm install
npm run dev
```

### Speech Recognition Service

```bash
cd src/backend/SpeechRecognition/SpeechRecognition.Api
python -m venv venv
source venv/bin/activate  # Linux/macOS
pip install -r requirements.txt
python main.py
```

### Running Tests

```bash
# Backend tests
dotnet test

# Frontend tests
cd src/frontend && npm run test
```

---

## 📊 AI Pipeline Overview

The transcription workflow follows a 3-stage ensemble approach:

```mermaid
flowchart LR
    A[Noisy Audio Input] --> B[Stage 1: Primary Processing]
    
    subgraph B [Local Models]
        B1[WhisperX:<br/>Diarization + ASR]
        B2[PyAnnote:<br/>Speaker Embeddings]
        B3[Cosine Similarity:<br/>Voice Matching]
    end
    
    B --> C[Stage 2: LLM Enhancement]
    
    subgraph C [DeepSeek Integration]
        C1[Content Refinement]
        C2[Speaker Attribution<br/>for Low-Confidence Segments]
    end
    
    C --> D[Stage 3: Document Generation]
    
    subgraph D [Output]
        D1[VAK-Compliant DOCX]
        D2[Timestamped Transcript]
        D3[Confidence Annotations]
    end
```

### Speaker Identification Confidence Scale

| Score Range | Label | Action Required |
|-------------|-------|----------------|
| `0.80 – 1.00` | ✅ Absolutely Confident | None |
| `0.64 – 0.80` | 🟡 Almost Confident | Review if conflicting |
| `0.37 – 0.64` | 🟠 Most Likely | Manual verification recommended |
| `0.20 – 0.37` | 🔴 Not Excluded | Manual verification required |
| `0.00 – 0.20` | ⚪ Undetermined | Manual identification needed |

---

## 🔐 Security

- All API endpoints protected via Keycloak OIDC
- JWT tokens with short expiration and refresh flow
- Role-based access control
- Sensitive configuration via environment variables (never committed)
- CORS policies restricted to trusted origins

---

## 🤝 Contributing

Contributions are welcome! Please follow these steps:

1. Fork the repository
2. Create a feature branch: `git checkout -b feature/amazing-feature`
3. Commit changes: `git commit -m 'Add amazing feature'`
4. Push to branch: `git push origin feature/amazing-feature`
5. Open a Merge Request

### Coding Standards

- Backend: Follow [.NET Coding Conventions](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/coding-conventions)
- Frontend: ESLint + Prettier configuration included
- Commits: Use [Conventional Commits](https://www.conventionalcommits.org/) format

---

## 📄 License

This project is licensed under the GNU GENERAL PUBLIC License Version 3 – see the [LICENSE](LICENSE) file for details.

---

## 🙏 Acknowledgements

- [WhisperX](https://github.com/m-bain/whisperX) – High-accuracy speech recognition with word-level timestamps
- [PyAnnote](https://github.com/pyannote/pyannote-audio) – Neural speaker diarization toolkit
- [DeepSeek](https://deepseek.com) – Open-weight LLM for context refinement
- [Keycloak](https://www.keycloak.org) – Enterprise identity and access management
- The Dissertation Council community for domain expertise and requirements validation

## Showcase

![home](/images/1-home.jpeg)

![profile](/images/2-profile.jpeg)

![councils](/images/3-councils.jpeg)

![council](/images/4-council.jpeg)

![specialities](/images/5-specialities.jpeg)

![alt text](/images/6-speciality.jpeg)

![speciality](/images/7-meeting.jpeg)

![transcripts](/images/8-transcripts.jpeg)

![transcript](/images/9-transcript.jpeg)

![create-council](/images/10-create-council.jpeg)

![diarization](/images/11-diarization.jpg)

![diarization-filled](/images/12-diarization-filled.jpg)
