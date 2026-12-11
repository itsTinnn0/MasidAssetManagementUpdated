MASID ASSET MANAGEMENT SYSTEM (C# Windows Forms + SQL Server)  -  VERSION 2
==========================================================================

HOW TO RUN IN VISUAL STUDIO
---------------------------
1. Open SQL Server Management Studio (SSMS) and run:   Database\MasidAssetDB.sql
   - On a NEW computer it creates the database, tables and sample assets.
   - On your EXISTING v1 database it upgrades the tables safely. Your assets are kept.
   (The program will refuse to start and tell you to do this if you forget.)

2. Open 'MasidAssetManagement.sln' in Visual Studio 2022 or newer.

3. Check 'MasidAssetManagement\DatabaseHelper.cs' (ConnectionString) if your SQL Server
   instance is not 'localhost\SQLEXPRESS' (e.g. 'localhost' or '(localdb)\MSSQLLocalDB').

4. Press F5. NuGet restores Microsoft.Data.SqlClient automatically.

FIRST LOGIN
-----------
   Sign in as:  Admin
   Username:    juan
   Password:    1234
   The program makes you choose a NEW password (and a security question) immediately.
   If you upgraded from v1, the old plain-text passwords are converted to hashes
   automatically and every old account becomes an Admin that must set a new password.

ACCOUNTS
--------
 * Login screen: choose "Admin" or "Staff", then sign in.
   If the account type does not match, the program tells you which one to pick.
 * Sign Up (login screen): anyone can create a Staff account.
   Creating an ADMIN account also needs the Admin Access Code.
   Default code: MASID-ADMIN-2026   <-- an admin is reminded to change it at first login
   (User Accounts > Admin Access Code).
 * Forgot password (login screen): username -> security question -> new password.
 * Reset Password (bottom of the left menu): any signed-in user changes their own password.

WHO CAN DO WHAT
---------------
 Admin : everything, plus Approvals, Disposal and User Accounts
         (reset other people's passwords, activate/deactivate, change role, change Admin code).
 Staff : Dashboard, Asset Registry & Intake, Procurement & Delivery, Custody, Transfers,
         Loss & Borrowed, Clearance.
 (To change this, edit ArrangeSidebar() in MainForm.cs and the Session.RequireAdmin() checks.)

SECURITY / FIXES IN THIS VERSION
--------------------------------
 - Passwords and security answers are stored as salted PBKDF2-SHA256 hashes (no plain text).
 - 5 wrong passwords locks that account for 5 minutes. Login never says which part was wrong.
 - Password rules: 8-64 characters, at least one letter and one number, no username inside.
 - Fixed logout: the old hidden login window no longer keeps the program running in the background.
 - Status changes are now atomic ("only if still Pending/Approved/..."), so two users clicking at
   the same time can no longer overwrite each other. A message explains when that happens.
 - Asset codes are generated inside a transaction (no duplicate codes).
 - Input checks: name/category/holder length and characters, cost > 0 with max 2 decimals,
   no '-' or duplicate holder names, transfer to the same person blocked.
 - Clearance now also counts LOST assets, and warns about similar-looking names.
 - Confirmation boxes for approve/reject, issue, return, transfer, lend, lost and disposal.
 - Database now rejects invalid statuses and negative costs on its own (CHECK constraints).
 - Errors that used to crash the program are now caught and shown as a message.
 - Dashboard search box (asset code, name, category, status or person) with safe filtering.

KNOWN LIMITS (be aware)
-----------------------
 - The Admin Access Code attempt limiter is in memory only (restarting the program resets it).
 - Deactivating a user or changing a role takes effect at that user's NEXT sign-in.
 - The connection string uses Windows Authentication; anyone with direct SQL Server access can
   still edit the database outside this program.
 - The new dialogs (Sign Up, Forgot Password, Password, User Accounts) are built in code, so
   Visual Studio's designer shows them blank. Edit them in their .cs files.
