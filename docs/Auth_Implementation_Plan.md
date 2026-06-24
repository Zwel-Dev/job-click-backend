# Authentication & Authorization — Implementation Plan

> Backend: **JobClick.Api** (ASP.NET Core 8, Clean Architecture, MySQL/EF Core, MediatR).
> Frontend contract: [`06_API_Contract_Assumptions.md`](../../Job-Click-Frontend/docs/planning/06_API_Contract_Assumptions.md) ·
> Auth module spec: [`01_Auth_and_Onboarding.md`](../../Job-Click-Frontend/docs/planning/02_Module_Breakdown/01_Auth_and_Onboarding.md) ·
> Models: `Job-Click-Frontend/src/app/core/models/{auth,user}.model.ts`.

This document breaks the work into **phases**. Each phase has tasks (checkboxes), the endpoints it
delivers, and acceptance criteria. Status legend: ✅ done · 🟡 partial · ⬜ not started.

---

## 0. How each actor gets an account

Registration is **not** one flow — it differs by role. This is the backbone of the whole plan.

| Actor | How they are created | Entry point | Company scope |
| --- | --- | --- | --- |
| **Candidate** | Self-registration | `POST /auth/register` | none |
| **Company Admin** | Self-registration (also creates the Company) | `POST /auth/register-company` | owns a new company |
| **Recruitment Manager** | **Invited** by Company Admin | invite → `POST /auth/accept-invitation` | joins inviter's company |
| **Recruiter** | **Invited** by Company Admin / Recruitment Manager | invite → `POST /auth/accept-invitation` | joins inviter's company |
| **Hiring Manager** | **Invited** by Company Admin / Recruitment Manager | invite → `POST /auth/accept-invitation` | joins inviter's company |
| **Platform Admin** | **Provisioned** (seed / bootstrap config) — no public signup | `Bootstrap:AdminPassword` seed | none |

Key consequence: recruiter/manager/hiring-manager accounts come from the **invitation flow**
(`company_invitations` table), *not* a public register endpoint. Only candidates and company admins
self-serve. Platform admins are seeded.

---

## 1. Roles & permission model

- Roles (`role-code.enum.ts`): `PLATFORM_ADMIN`, `COMPANY_ADMIN`, `RECRUITMENT_MANAGER`, `RECRUITER`, `HIRING_MANAGER`, `CANDIDATE`.
- A user can hold **multiple** `user_roles`; employer roles are **company-scoped** (`user_roles.company_id`), candidate/platform-admin are global.
- Authorization is **role-based** for the MVP (the permission matrix is fixed per role — see `Project_Doc §13`).
  Dynamic per-capability permissions (`PERMISSIONS`/`ROLE_PERMISSIONS`) are deferred.
- Cross-cutting rule: employer endpoints must enforce **company scoping** — a recruiter only ever
  acts on data belonging to their `company_id`.

---

## Phase 0 — Foundation ✅ (done)

Identity data model + crypto + token plumbing.

- [x] Entities: `users`, `roles`, `user_roles`, `refresh_tokens`, `verification_tokens`, `password_reset_tokens`
- [x] `IPasswordHasher` → BCrypt
- [x] `IJwtTokenService` → HS256 access token (`userID`, `email`, role claims, optional `companyID`) + opaque refresh token + SHA-256 token hashing
- [x] `JwtAuth` options (key/issuer/lifetimes) normalized at startup; JwtBearer validates the same key/issuer
- [x] `DbSeeder` seeds the 6 roles + an optional bootstrap Platform Admin (`Bootstrap:AdminEmail/AdminPassword`)
- [x] `InitialCreate` migration (tables, unique keys, indexes)

**Acceptance:** app boots, `roles` seeded, JWT can be issued and validated.

---

## Phase 1 — Core authentication ✅ (done)

Self-service auth for candidates and company admins + the session lifecycle.

**Endpoints** (`/api/v1/auth/*`):

- [x] `POST /register` — candidate signup → `RegisterResult`
- [x] `POST /register-company` — company + admin signup → `RegisterResult`
- [x] `POST /login` — → `{ token, refreshToken, expiresAt, user }`
- [x] `POST /refresh` — rotate refresh token, issue new session
- [x] `POST /logout` — revoke presented refresh token
- [x] `POST /verify-email` · `POST /verify-phone` — confirm OTP
- [x] `POST /forgot-password` · `POST /reset-password`
- [x] `GET /me` — current user + roles + active company (requires bearer)

**Cross-cutting (done):** FluentValidation on every command, `ValidationBehavior` pipeline,
`ApiError` exception middleware, `{ data }` envelopes, camelCase + `SCREAMING_SNAKE` enum JSON,
unique-email guard, refresh-token rotation, password-change revokes refresh tokens.

**Known gaps to close in later phases:** OTP / reset tokens are **logged, not delivered** (Phase 4);
no rate limiting or lockout yet (Phase 4); `/me` is the only authorized endpoint (Phase 3).

**Acceptance:** a candidate and a company admin can register, verify, log in, refresh, and call `/me`.

---

## Phase 2 — Team onboarding via invitations ⬜ (recruiter / manager / hiring manager)

The missing registration path: employer team members join an **existing** company by invitation.
Backed by the `company_invitations` table.

**Tasks**

- [ ] `POST /company/team/invite` — Company Admin (or Recruitment Manager) invites an email + role; creates a single-use token, status `Pending`, expiry; (email send is Phase 4)
- [ ] `GET  /auth/invitations/{token}` — public: validate a token, return invite preview (company, role, email)
- [ ] `POST /auth/accept-invitation` — body `{ token, fullName, password }`: create the `User`, attach `UserRole` (role + `company_id`), mark account `Active`, set invite `Accepted`, link `accepted_user_id`, then issue a session
- [ ] `POST /company/team/invitations/{id}/revoke` — set `Revoked`
- [ ] `POST /company/team/invitations/{id}/resend` — new token + expiry
- [ ] Guard rules: only employer roles can invite; cannot invite an email that already belongs to the company; expired/used tokens rejected; enforce `(company_id, email)` unique while `Pending`

**Acceptance:** a Company Admin invites a recruiter; the recruiter accepts, lands in the company with
the `RECRUITER` role, and can log in.

---

## Phase 3 — Authorization (RBAC) ⬜

Turn the role claims into enforced access control.

**Tasks**

- [ ] Apply `[Authorize]` globally; mark only the public auth endpoints `[AllowAnonymous]`
- [ ] Role policies / constants for `PLATFORM_ADMIN`, `COMPANY_ADMIN`, `RECRUITMENT_MANAGER`, `RECRUITER`, `HIRING_MANAGER`, `CANDIDATE`
- [ ] Authorization helpers: `[Authorize(Roles = ...)]` or named policies on controllers (`/admin/*` → PlatformAdmin, `/employer/*` → employer roles, `/candidate/*` → Candidate)
- [ ] **Company-scoping**: a `ICurrentUserContext` extension exposing `CompanyId`; a filter/guard so employer handlers only touch their company's data (reject/scope by `company_id`)
- [ ] **Active-company resolution** for multi-company users (the JWT carries `companyID`; add an "active company" switch if a user belongs to >1 company)
- [ ] Map authorization failures to **403** `ApiError` (and 401 for missing/expired token) — consistent with the contract
- [ ] (Deferred) dynamic permission matrix — only if per-capability grants become real

**Acceptance:** a recruiter calling an `/admin/*` route gets 403; a recruiter cannot read another
company's jobs/applicants; a platform admin can.

---

## Phase 4 — Security hardening ⬜

Make the system production-safe.

- [ ] **Email/SMS delivery** for OTP, password reset, and invitations (pluggable `INotificationSender`; AWS SES/SNS or SMTP)
- [ ] **Rate limiting** on `/login`, `/forgot-password`, `/verify-*` (ASP.NET rate limiter)
- [ ] **Account lockout** after N failed logins (track attempts; temporary lock)
- [ ] **Refresh-token reuse detection** — if a revoked token is presented, revoke the whole token family
- [ ] **Password policy** (length/complexity) centralized; optional breached-password check
- [ ] **Auth audit events** (login success/failure, password reset, role change) → `audit_logs` / `activity_logs`
- [ ] Optional **HTTP-only cookie** transport for the token (JwtBearer already reads an `authToken` cookie)
- [ ] Optional **CAPTCHA** on register/forgot

**Acceptance:** brute-force login is throttled and locks out; reused refresh tokens are rejected;
real emails are delivered.

---

## Phase 5 — Tests, docs & DX ⬜

- [ ] Unit tests for handlers (register/login/refresh/accept-invitation/reset)
- [ ] Integration tests (WebApplicationFactory + test DB) covering each actor's full journey
- [ ] Swagger: request/response examples, auth scheme already wired
- [ ] Postman/HTTP collection for the auth endpoints
- [ ] Update backend `README.md` auth section as phases land

**Acceptance:** `dotnet test` green; the four onboarding journeys (candidate, company admin, invited
recruiter, seeded platform admin) are covered end-to-end.

---

## Endpoint summary (target state)

| Method | Path | Auth | Phase |
| --- | --- | --- | --- |
| POST | `/auth/register` | anon | 1 ✅ |
| POST | `/auth/register-company` | anon | 1 ✅ |
| POST | `/auth/login` | anon | 1 ✅ |
| POST | `/auth/refresh` | anon (refresh token) | 1 ✅ |
| POST | `/auth/logout` | anon/bearer | 1 ✅ |
| POST | `/auth/verify-email` · `/verify-phone` | anon/bearer | 1 ✅ |
| POST | `/auth/forgot-password` · `/reset-password` | anon | 1 ✅ |
| GET  | `/auth/me` | bearer | 1 ✅ |
| GET  | `/auth/invitations/{token}` | anon | 2 ⬜ |
| POST | `/auth/accept-invitation` | anon | 2 ⬜ |
| POST | `/company/team/invite` | CompanyAdmin / RecruitmentManager | 2 ⬜ |
| POST | `/company/team/invitations/{id}/revoke` · `/resend` | CompanyAdmin / RecruitmentManager | 2 ⬜ |

---

## Suggested execution order

1. **Phase 3 (RBAC)** first if you want existing endpoints locked down before adding more surface, **or**
2. **Phase 2 (invitations)** first to complete all six actors' onboarding, then **Phase 3** to enforce access.

Recommended: **2 → 3 → 4 → 5** (finish onboarding for every role, then enforce, then harden, then test).
