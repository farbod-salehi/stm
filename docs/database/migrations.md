**Note:** _Entries are listed in chronological order. New migrations must be appended at the end._
<br />

# Database Migrations

## InitialCreate

Date: 2026-12-11

### Purpose

Create the initial STM database schema based on the domain model.

### Included

- Tenant
- User
- UserSettings
- OTP
- RefreshToken
- UserSession
- UserLoginAttempt
- Client
- ClientNote
- ClientDocument
- ClientTimeline
- DiscoveryCall
- LeadForm
- LeadFormSubmission
- Package
- Proposal
- Session
- SessionMaterial
- OnboardingTask
- OnboardingTaskTemplate

### Notes

- Configurations implemented using EF Core IEntityTypeConfiguration.
- RowVersion configured for optimistic concurrency.
- Multi-tenant entities include TenantId.
- Initial schema generated from STM.Domain entities.

---

Then every future migration gets a new section:

## Example: Add UserSessions Indexes

Date: 2027-XX-XX

### Purpose

Improve lookup performance for user sessions.

### Changes

- Added index on UserId
- Added index on IsActive
