# Examination System

A course and exam platform: instructors build a question bank, assemble quizzes and finals, enroll
students and grade submissions; students take their exams and review their answers.

Two deployables in one repository:

```
backend/    ASP.NET Core 8 Web API (EF Core, SQL Server in production, SQLite for local development)
frontend/   React + TypeScript single page app (Vite) over the same API
```

## Demo accounts

These are created by the development seed. Sign in with the username or the email, and the
password shown here. Change or delete them before this ever runs anywhere public.

| Role | Username | Email | Password |
| --- | --- | --- | --- |
| Instructor | `mona.adel` | `mona.adel@example.com` | `Passw0rd!` |
| Instructor | `karim.fahmy` | `karim.fahmy@example.com` | `Passw0rd!` |
| Student | `yara.hassan` | `yara.hassan@example.com` | `Passw0rd!` |
| Student | `omar.nabil` | `omar.nabil@example.com` | `Passw0rd!` |
| Student | `salma.fouad` | `salma.fouad@example.com` | `Passw0rd!` |

`yara.hassan` already has one graded quiz, so the results screens are not empty. `omar.nabil`
has two exams waiting, so the take-an-exam flow can be tried straight away.

Passwords are stored as hashes; the seed hashes these same values.

## Running it locally

### Backend

```bash
cd backend/ExaminationSystem
dotnet run
```

In `Development` the API uses a local SQLite file (`backend/ExaminationSystem/App_Data/examination.db`),
creates the schema on start and seeds demo data, so nothing else is needed. It listens on
`http://localhost:5196` and serves Swagger at `/swagger`.

The seed only ever runs in Development and only when the database is empty. The accounts it
creates are listed under [Demo accounts](#demo-accounts).

### Frontend

```bash
cd frontend
npm install
npm run dev
```

The dev server runs on `http://localhost:5173` and proxies `/api` to `http://localhost:5196`.
Point it at another API with `VITE_API_URL` (absolute URL) or `VITE_API_PROXY` (dev proxy target).

### Tests

```bash
cd backend/ExaminationSystem.Tests
dotnet test
```

47 tests run against a real SQLite database, so the EF queries and the mapping run for real.

## Configuration

| Setting | Where | Notes |
| --- | --- | --- |
| `ConnectionStrings:DefaultConnection` | `appsettings.json`, `ConnectionStrings__DefaultConnection` | SQL Server connection string |
| `Database:Provider` | `appsettings.json` / `appsettings.Development.json` | `SqlServer` (default) or `Sqlite` |
| `Database:SqlitePath` | development only | Where the local database file lives |
| `JWT:Key` | environment variable `JWT__Key` | **Never commit it.** Outside Development the API refuses to start without it; in Development a random key is generated per process |
| `JWT:Issuer`, `JWT:Audience`, `JWT:DurationInMinutes` | `appsettings.json` | Token issuer, audience and lifetime |
| `Cors:AllowedOrigins` | `appsettings.json` / development | Origins allowed to call the API from a browser |

The signing key that used to be hardcoded in this repository is public and must be treated as
compromised: it is no longer used anywhere, and any token signed with it is rejected.

## API

Every response uses the same envelope:

```json
{ "data": ..., "isSuccess": true, "isError": 0, "message": "" }
```

`isError` carries a domain error code (`Models/Enums/ErrorCode.cs`) and `message` explains it.
A "nothing found" result is `isSuccess: false` with a not-found code, which the frontend renders
as an empty list.

| Area | Routes |
| --- | --- |
| Auth | `POST /api/auth/login` |
| Courses | `GET /api/Course/Courses`, `GET /api/Course/GetByID/{id}`, `GET /api/Course/filter`, `POST /api/Course`, `PUT /api/Course/Update{id}`, `DELETE /api/Course/{id}`, `GET /api/Course/{id}/students`, `GET /api/Course/{id}/exams`, `POST /api/Course/{id}/AssignInstructor/{instructorId}`, `POST /api/Course/{id}/AssignExam/{examId}` |
| Exams | `GET /api/Exam`, `GET /api/Exam/{id}`, `GET /api/Exam/filter`, `POST /api/Exam`, `PUT /api/Exam/{id}`, `DELETE /api/Exam/{id}`, `GET /api/Exam/{id}/questions`, `POST /api/Exam/assign-question`, `POST /api/Exam/{id}/evaluate` |
| Questions | `GET /api/Question`, `GET /api/Question/{id}`, `GET /api/Question/filter`, `POST /api/Question`, `PUT /api/Question/{id}`, `DELETE /api/Question/{id}`, `GET /api/Question/instructor/{id}`, `GET /api/Question/level/{level}` |
| Choices | `GET /api/Choice`, `GET /api/Choice/{id}`, `GET /api/Choice/question/{questionId}`, `POST /api/Choice`, `PUT /api/Choice/{id}`, `DELETE /api/Choice/{id}` |
| Students | `GET /api/Student`, `GET /api/Student/{id}`, `GET /api/Student/filter`, `POST /api/Student`, `PUT /api/Student/{id}`, `DELETE /api/Student/{id}`, `POST /api/Student/enroll`, `DELETE /api/Student/course/remove`, `GET /api/Student/{id}/courses`, `GET /api/Student/{id}/exams`, `POST /api/Student/exam/start`, `POST /api/Student/exam/submit` |
| Instructors | `GET /api/Instructor/Instructors`, `GET /api/Instructor/{id}`, `GET /api/Instructor/filter`, `POST /api/Instructor`, `PUT /api/Instructor/{id}`, `DELETE /api/Instructor/{id}`, `GET /api/Instructor/{id}/courses`, `GET /api/Instructor/course/{id}/students`, `GET /api/Instructor/{id}/questions`, `GET /api/Instructor/exam/{id}/questions`, `POST /api/Instructor/student/answers`, `POST /api/Instructor/assign/student`, `POST /api/Instructor/assign/exam`, `POST /api/Instructor/assign/exam/student`, `POST /api/Instructor/assign/question`, `DELETE /api/Instructor/remove/question` |

## Backend structure

```
backend/ExaminationSystem/
  Controllers/     HTTP endpoints, one per resource; thin, they delegate to services
  Services/        Use cases, validation and the response envelope
  Repositories/    EF Core queries, one per aggregate, over a shared DbContext
  Models/          Entities and domain enums
  DTOs/            Service-level contracts
  ViewModels/      Request and response shapes exposed by the API
  Data/            DbContext, development seeder
  Filters/         Error handler and the per-request transaction
  Helper/          AutoMapper profile, JWT options and token generator
```

Dependencies point one way: controller -> service -> repository -> `DbContext`. Everything is
resolved through the DI container, so a service can be tested with a database of its own and the
request transaction actually spans the repositories that write.

## Frontend structure

```
frontend/src/
  api/         typed client, one function per endpoint, and the response envelope handling
  auth/        session context, JWT decoding, sign in and sign out
  components/  layout, table, modal, form and feedback primitives
  pages/       login, dashboard, courses, exams, questions, students, instructors, exam taking
```

## Notes

- Authorization: the API issues and validates JWT tokens, but the endpoints are not decorated with
  `[Authorize]` yet, so any caller can read the API. Adding role rules is the next security step and
  changes who can call what, so it is left as an explicit decision.
- Migrations still target SQL Server; the SQLite path exists for development and tests only.
- Passwords are stored and compared as plain text, as in the original project. Hashing them is a
  behavioural change for existing accounts and is left for a separate step.
