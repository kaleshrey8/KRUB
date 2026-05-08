# KRUB Banking Application – Backend (DB First Approach)

## Overview
This project is a .NET Core Web API built using a Database First approach with SQL Server. The goal is to create a scalable banking backend starting with customer creation, validation, and data integrity, which will later expand into accounts, transactions, and full banking workflows.

## Tech Stack
- .NET 9 (ASP.NET Core Web API)
- Entity Framework Core (DB First)
- SQL Server (SSMS)
- Swagger (API Testing)

## Step 1: Database Setup
Created a database in SQL Server Management Studio.

Database Name: BankingDB  
Server Name: MIBLR-LP0197\SQLEXPRESS  

This database stores all application data.

## Step 2: Customers Table Creation
Executed the following SQL script:

CREATE TABLE Customers (
    Id INT PRIMARY KEY IDENTITY(1,1),

    FirstName VARCHAR(50) NOT NULL,
    MiddleName VARCHAR(50),
    LastName VARCHAR(50) NOT NULL,

    Email VARCHAR(100) NOT NULL,
    Phone VARCHAR(15) NOT NULL,

    DOB DATE NOT NULL,

    AddressLine1 VARCHAR(100),
    AddressLine2 VARCHAR(100),
    City VARCHAR(50),
    State VARCHAR(50),
    Country VARCHAR(50),
    PostalCode VARCHAR(10),

    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);

Explanation:
- Id is an auto-increment primary key.
- Personal details are mandatory except middle name.
- Address fields are optional.
- CreatedAt automatically stores the timestamp when a record is inserted.

## Step 2.1: Enforcing Uniqueness
To prevent duplicate customers, a composite unique constraint was added:

ALTER TABLE Customers
ADD CONSTRAINT UQ_Customers_FullIdentity 
UNIQUE (FirstName, LastName, DOB, Phone, Email);

Explanation:
This ensures that the same customer cannot be inserted twice based on identity fields.

Identity fields:
- FirstName
- LastName
- DOB
- Phone
- Email

Address fields are excluded as they are not part of identity.

## Step 3: Connection String Configuration
Added the connection string in appsettings.json:

{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=BankingDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}

Explanation:
- Connects the application to SQL Server.
- Uses Windows Authentication.
- TrustServerCertificate=True avoids SSL issues in development.

## Step 4: Database Scaffolding
Used Entity Framework Core to generate models from the database.

Command:

Scaffold-DbContext "Server=.;Database=BankingDB;Trusted_Connection=True;TrustServerCertificate=True;" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models

## Issues Encountered and Resolutions

Issue 1: Scaffold-DbContext Not Recognized  
Error: Scaffold-DbContext is not recognized  

Root Cause:
- EF Core tools were not installed.

Resolution:
Installed required packages:

Install-Package Microsoft.EntityFrameworkCore.SqlServer -Version 9.0.0  
Install-Package Microsoft.EntityFrameworkCore.Tools -Version 9.0.0  
Install-Package Microsoft.EntityFrameworkCore.Design -Version 9.0.0  

Issue 2: Version Conflict  
Error: EF Core 10.x not compatible with .NET 9  

Root Cause:
- Latest package version incompatible with project.

Resolution:
- Installed version 9.0.0 explicitly.

Issue 3: Database Connection Failure  
Error: Cannot open database "BankingDB" / Login failed  

Root Cause:
- Incorrect server name.

Resolution:
Executed:

SELECT @@SERVERNAME;

Updated connection string with:
MIBLR-LP0197\SQLEXPRESS

## Step 5: Successful Scaffolding
Re-ran the scaffold command with correct server:

Scaffold-DbContext "Server=MIBLR-LP0197\SQLEXPRESS;Database=BankingDB;Trusted_Connection=True;TrustServerCertificate=True;" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models

Generated files:

Models/
    Customer.cs
    BankingDBContext.cs

Explanation:
- Customer.cs maps to Customers table.
- BankingDBContext.cs handles database operations.

## Step 6: Configure DbContext
Added in Program.cs:

builder.Services.AddDbContext<BankingDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

Explanation:
- Registers DbContext with dependency injection.
- Allows controllers to access the database.
- Ensures centralized DB configuration.

## Step 7: DTO Implementation
Created a DTO to control API input.

Location:
DTOs/CustomerDto.cs

Purpose:
- Prevents exposing database structure.
- Excludes fields like Id and CreatedAt.
- Defines what the client can send.

## Step 8: API Controller Setup
Created an API Controller manually instead of using scaffolding.

Reason:
- Avoids package conflicts.
- Provides better control over logic.
- Keeps implementation clean and understandable.

## Step 9: Create Customer API

[HttpPost]
public async Task<IActionResult> CreateCustomer(CustomerDto dto)
{
    var existing = await _context.Customers.AnyAsync(c =>
        c.FirstName == dto.FirstName &&
        c.LastName == dto.LastName &&
        c.Dob == dto.DOB &&
        c.Phone == dto.Phone &&
        c.Email == dto.Email
    );

    if (existing)
    {
        return BadRequest("Customer already exists.");
    }

    var customer = new Customer
    {
        FirstName = dto.FirstName,
        MiddleName = dto.MiddleName,
        LastName = dto.LastName,
        Email = dto.Email,
        Phone = dto.Phone,
        Dob = dto.DOB,

        AddressLine1 = dto.AddressLine1,
        AddressLine2 = dto.AddressLine2,
        City = dto.City,
        State = dto.State,
        Country = dto.Country,
        PostalCode = dto.PostalCode
    };

    _context.Customers.Add(customer);
    await _context.SaveChangesAsync();

    return Ok(customer);
}

## Key Concepts Implemented

Duplicate Prevention:
- Application-level check using AnyAsync
- Database-level enforcement using UNIQUE constraint

Identity vs Attributes:
Identity fields:
- FirstName
- LastName
- DOB
- Phone
- Email

Non-identity fields:
- Address fields

Identity fields determine uniqueness. Address fields are stored but not used for duplicate checks.

Audit Field:
- CreatedAt is automatically generated by the database.
- Ensures accurate record creation tracking.
- Not exposed to user input.

DTO Usage:
- DTO controls input from client.
- Model represents database structure.
- Separation ensures flexibility and security.

## Final Outcome
- Customer creation API implemented
- Duplicate entries prevented
- Address fields handled correctly
- Timestamp automatically managed
- Clean separation of concerns achieved

Next:
Updated GET API to show only top 5 in the list on swagger
        // GET: api/Customers
        [HttpGet]
        public async Task<IActionResult> GetCustomers()
        {
            var customers = await _context.Customers
                .OrderByDescending(c => c.CreatedAt)
                .Take(5) //to show only top 5 on the list
                .ToListAsync();

            return Ok(customers);
        }


        ANGULAR STARTING

        npx -p @angular/cli ng new banking-ui - IN bash terminal of visual studio

        cd banking-ui

        ng serve - to run angular

        ng generate service services/customer - Create API Service in Angular
