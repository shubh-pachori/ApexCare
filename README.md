# ApexCare — Real-time Telehealth & Medical Summarization Platform

ApexCare is a secure, real-time Telehealth portal connecting patients and doctors via virtual visits. It features timezone-aware appointment booking, collaborative real-time clinical notes, AWS S3 document vault, and AI-driven consultation transcription and SOAP note generation using AWS Bedrock and AWS Transcribe.

---

## 🛠️ Technology Stack
- **Frontend (React)**: React 19, TypeScript, Tailwind CSS v4, Zustand.
- **Backend (C# .NET 8)**: ASP.NET Core Web API, Clean Architecture, CQRS (MediatR), SignalR Hubs.
- **Database (PostgreSQL)**: Entity Framework Core, GIN-indexed tsvector search, Optimistic Concurrency tokens.
- **Cloud Services (AWS)**: Amazon S3 (Vault storage with pre-signed URLs), AWS Transcribe (dialogue speech-to-text), AWS Bedrock (Claude 3 Haiku for clinical SOAP note templates), AWS Cognito (RBAC/JWT verification).
  *(A configuration toggle `Aws:UseMockAws: true` runs local simulations for all AWS services to enable zero-credential local development).*

---

## 🔑 Developer Login Credentials (Mock Auth)
When running in local mock mode (`Aws:UseMockAws: true` in `appsettings.json`), you can sign in directly using the pre-seeded accounts. No password is required.

- **Doctor Account**:
  - **Email**: `doctor@apexcare.com`
  - **Role**: `Doctor`
  - **Seeded Name**: `Dr. Jane Smith`
- **Patient Account**:
  - **Email**: `patient@apexcare.com`
  - **Role**: `Patient`
  - **Seeded Name**: `John Doe`

---

## 📂 Project Structure
```text
├── docker-compose.yml              # Local PostgreSQL container setup
├── README.md                       # Project introduction & setup
├── Docs/
│   ├── srs_document.md             # Software Requirements Specification
│   └── architecture_diagram.md     # System & Sequence Architecture Diagrams
├── Backend/
│   ├── ApexCare.sln
│   ├── ApexCare.Domain/            # Entities, Value Objects, Domain Exceptions
│   ├── ApexCare.Application/       # MediatR CQRS, DTOs, Validation, Interfaces
│   ├── ApexCare.Infrastructure/    # PostgreSQL EF Core, AWS Mock/Real services, Auth
│   └── ApexCare.WebApi/            # Controllers, Hubs, Middlewares, Program.cs
└── Frontend/
    ├── package.json
    ├── tailwind.config.js
    ├── vite.config.ts
    └── src/
        ├── components/             # Scheduling, Video Call, Collaborative Notes, Documents
        ├── store/                  # Zustand global state (Auth, Appointments, SignalR)
        ├── views/                  # Dashboard, Consultation Room, Login
        ├── App.tsx
        └── index.css
```

---

## 🚀 How to Run Locally

### 1. Start the Database
Ensure Docker Desktop is open and run the database container:
```bash
docker compose up -d
```

### 2. Run the C# Web API
This will automatically connect to the running PostgreSQL container, run schema migrations, create full-text search indexes, seed default data, and start the server:
```bash
dotnet run --project Backend/ApexCare.WebApi/ApexCare.WebApi.csproj
```
- **Swagger Docs UI**: `http://localhost:5000/` (opens at root)
- **SignalR WebSocket Hub**: `http://localhost:5000/hubs/consultation`

### 3. Run the React Client
```bash
cd Frontend
npm install
npm run dev
```
- **Web App URL**: `http://localhost:5173`

---

## 📄 Documentation
- **[SRS Document](Docs/srs_document.md)**: Full requirements and specifications.
- **[Architecture Diagrams](Docs/architecture_diagram.md)**: System design and sequence diagrams.
