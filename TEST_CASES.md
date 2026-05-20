# API and UI Test Cases

This document covers requested test cases for:
- Feature 1: Admin can generate and view financial reports (daily, monthly, yearly)
- Feature 5: Admin can manage vendor details (CRUD)
- Feature 10: Staff can search customers by vehicle number, phone, ID, or name
- Feature 11: Staff can send invoices via email to customers

## API Test Cases

| TC ID | Feature | Test Scenario | Preconditions | Steps | Expected Result |
|---|---|---|---|---|---|
| API-F1-01 | Financial Reports | Generate daily financial report | Admin is authenticated and report endpoint is available | Call report API with `period=daily` and valid date | Response is `200 OK`, includes daily totals and report date |
| API-F1-02 | Financial Reports | Generate monthly financial report | Admin is authenticated | Call report API with `period=monthly` and valid month/year | Response is `200 OK`, includes month summary values |
| API-F1-03 | Financial Reports | Generate yearly financial report | Admin is authenticated | Call report API with `period=yearly` and valid year | Response is `200 OK`, includes yearly summary values |
| API-F1-04 | Financial Reports | Reject invalid report period | Admin is authenticated | Call report API with invalid `period=weekly` | Response is `400 Bad Request` with validation message |
| API-F1-05 | Financial Reports | Block unauthorized report access | No auth token / non-admin token | Call report API | Response is `401/403`; no report data returned |
| API-F5-01 | Vendor CRUD | Create vendor with valid payload | Admin is authenticated | `POST` vendor API with valid name, phone, email, address | Response is `201/200`; created vendor ID and details are returned |
| API-F5-02 | Vendor CRUD | Fail vendor creation with missing required name | Admin is authenticated | `POST` vendor API without vendor name | Response is `400 Bad Request` with field validation error |
| API-F5-03 | Vendor CRUD | Fetch vendor by ID | Admin is authenticated and vendor exists | `GET` vendor API by valid vendor ID | Response is `200 OK` with correct vendor details |
| API-F5-04 | Vendor CRUD | Update existing vendor details | Admin is authenticated and vendor exists | `PUT/PATCH` vendor API with updated values | Response is `200 OK`; subsequent `GET` shows updated values |
| API-F5-05 | Vendor CRUD | Delete vendor | Admin is authenticated and vendor exists | `DELETE` vendor API by ID | Response is `200/204`; later `GET` returns not found |
| API-F10-01 | Customer Search | Search by vehicle number | Staff is authenticated and customer/vehicle exists | Call customer search API with vehicle number query | Response is `200 OK`; matching customer(s) returned |
| API-F10-02 | Customer Search | Search by phone | Staff is authenticated | Call search API with phone query | Response is `200 OK`; exact/partial phone matches returned |
| API-F10-03 | Customer Search | Search by customer ID | Staff is authenticated and ID exists | Call search API with customer ID | Response is `200 OK`; single matching customer returned |
| API-F10-04 | Customer Search | Search by customer name | Staff is authenticated | Call search API with full/partial name | Response is `200 OK`; relevant matches returned |
| API-F10-05 | Customer Search | No result search handling | Staff is authenticated | Call search API with unmatched value | Response is `200 OK` and empty list (or valid no-data message) |
| API-F11-01 | Invoice Email | Send invoice email successfully | Staff is authenticated, invoice exists, customer has valid email | Call send-invoice-email API with invoice ID | Response is `200 OK`; send status marked successful |
| API-F11-02 | Invoice Email | Reject invalid invoice ID | Staff is authenticated | Call send-invoice-email API with non-existing invoice ID | Response is `404 Not Found` |
| API-F11-03 | Invoice Email | Reject when customer email missing/invalid | Staff is authenticated and invoice exists with bad email | Call send-invoice-email API | Response is `400` with descriptive error |
| API-F11-04 | Invoice Email | Unauthorized user cannot send invoice | Missing/invalid auth token | Call send-invoice-email API | Response is `401/403`; email is not sent |

## UI Test Cases

| TC ID | Feature | Test Scenario | Preconditions | Steps | Expected Result |
|---|---|---|---|---|---|
| UI-F1-01 | Financial Reports | Admin opens daily report from UI | Admin user logged in | Navigate to Reports page, select Daily, choose date, click Generate | Daily report data is shown with correct totals |
| UI-F1-02 | Financial Reports | Admin opens monthly report from UI | Admin user logged in | Select Monthly and target month/year, click Generate | Monthly report data loads correctly |
| UI-F1-03 | Financial Reports | Admin opens yearly report from UI | Admin user logged in | Select Yearly and year, click Generate | Yearly report data loads correctly |
| UI-F1-04 | Financial Reports | UI validation for missing date/period | Admin user logged in | Try to generate report without required filter inputs | Validation message shown, request not submitted |
| UI-F1-05 | Financial Reports | Non-admin blocked from reports page | Logged in as staff/non-admin | Open reports route/menu | Access denied message or redirected to authorized page |
| UI-F5-01 | Vendor CRUD | Create vendor from vendor management screen | Admin user logged in | Open Vendor page, click Add Vendor, enter valid fields, save | Success toast/message appears and new vendor row is visible |
| UI-F5-02 | Vendor CRUD | Required-field validation on vendor create | Admin user logged in | Attempt save with missing vendor name | Inline validation shown and save blocked |
| UI-F5-03 | Vendor CRUD | Edit vendor information | Admin user logged in, vendor exists | Click Edit on vendor row, update fields, save | Updated values shown in grid/detail view |
| UI-F5-04 | Vendor CRUD | Delete vendor with confirmation | Admin user logged in, vendor exists | Click Delete, confirm action | Vendor removed from list and success message displayed |
| UI-F5-05 | Vendor CRUD | Vendor list retrieval on page load | Admin user logged in | Navigate to Vendor page | Vendor table loads existing vendor records |
| UI-F10-01 | Customer Search | Search by vehicle number from search UI | Staff user logged in | Enter vehicle number and search | Matching customer appears in results |
| UI-F10-02 | Customer Search | Search by phone from search UI | Staff user logged in | Enter phone and search | Matching customer(s) displayed |
| UI-F10-03 | Customer Search | Search by customer ID from search UI | Staff user logged in | Enter customer ID and search | Exact customer record displayed |
| UI-F10-04 | Customer Search | Search by name from search UI | Staff user logged in | Enter full/partial name and search | Relevant customers listed |
| UI-F10-05 | Customer Search | No results state in UI | Staff user logged in | Search using non-existent keyword | UI displays "No customers found" or equivalent empty state |
| UI-F11-01 | Invoice Email | Send invoice email from invoice details screen | Staff logged in, invoice/customer email exists | Open invoice details, click Send Email | Success confirmation shown and send status updated |
| UI-F11-02 | Invoice Email | Prevent send when email is missing/invalid | Staff logged in, invoice has missing/bad email | Click Send Email | Clear error message shown; send action fails safely |
| UI-F11-03 | Invoice Email | Retry behavior after temporary email failure | Staff logged in, test environment simulates email service failure | Click Send Email, then Retry | Failure message shown initially; retry outcome correctly reflected |
| UI-F11-04 | Invoice Email | Access control for send invoice action | Non-staff or unauthorized user logged in | Open invoice page | Send Email action hidden/disabled or blocked with error |
