# Examination System

A course and exam platform: instructors build a question bank, assemble quizzes and finals, enroll
students and grade submissions; students take their exams and review their answers.

Two deployables in one repository:

```
backend/    ASP.NET Core 8 Web API (EF Core, SQL Server in production, SQLite for local development)
frontend/   React + TypeScript single page app (Vite) over the same API
```

## Demo accounts

Every project uses the same demo accounts, so there is only one set to remember. The
development seed creates these; the password is the same for all of them.

| Role | Username | Password | Email |
| --- | --- | --- | --- |
| Admin | `admin` | `Passw0rd!` | `admin@example.com` |
| Staff (instructor) | `staff` | `Passw0rd!` | `staff@example.com` |
| Student | `student` | `Passw0rd!` | `student@example.com` |

Sign in with the username or the email. `admin` and `staff` can manage courses, exams,
questions and people; `student` sees only his own courses and exams.

Seeding is development only: it runs when `ASPNETCORE_ENVIRONMENT=Development` and the
database is empty, and it never runs on a Production start. A Production deployment has no
demo accounts, and no default admin password exists in configuration; the API also refuses to
start outside Development unless `JWT__Key` is set. `student` already has
one graded quiz and one exam waiting, so the result and exam-taking screens are not empty.
Passwords are stored as hashes; the seed hashes these same values. Change or delete these
accounts before this ever runs anywhere public.

## Screenshots

| | |
| --- | --- |
| Sign in | ![Sign in](docs/screenshots/01-login.png) |
| Dashboard | ![Dashboard](docs/screenshots/02-dashboard.png) |
| Courses | ![Courses](docs/screenshots/03-courses.png) |
| Exam and its questions | ![Exam](docs/screenshots/06-exam-detail.png) |
| Question with its choices | ![Question](docs/screenshots/08-question-detail.png) |
| Student: assigned exams | ![My exams](docs/screenshots/15-my-exams.png) |
| Student: taking an exam | ![Take exam](docs/screenshots/16-take-exam.png) |
| Phone layout | ![Phone](docs/screenshots/phone-dashboard.png) |

## Running it locally

### Backend

```bash
cd backend/src/ExaminationSystem.Api
dotnet run
```

In `Development` the API uses a local SQLite file (`backend/src/ExaminationSystem.Api/App_Data/examination.db`),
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
cd backend
dotnet test
```

49 tests run against a real SQLite database, so the EF queries and the mapping run for real.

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

`isError` carries a domain error code (`backend/src/ExaminationSystem.Domain/Enums/ErrorCode.cs`) and `message` explains it.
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

Four projects, one direction of dependency: `Api` and `Infrastructure` depend on `Application`,
and `Application` depends on `Domain`. Nothing points back the other way. Controllers depend on
service interfaces, services on repository interfaces, and only `Program.cs` knows which
implementation each interface gets.

```
backend/src/ExaminationSystem.Domain/          Entities and enums, no dependencies
backend/src/ExaminationSystem.Application/     Use cases, DTOs, the response envelope,
                                               repository and service interfaces, AutoMapper profile input
backend/src/ExaminationSystem.Infrastructure/  DbContext, migrations, repositories, password hashing,
                                               token generation, development seeder
backend/src/ExaminationSystem.Api/             Controllers, view models, mapping profile, middleware,
                                               Program.cs (the composition root)
backend/tests/ExaminationSystem.Tests/         Tests against a real SQLite database
```

Dependencies point one way: controller -> service -> repository -> `DbContext`. Everything is
resolved through the DI container, so a service can be tested with a database of its own and the
request transaction actually spans the repositories that write.

## Known advisories

`AutoMapper` stays on **14.0.0**, which `dotnet list package --vulnerable` reports as carrying three
high-severity advisories. They are known, and staying is a decision, not an oversight.

| Advisory | CVE | What it is | Fixed in |
| --- | --- | --- | --- |
| GHSA-rvv3-g6hj-g44x | CVE-2026-32933 | Denial of service: uncontrolled recursion when mapping deeply nested object graphs | 15.1.1 / 16.1.1 |
| GHSA-gpwp-5797-mjff | CVE-2026-128081 | The same recursion, through mapping paths that bypass `MaxDepth` | 15.1.4 / 16.3.0 |
| GHSA-6vhm-j9h7-f9gh | CVE-2026-128082 | The same recursion, through constructor parameters | 15.1.4 / 16.3.0 |

Why this stays on 14.0.0:

- **The graphs are shallow.** A course maps to its instructor, an exam to its questions to their
  choices, a student exam to its answers. No request can drive the recursion those advisories
  describe, so the exposure here is theoretical.
- **The fixed versions are a licensing change, not a version bump.** From 15.0.0 AutoMapper ships
  under RPL-1.5, or a paid commercial licence from Lucky Penny Software, instead of MIT. Adopting
  one is a decision for the project owner, not a routine upgrade.
- **Dropping it is not small.** Removing AutoMapper means hand-writing 69 mappings and 27 query
  projections, and the mapping layer is what the response shape depends on.

If the project ever moves to a licence or an audience where this matters, the order to do it in is
the API layer first, then one service at a time, diffing the endpoints' responses against the
previous build at each step.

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
- Passwords are hashed with ASP.NET Core Identity's PBKDF2 hasher. Accounts that predate hashing
  still compare as plain text once and are re-hashed on the next successful sign-in.
