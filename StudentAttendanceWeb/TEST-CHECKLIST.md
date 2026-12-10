# Test checklist

1. Start Apache and MySQL/MariaDB in XAMPP.
2. Run the application. Confirm `attendance_web_db` and its three tables are created.
3. Login with `admin` / `1234`.
4. Try an incorrect password and confirm an error appears.
5. Add a valid student.
6. Try an empty field and an invalid ID such as `STU/1`.
7. Try the same Student ID twice and confirm the duplicate is rejected.
8. Search by student ID and name.
9. Edit a student and confirm the ID cannot be changed.
10. Delete a student and test the confirmation dialog.
11. Open Take Attendance, select a class and date, and load students.
12. Save Present and Absent values.
13. Save the same class and date again with changed values. Confirm the warning appears and no duplicate row is created.
14. Open Reports and test student totals, date records, and class filtering.
15. Inspect `attendance_web_db` in phpMyAdmin and confirm data persists.
