# Project Overview

## What SANAD is

SANAD (SACMP — Smart Aid & Charity Management Platform) is a charity management platform intended to support family registration and case management, identity validation, document management and verification, needs assessment and scoring, donations and payment processing, fund allocation, payout authorization and execution, notifications, reporting, and audit trails.

## Agreed technology

- Backend: .NET 10 (LTS) ASP.NET Core Web API using Clean Architecture.
- Frontend: React + TypeScript + Vite, Axios, React Router.
- Database: SQL Server with EF Core; ASP.NET Core Identity + JWT.
- Repository: monorepo with two independently runnable applications.

## Scope and constraints

- Team of five developers, approximately 10-day timeline.
- SANAD is an Arabic platform. Approved user interfaces must support Arabic
  text and RTL layout, and backend/API text fields must preserve Unicode
  content. English or additional-language support remains an unresolved
  localization decision.
- Core Module 1 case lifecycle and role-scoped case reads are approved in
  requirements Section 5.2. Document-level proof lifecycle, detailed scoring,
  allocation/payout integration, and other module decisions remain unresolved;
  do not invent business rules.
- No hosting provider or availability assumption is treated as a constraint.
- Module 1 backend slices for family management and case management are
  implemented, including `CASEAPPROVAL`. The Module 1 frontend and the other
  four business modules remain incomplete.
- The proposed module ownership and integration rules are documented in
  [`integration/module-contracts.md`](integration/module-contracts.md). The
  ERD at [`architecture/sanad_erd.mermaid`](architecture/sanad_erd.mermaid) is
  the source for the verified entity model; remaining design questions are
  documented for team approval.

## Important principles

- Security and privacy for sensitive beneficiary data.
- Server-side authorization and validation; frontend checks are not security.
- Approved account types, role responsibilities, and data-access boundaries
  are defined in Sections 4–5 of
  [`requirements/requirements.md`](requirements/requirements.md). Treat that
  document as authoritative; do not infer role permissions from the current
  authentication foundation or ERD.
- Separation of duties and financial consistency for allocation and payout operations.
- Auditability and maintainability.
- Implement only agreed requirements; keep solutions simple.

## Implemented foundation

- Backend solution with Domain, Application, Infrastructure, API, UnitTests, and IntegrationTests projects.
- Identity + JWT authentication, eight seeded roles, required initial SuperAdmin account, and optional development-only Manager account.
- `/health`, login/registration/refresh/logout endpoints, `/api/me`, and role-protected authorization test endpoints.
- EF Core SQL Server configuration and initial Identity migration.
- Consistent API response envelope, validation mapping, exception handling, CORS, Swagger, and health checks.
- React frontend with login, protected routes, role guard, dashboard, Manager page, logout, access-denied state, and API error handling.
- Unit/integration tests on the backend and Vitest/React Testing Library tests on the frontend.
- Module 1 backend family/case persistence, APIs, case approval history, and
  family-triggered case pause/resume; see the Developer 1 handoff for exact
  implementation scope and verification status.
- Planned modules share one application, one `AppDbContext`, one SQL Server
  database, and one coordinated migration history; the project lead coordinates
  reviewed migration integration. Development uses `develop` as the shared
  integration branch and `main` as the stable release branch.

## Not implemented

Module 1 family/case frontend workflows; Module 2 document and assessment
workflows; Modules 3–5; cross-module document/scoring/allocation/payout
integration; Module 5 audit and notification workflows; donor
email-verification delivery; staff-management endpoints; payment gateways; and
microservices.

## Status

The authentication foundation is implemented and has been verified locally.
Identity seeds the eight approved roles and securely provisions the initial
SuperAdmin; the optional Manager bootstrap is Development-only. Module 1's
family and case backend slices have since been added; consult `README.md` and
the Developer 1 handoff for their exact status and verification. Donor
email-verification delivery and staff-management operations remain deferred.
Configuration, run instructions, verification commands, and the token-storage
decision are in `README.md`; the foundation architecture is described in
`docs/architecture/foundation.md`.

The ERD confirms the five-module ownership allocation. Its approved Identity
key decision, integrity constraints, and remaining design questions are
documented in
[`integration/module-contracts.md`](integration/module-contracts.md) and require
approval before implementation.
