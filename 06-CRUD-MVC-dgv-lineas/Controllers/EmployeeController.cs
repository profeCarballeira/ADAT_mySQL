using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Text;
using _06_CRUD_MVC_dgv_lineas.Models;
using MySql.Data.MySqlClient;

namespace _06_CRUD_MVC_dgv_lineas.Controllers
{
    internal class EmployeeController
    {
        private readonly string cadConexion = "server=localhost; port=3307; user=profe;password=abc123.;database=w3schools;";

        public List<Employee> GetAll() { 
            var empleados = new List<Employee>();

            using (MySqlConnection conn = new MySqlConnection(cadConexion)) { 
                conn.Open();
                string query = "SELECT EmployeeID, FirstName, LastName, BirthDate FROM employees";
                using (MySqlCommand cmd = new MySqlCommand(query,conn)){
                    using (MySqlDataReader dr = cmd.ExecuteReader()) { 
                        while (dr.Read()){
                            empleados.Add(new Employee {
                                EmployeeID = Convert.ToInt32(dr["EmployeeID"]),
                                FirstName = dr["FirstName"].ToString(),
                                LastName = dr["LastName"].ToString(),
                                BirthDate = Convert.ToDateTime(dr["BirthDate"])
                            });                            
                        }
                    }
                }             
             }
            return empleados;
        }

        public Employee GetById(int id) {
            using (MySqlConnection conn = new MySqlConnection(cadConexion))
            {
                conn.Open();
                string sql = "SELECT EmployeeID, FirstName, LastName, BirthDate FROM employees WHERE EmployeeID = @id";

                using (var cmd = new MySqlCommand(sql, conn)) {
                    cmd.Parameters.AddWithValue("@id", id);

                    using (var dr = cmd.ExecuteReader()) {
                        if (dr.Read())
                        {
                            return new Employee
                            {
                                EmployeeID = Convert.ToInt32(dr["EmployeeID"]),
                                FirstName = dr["FirstName"].ToString(),
                                LastName = dr["LastName"].ToString(),
                                BirthDate = Convert.ToDateTime(dr["BirthDate"])
                            };
                        }
                        else return (null);
                    }                    
                }
            }
        
        
        }
        public bool Delete(int id) {
            using (MySqlConnection conn = new MySqlConnection(cadConexion)) { 
                conn.Open ();
                string delete = "DELETE FROM employees WHERE EmployeeID=@ID";
                using (MySqlCommand cmd = new MySqlCommand(delete, conn)) {
                    cmd.Parameters.AddWithValue("@ID", id);
                    return cmd.ExecuteNonQuery() >0;
                }            
            }
        
        }

        public bool Insertar(Employee emp){

            using (MySqlConnection conn = new MySqlConnection(cadConexion)) {
                conn.Open();
                string insert = @"INSERT INTO employees (FirstName, LastName, BirthDate)
                                  VALUES (@FirstName, @LastName, @BirthDate)";
                using (MySqlCommand cmd = new MySqlCommand(insert, conn)) {
                    cmd.Parameters.AddWithValue("@FirstName", emp.FirstName);
                    cmd.Parameters.AddWithValue("@LastName", emp.LastName);
                    cmd.Parameters.AddWithValue("@BirthDate", emp.BirthDate);

                    return cmd.ExecuteNonQuery() >0;
                }           
            }          
        }

        public bool Update(Employee emp) {
            using (MySqlConnection conn = new MySqlConnection(cadConexion)) {
                conn.Open();
                string update = @"UPDATE employees
                                   SET FirstName = @FirstName,
                                       LastName = @LastName,
                                       BirthDate = @BirthDate
                                   WHERE EmployeeID = @EmployeeID";
                using (MySqlCommand cmd = new MySqlCommand(update, conn)) {
                    cmd.Parameters.AddWithValue("@FirstName", emp.FirstName);
                    cmd.Parameters.AddWithValue("@LastName", emp.LastName);
                    cmd.Parameters.AddWithValue("@BirthDate", emp.BirthDate);
                    cmd.Parameters.AddWithValue("@EmployeeID", emp.EmployeeID);

                    return cmd.ExecuteNonQuery() > 0;                }
            }
        
        }
    }
}
