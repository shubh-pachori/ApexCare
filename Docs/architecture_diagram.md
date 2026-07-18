# System Architecture Diagrams
## Project: ApexCare — Real-time Telehealth & Medical Summarization Platform

This document outlines the system architecture, code architecture, and database concurrency/AI workflows for **ApexCare** using Mermaid diagrams.

---

## 1. High-Level System Architecture

This diagram illustrates how the client application interacts with the backend Web API, SignalR, PostgreSQL database, and various AWS cloud services.

```mermaid
graph TB
    subgraph Client ["Client Tier (React Frontend)"]
        ReactApp["React & TypeScript SPA"]
        Zustand["Zustand State Store"]
        WebRTC["WebRTC Video Client"]
        SignalRClient["SignalR WebSockets Client"]
    end

    subgraph ApiGateway ["Network / Security Gate"]
        CognitoJWT["AWS Cognito (JWT Verification)"]
    end

    subgraph Backend ["Application Tier (ASP.NET Core 8 Web API)"]
        MediatR["CQRS & MediatR Handlers"]
        EFCore["EF Core & PostgreSQL Driver"]
        SignalRHub["SignalR Hub (Real-time Notes & Status)"]
        AWSClient["AWS SDK Clients (Cognito, S3, Bedrock)"]
    end

    subgraph Storage ["Data Tier (PostgreSQL Database)"]
        PG["PostgreSQL Instance"]
        AppTable["Appointments Table (Optimistic Concurrency)"]
        NotesTable["ClinicalNotes (tsvector / tsquery GIN index)"]
    end

    subgraph AWS ["Cloud Tier (AWS Services)"]
        Cognito["AWS Cognito User Pool"]
        S3["AWS S3 Private Bucket"]
        Transcribe["AWS Transcribe"]
        Bedrock["AWS Bedrock (Claude 3.x)"]
    end

    %% Interactions
    ReactApp --> CognitoJWT
    CognitoJWT --> MediatR
    ReactApp --> WebRTC
    SignalRClient <--> SignalRHub
    
    MediatR --> EFCore
    MediatR --> AWSClient
    SignalRHub --> MediatR
    
    EFCore --> PG
    PG --> AppTable
    PG --> NotesTable

    AWSClient --> Cognito
    AWSClient --> S3
    AWSClient --> Bedrock
    AWSClient --> Transcribe
```

---

## 2. C# Clean Architecture Layers

ApexCare implements DDD (Domain-Driven Design) principles separating concerns into distinct projects within the .NET solution.

```mermaid
graph TD
    subgraph Presentation ["Presentation Layer (ApexCare.WebApi)"]
        Controllers["Endpoints & Controllers"]
        Middlewares["Auth & Exception Middlewares"]
        Hubs["SignalR Hubs"]
    end

    subgraph Application ["Application Layer (ApexCare.Application)"]
        Commands["CQRS Commands & Queries"]
        Validators["FluentValidation Rules"]
        Mappings["DTOs & AutoMapper Profiles"]
        Interfaces["Repository & AWS Interfaces"]
    end

    subgraph Infrastructure ["Infrastructure Layer (ApexCare.Infrastructure)"]
        DbContext["Postgres ApplicationDbContext"]
        Repositories["Repository Implementations"]
        AWSService["AWS S3/Transcribe/Bedrock Service Impl"]
    end

    subgraph Domain ["Domain Layer (ApexCare.Domain)"]
        Entities["Entities (User, Appointment, ClinicalNote)"]
        Exceptions["Domain Custom Exceptions"]
        ValueObjects["Value Objects"]
    end

    %% Dependency Directions (Clean Architecture Rule: Dependencies point inward)
    Presentation --> Application
    Presentation --> Infrastructure
    Infrastructure --> Application
    Infrastructure --> Domain
    Application --> Domain
```

---

## 3. Workflow Sequence Diagrams

### 3.1 Appointment Booking with Concurrency Resolution
This diagram shows how optimistic concurrency prevents double-booking at the database level when two patients simultaneously attempt to reserve a doctor's single slot.

```mermaid
sequenceDiagram
    autonumber
    actor PatientA as Patient A (Client)
    actor PatientB as Patient B (Client)
    participant API as Web API / EF Core
    participant DB as PostgreSQL Database

    Note over PatientA, PatientB: Both see Doctor is available at 10:00 AM UTC (Version = 1)
    
    PatientA ->> API: Book Appointment (DoctorId, Start: 10:00, Version = 1)
    PatientB ->> API: Book Appointment (DoctorId, Start: 10:00, Version = 1)
    
    rect rgb(200, 240, 200)
        Note over API, DB: Transaction A starts
        API ->> DB: SELECT Appointment WHERE DoctorId and Start (Locks / checks overlap)
        API ->> DB: INSERT Appointment (Status: 'Scheduled', Version = 1)
        DB -->> API: Save Success (Row Created)
        API -->> PatientA: HTTP 201 Created (Booking Confirmed)
    end

    rect rgb(240, 200, 200)
        Note over API, DB: Transaction B starts
        API ->> DB: SELECT Appointment WHERE DoctorId and Start (Overlap Check!)
        Note over API: Overlap detected or Version token mismatch!
        API -->> PatientB: HTTP 409 Conflict (Slot already booked)
    end
```

### 3.2 Consultation SOAP Note Generation Flow
This diagram details the sequence where audio recording is transcribed and summarized into a standard SOAP note using AWS services.

```mermaid
sequenceDiagram
    autonumber
    actor Doctor as Doctor (Client)
    participant API as Web API
    participant S3 as AWS S3 Vault
    participant Trans as AWS Transcribe
    participant Bedrock as AWS Bedrock (LLM)
    participant DB as PostgreSQL Database
    actor Patient as Patient (Client)

    Doctor ->> API: Complete Call & Upload Audio
    API ->> S3: Save Audio File (presigned upload URL used by Client)
    S3 -->> Doctor: Audio Upload Complete
    Doctor ->> API: Trigger Note Generation (S3Key)
    API ->> Trans: Start Transcription Job (Audio S3 URI)
    Note over Trans: Transcribing Audio...
    Trans -->> API: Transcription Text Result
    API ->> Bedrock: Generate SOAP Note Prompt (Transcript text)
    Note over Bedrock: Processing template generation...
    Bedrock -->> API: Formatted SOAP Markdown Content
    API ->> DB: Save ClinicalNote (Subjective, Objective, Assessment, Plan)
    API ->> Doctor: Return Generated SOAP Note
    API -x Patient: Sync Note UI (SignalR broadcast notes payload)
```
