# Student Attendance System

## 1. Problem and purpose
Teachers at AUCA may record attendance on paper. Paper sheets can be lost, damaged, or counted incorrectly. This project provides a small web application where a teacher can register students, record Present or Absent attendance for a selected date, and view reliable reports.

## 2. Objectives
- Provide secure teacher login and logout.
- Add, edit, delete, and search student records.
- Record attendance by class and date.
- Prevent duplicate attendance for one student on one date.
- Show present and absent totals for each student.

## 3. Technology and design
The system uses ASP.NET Core MVC on .NET 10, C# models and controllers, Razor views, Bootstrap, MySQL/MariaDB, and the MySqlConnector package. Cookie authentication protects the application. Passwords are stored as SHA-256 hexadecimal hashes. Repository classes contain parameterized SQL commands.

## 4. Database design
- **Teachers**: Id (primary key), Username (unique), PasswordHash.
- **Students**: StudentId (primary key), FullName, ClassName.
- **Attendance**: Id (primary key), StudentId (foreign key to Students), AttDate, Status. A unique constraint on StudentId and AttDate prevents duplicates. The foreign key uses ON DELETE CASCADE.

The database and tables are created automatically when the application starts. Sample students and the admin account are added when they do not already exist. Default login: admin / 1234.

## 5. Main features
The dashboard shows the project introduction and counts of students and classes. The Students page supports search and full CRUD operations with validation. The Take Attendance page loads students for a class and date. Existing attendance is displayed with a warning and saved using an upsert, so the record is updated rather than duplicated. Reports show either totals per student or records for one date, with an optional class filter. TempData displays success messages after operations.

## 6. Validation and error handling
Student ID is required, limited to 20 characters, and accepts only letters, numbers, and dashes. Names and classes are required and have length limits. Duplicate IDs are rejected before insert. Login rejects incorrect credentials. Delete requires browser confirmation. Database values are always parameters rather than string-concatenated user input.

## 7. Testing checklist
1. Start MySQL in XAMPP and run the application.
2. Log in with admin / 1234; test an incorrect password.
3. Confirm the dashboard counts and navigation.
4. Add a valid student, then search for the student.
5. Try an empty field, an invalid ID such as `STU/1`, and a duplicate ID.
6. Edit the student and confirm the ID is locked.
7. Delete the student and accept the confirmation.
8. Load a class and date, mark Present/Absent, and save.
9. Save the same class and date again with changed statuses; confirm no duplicate rows.
10. Check summary and date reports, including the class filter.
11. Open phpMyAdmin and inspect attendance_web_db, Students, and Attendance. Confirm the unique key and persisted data.

## 8. Conclusion
The application replaces paper attendance with a simple persistent MVC system. It meets the required login, CRUD, attendance, duplicate prevention, reporting, validation, and usability requirements.
