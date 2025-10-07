using Azure;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using MVC_ADONET_Practice.Models;

namespace MVC_ADONET_Practice.Services
{
    public class StudentService:IStudentRepository
    {
        string connString = "server=ENCDAPHYDLT0375, database=ProductsDb,integrated security=true, Trusted_Connection=true,TrustServerCertificate=true";
        public void AddStudent(string name, int id, int age)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = "insert into Students values(@id, @name, @age)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("id", id);
                    cmd.Parameters.AddWithValue("name", name);
                    cmd.Parameters.AddWithValue("age", age);
                    int rows = cmd.ExecuteNonQuery();
                    if (rows != 1)
                    {
                        Console.WriteLine("Failed to insert a new record");
                    }
                    else
                    {
                        Console.WriteLine("Inserted sucessfully!");
                    }

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void DeleteStudent(int id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = "delete from Students where Id=@id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("id", id);
                 
                    int rows = cmd.ExecuteNonQuery();
                    if (rows != 1)
                    {
                        Console.WriteLine("Failed to delete a record");
                    }
                    else
                    {
                        Console.WriteLine("Deleted sucessfully!");
                    }

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public Student GetStudentById(int id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = "select * from Students where Id=@id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("id", id);
                    SqlDataReader reader = cmd.ExecuteReader();
                    Student target = new Student();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            target.Id = id;
                            target.Age = Convert.ToInt32(reader["Age"]);
                            target.Name = reader["Name"].ToString();
                        }
                    }
                    else
                    {
                        Console.WriteLine("reading failed, invalid id!");
                    }
                    return target;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


    }
}
