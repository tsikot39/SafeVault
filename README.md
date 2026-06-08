# SafeVault Secure Web Application Project

## Project Overview

SafeVault is a secure web application project created for the Microsoft Copilot secure coding assignment. The project demonstrates input validation, SQL injection prevention, authentication, authorization, vulnerability debugging, and security testing.

## Features Implemented

- Input validation for usernames and email addresses
- Output encoding to reduce cross-site scripting risks
- Parameterized SQL queries to prevent SQL injection
- Password hashing using BCrypt
- User authentication with hashed password verification
- Role-based access control for admin-only features
- NUnit tests for SQL injection, XSS, authentication, and authorization scenarios

## Vulnerabilities Identified

The main vulnerabilities identified were unsafe SQL query construction, weak handling of user input, possible cross-site scripting through unsanitized output, and missing access control checks for restricted features.

## Fixes Applied

Unsafe SQL string concatenation was replaced with parameterized statements. User input is validated before being processed, and output is HTML encoded to help prevent script execution. Passwords are securely hashed using BCrypt instead of being stored as plain text. Role-based authorization was added so that only users with the correct role can access restricted areas such as the admin dashboard.

## How Copilot Assisted

Microsoft Copilot assisted by suggesting secure coding patterns, parameterized query examples, password hashing methods, role-based authorization logic, and unit tests that simulate common attacks such as SQL injection and XSS.

## How to Run the Project

Restore dependencies:

```bash
dotnet restore
```

Build the project:

```bash
dotnet build
```

Run the tests:

```bash
dotnet test Tests/SafeVault.Tests.csproj
```

## Suggested Submission Summary

The SafeVault project focused on securing a web application by addressing common vulnerabilities such as SQL injection, cross-site scripting, weak input validation, and unauthorized access. I implemented input validation and sanitization to ensure that usernames, emails, and form inputs are checked before being processed. I also used parameterized SQL queries to prevent attackers from manipulating database commands through malicious input.

For authentication, I added secure login functionality using password hashing so that user passwords are not stored in plain text. I also implemented role-based access control so that only users with the correct role, such as admin, can access restricted features like the admin dashboard. This helps protect sensitive data and limits access based on user permissions.

I also debugged and resolved security issues in the codebase by replacing unsafe SQL string concatenation with parameterized statements and encoding user-generated content to reduce XSS risks. I created and executed tests that simulated SQL injection attempts, XSS attacks, invalid login attempts, and unauthorized access by regular users. Microsoft Copilot assisted by suggesting secure coding patterns, helping generate test cases, and providing examples for improving authentication, authorization, and vulnerability protection.
