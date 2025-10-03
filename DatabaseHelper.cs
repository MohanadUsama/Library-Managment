using System;
using System.Data;
using System.Data.SQLite;
using System.IO;

namespace StudentManagementSystem
{
    public class DatabaseHelper
    {
        private readonly string connectionString;
        private readonly string databasePath;

        public DatabaseHelper()
        {
            // Create database directory
            string appDirectory = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) ?? Environment.CurrentDirectory;
            databasePath = Path.Combine(appDirectory, "StudentDatabase.db");
            connectionString = $"Data Source={databasePath};Version=3;";
            
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            try
            {
                if (!File.Exists(databasePath))
                {
                    SQLiteConnection.CreateFile(databasePath);
                }

                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    
                    string createTableQuery = @"
                        CREATE TABLE IF NOT EXISTS Students (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            FirstName TEXT NOT NULL,
                            LastName TEXT NOT NULL,
                            Email TEXT NOT NULL UNIQUE,
                            Phone TEXT NOT NULL,
                            DateOfBirth TEXT NOT NULL,
                            Course TEXT NOT NULL,
                            CreatedDate TEXT DEFAULT CURRENT_TIMESTAMP
                        )";

                    using (var command = new SQLiteCommand(createTableQuery, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error initializing database: {ex.Message}", ex);
            }
        }

        public void AddStudent(Student student)
        {
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    
                    string insertQuery = @"
                        INSERT INTO Students (FirstName, LastName, Email, Phone, DateOfBirth, Course)
                        VALUES (@FirstName, @LastName, @Email, @Phone, @DateOfBirth, @Course)";

                    using (var command = new SQLiteCommand(insertQuery, connection))
                    {
                        command.Parameters.AddWithValue("@FirstName", student.FirstName);
                        command.Parameters.AddWithValue("@LastName", student.LastName);
                        command.Parameters.AddWithValue("@Email", student.Email);
                        command.Parameters.AddWithValue("@Phone", student.Phone);
                        command.Parameters.AddWithValue("@DateOfBirth", student.DateOfBirth.ToString("yyyy-MM-dd"));
                        command.Parameters.AddWithValue("@Course", student.Course);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (SQLiteException ex) when (ex.ErrorCode == (int)SQLiteErrorCode.Constraint)
            {
                throw new Exception("A student with this email address already exists.");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error adding student: {ex.Message}", ex);
            }
        }

        public DataTable GetAllStudents()
        {
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    
                    string selectQuery = @"
                        SELECT Id, FirstName, LastName, Email, Phone, DateOfBirth, Course
                        FROM Students
                        ORDER BY LastName, FirstName";

                    using (var adapter = new SQLiteDataAdapter(selectQuery, connection))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        return dataTable;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving students: {ex.Message}", ex);
            }
        }

        public Student? GetStudentById(int id)
        {
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    
                    string selectQuery = @"
                        SELECT Id, FirstName, LastName, Email, Phone, DateOfBirth, Course
                        FROM Students
                        WHERE Id = @Id";

                    using (var command = new SQLiteCommand(selectQuery, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);
                        
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new Student
                                {
                                    Id = reader.GetInt32("Id"),
                                    FirstName = reader.GetString("FirstName"),
                                    LastName = reader.GetString("LastName"),
                                    Email = reader.GetString("Email"),
                                    Phone = reader.GetString("Phone"),
                                    DateOfBirth = DateTime.Parse(reader.GetString("DateOfBirth")),
                                    Course = reader.GetString("Course")
                                };
                            }
                        }
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving student: {ex.Message}", ex);
            }
        }

        public void UpdateStudent(Student student)
        {
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    
                    string updateQuery = @"
                        UPDATE Students 
                        SET FirstName = @FirstName, LastName = @LastName, Email = @Email, 
                            Phone = @Phone, DateOfBirth = @DateOfBirth, Course = @Course
                        WHERE Id = @Id";

                    using (var command = new SQLiteCommand(updateQuery, connection))
                    {
                        command.Parameters.AddWithValue("@Id", student.Id);
                        command.Parameters.AddWithValue("@FirstName", student.FirstName);
                        command.Parameters.AddWithValue("@LastName", student.LastName);
                        command.Parameters.AddWithValue("@Email", student.Email);
                        command.Parameters.AddWithValue("@Phone", student.Phone);
                        command.Parameters.AddWithValue("@DateOfBirth", student.DateOfBirth.ToString("yyyy-MM-dd"));
                        command.Parameters.AddWithValue("@Course", student.Course);

                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected == 0)
                        {
                            throw new Exception("Student not found or no changes were made.");
                        }
                    }
                }
            }
            catch (SQLiteException ex) when (ex.ErrorCode == (int)SQLiteErrorCode.Constraint)
            {
                throw new Exception("A student with this email address already exists.");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating student: {ex.Message}", ex);
            }
        }

        public void DeleteStudent(int id)
        {
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    
                    string deleteQuery = "DELETE FROM Students WHERE Id = @Id";

                    using (var command = new SQLiteCommand(deleteQuery, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);
                        
                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected == 0)
                        {
                            throw new Exception("Student not found.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting student: {ex.Message}", ex);
            }
        }

        public DataTable SearchStudents(string searchText)
        {
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    
                    string searchQuery = @"
                        SELECT Id, FirstName, LastName, Email, Phone, DateOfBirth, Course
                        FROM Students
                        WHERE FirstName LIKE @SearchText 
                           OR LastName LIKE @SearchText 
                           OR Email LIKE @SearchText 
                           OR Phone LIKE @SearchText 
                           OR Course LIKE @SearchText
                        ORDER BY LastName, FirstName";

                    using (var adapter = new SQLiteDataAdapter(searchQuery, connection))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@SearchText", $"%{searchText}%");
                        
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        return dataTable;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error searching students: {ex.Message}", ex);
            }
        }

        public int GetStudentCount()
        {
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    
                    string countQuery = "SELECT COUNT(*) FROM Students";

                    using (var command = new SQLiteCommand(countQuery, connection))
                    {
                        return Convert.ToInt32(command.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting student count: {ex.Message}", ex);
            }
        }

        public bool EmailExists(string email, int? excludeId = null)
        {
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    
                    string query = "SELECT COUNT(*) FROM Students WHERE Email = @Email";
                    if (excludeId.HasValue)
                    {
                        query += " AND Id != @ExcludeId";
                    }

                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Email", email);
                        if (excludeId.HasValue)
                        {
                            command.Parameters.AddWithValue("@ExcludeId", excludeId.Value);
                        }

                        return Convert.ToInt32(command.ExecuteScalar()) > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error checking email existence: {ex.Message}", ex);
            }
        }
    }
}

