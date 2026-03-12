<h3>Transaction Ingestion Console Application</h3>
This project focuses on .NET Application that ingests transaction data from a mocked API snapshot from the last 24 hours of transactions. The application includes inserts, updates, audit tracking, revocation, and finalization of transactions. Also an idempotent processing to ensure no duplicacy or incorrect updates take place.

Project Structure

program.cs -> TransactionService -> MockTransactionApi (to read the mock JSON) -> AppDbContext (to compare JSON object with the db values for insert, update, revoke) -> Transaction and Audit

Workflow of the project

Get transactions
        |
Compare with the Database
        |
Insert / Update / Revoke
        |
Save Audit logs

Tech Stack:
.NET |
Entity Framework Core |
SQLite Database |
xUnit |
Mock JSON API feed

Features
1. Transaction Insert
Application fetches a JSON snap representing transactions and processes them
2. Insert and Update
If the transaction does not exist then insert
If the transaction exists then compare and update if needed
3. Audit Transactions
All changes are recorded in a separate TransactionAudit table
4. Revocation Detection
Any transaction previously stored but missing from the new snapshot is marked as "REVOKED" 
5. Transaction Finalization
Transactions older than 24 hours are marked as "FINALIZED"
Finalized records cannot be changed
6. Idempotent Processing
repeated runs do not create duplicates
updates occur when changes take place

Steps to Run the Application
<br>
clone the project <br>
dotnet restore //dependencies <br>
dotnet build //build the project <br>
dotnet run //run the application <br>

Running Tests:
dotnet test 

Mock Data is read from: mock-transactions.json

Refinements:
1. Idempotency
2. Field Level Audit Track
3. Detecting Revocation
4. Card Data Privacy Protection
4. Finalization Logic
5. Automated Testing xUnit
