Student Management System – UPDATE & DELETE

Project Overview

This project is a Student Management System developed using C# Windows Forms and SQL Server. It allows users to manage student records through database operations.

1. UPDATE Operation

The UPDATE operation is used to modify existing student information in the SQL Server database.

SQL Query:

UPDATE Students
SET fullname = @fullname,
    Age = @Age,
    Mobile = @Mobile
WHERE stid = @stid;

How it works:

1. The user enters the Student ID.
2. The user enters the updated Name, Age, and Mobile number.
3. The program opens the SQL connection.
4. SqlCommand executes the UPDATE query.
5. The database updates the selected student's information.
6. DataGridView refreshes to display the updated records.

Important: The WHERE condition identifies the student using their ID.

2. DELETE Operation

The DELETE operation is used to remove a student record from the database.

SQL Query:

DELETE FROM Students
WHERE stid = @stid;

How it works:

1. The user enters the Student ID.
2. The program asks for confirmation before deleting.
3. If the user selects YES, SqlCommand executes the DELETE query.
4. The selected student record is removed from the database.
5. DataGridView refreshes to display the remaining students.

Important: The WHERE condition ensures that only the selected student's record is deleted.

Technologies Used

- C#
- Windows Forms
- SQL Server
- ADO.NET
- SqlConnection
- SqlCommand
- SqlDataAdapter
- DataGridView

Conclusion

The UPDATE and DELETE operations help users manage student records efficiently. UPDATE modifies existing information, while DELETE removes selected records from the database.