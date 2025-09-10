# AgentDemo Database Setup

## Prerequisites
- PostgreSQL server running locally
- Database user with permissions to create databases

## Database Migration Setup

### 1. Initial Migration Created ?
The `InitialCreate` migration has been generated and includes:
- IncentivePeriods table with all required fields
- Primary key with identity (auto-increment)
- Proper PostgreSQL data types (bigint, timestamptz, etc.)
- Default values for LastModifiedDate and IsDeleted
- Index on IsDeleted for soft delete queries

### 2. Connection String Configuration
Update the connection string in `appsettings.json` or `appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=AgentDemo;Username=your_username;Password=your_password;Port=5432"
  }
}
```

### 3. Apply Migration
Once PostgreSQL is configured and accessible, run:

```bash
dotnet ef database update --project AgentDemo.Api
```

This will:
- Create the AgentDemo database if it doesn't exist
- Create the IncentivePeriods table
- Apply all constraints and indexes

### 4. Verify Setup
After migration, the database will have:
- `IncentivePeriods` table with the schema matching the entity model
- All endpoints ready to use via `/api/incentiveperiod`

## Entity Framework Commands Reference

```bash
# Add new migration
dotnet ef migrations add MigrationName --project AgentDemo.Api

# Update database
dotnet ef database update --project AgentDemo.Api

# Remove last migration
dotnet ef migrations remove --project AgentDemo.Api

# Generate SQL script
dotnet ef migrations script --project AgentDemo.Api
```