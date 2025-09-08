using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace StudentDataAccessLayer
{
    public class StudentDTO
    {
        public StudentDTO(int id, string name, int age, int grade)
        {
            Id = id;
            Name = name;
            Age = age;
            Grade = grade;
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public int Grade { get; set; }
    }

    public class StudentData
    {
        private static readonly string _connectionString = "server =. ;Database = StudentsDB ;user Id = sa; Password = SA123456 ; Encrypt = false ; TrustServerCertificate = True ; Connection Timeout = 30 ;";

        public static List<StudentDTO> GetAllStudents()
        {
            var studentsList = new List<StudentDTO>();

            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("SP_GetAllStudents", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                conn.Open();

                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    studentsList.Add(new StudentDTO(
                        reader.GetInt32(reader.GetOrdinal("Id")),
                        reader.GetString(reader.GetOrdinal("Name")),
                        reader.GetInt32(reader.GetOrdinal("Age")),
                        reader.GetInt32(reader.GetOrdinal("Grade"))
                    ));
                }
            }
            catch (SqlException ex)
            {
                
                Console.Error.WriteLine($"Database error in GetAllStudents: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Unexpected error in GetAllStudents: {ex.Message}");
            }

            return studentsList;
        }

        public static List<StudentDTO> GetPassedStudents()
        {
            var studentsList = new List<StudentDTO>();

            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("SP_GetPassedStudents", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                conn.Open();

                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    studentsList.Add(new StudentDTO(
                        reader.GetInt32(reader.GetOrdinal("Id")),
                        reader.GetString(reader.GetOrdinal("Name")),
                        reader.GetInt32(reader.GetOrdinal("Age")),
                        reader.GetInt32(reader.GetOrdinal("Grade"))
                    ));
                }
            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine($"Database error in GetPassedStudents: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Unexpected error in GetPassedStudents: {ex.Message}");
            }

            return studentsList;
        }

        public static double GetAverageGrade()
        {
            double averageGrade = 0;

            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("SP_GetAverageGrade", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                conn.Open();

                object result = cmd.ExecuteScalar();
                if (result != DBNull.Value && result != null)
                {
                    averageGrade = Convert.ToDouble(result);
                }
            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine($"Database error in GetAverageGrade: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Unexpected error in GetAverageGrade: {ex.Message}");
            }

            return averageGrade;
        }

        public static StudentDTO GetStudentById(int studentId)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("SP_GetStudentById", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                command.Parameters.AddWithValue("@StudentId", studentId);

                connection.Open();

                using var reader = command.ExecuteReader();
                if (reader.Read())
                {
                    return new StudentDTO(
                        reader.GetInt32(reader.GetOrdinal("Id")),
                        reader.GetString(reader.GetOrdinal("Name")),
                        reader.GetInt32(reader.GetOrdinal("Age")),
                        reader.GetInt32(reader.GetOrdinal("Grade"))
                    );
                }
            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine($"Database error in GetStudentById: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Unexpected error in GetStudentById: {ex.Message}");
            }

            return null;
        }

        public static int AddStudent(StudentDTO studentDTO)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("SP_AddStudent", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@Name", studentDTO.Name);
                command.Parameters.AddWithValue("@Age", studentDTO.Age);
                command.Parameters.AddWithValue("@Grade", studentDTO.Grade);

                var outputIdParam = new SqlParameter("@NewStudentId", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                command.Parameters.Add(outputIdParam);

                connection.Open();
                command.ExecuteNonQuery();

                return (int)outputIdParam.Value;
            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine($"Database error in AddStudent: {ex.Message}");
                return -1;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Unexpected error in AddStudent: {ex.Message}");
                return -1;
            }
        }

        public static bool UpdateStudent(StudentDTO studentDTO)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("SP_UpdateStudent", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@StudentId", studentDTO.Id);
                command.Parameters.AddWithValue("@Name", studentDTO.Name);
                command.Parameters.AddWithValue("@Age", studentDTO.Age);
                command.Parameters.AddWithValue("@Grade", studentDTO.Grade);

                connection.Open();
                int rows = command.ExecuteNonQuery();
                return rows > 0;
            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine($"Database error in UpdateStudent: {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Unexpected error in UpdateStudent: {ex.Message}");
                return false;
            }
        }

        public static bool DeleteStudent(int studentId)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("SP_DeleteStudent", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                command.Parameters.AddWithValue("@StudentId", studentId);

                connection.Open();

                int rowsAffected = command.ExecuteNonQuery(); 
                return rowsAffected == 1;
            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine($"Database error in DeleteStudent: {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Unexpected error in DeleteStudent: {ex.Message}");
                return false;
            }
        }
    }
}
