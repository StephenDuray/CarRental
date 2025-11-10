using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalsSystem.Database
{
    public class dbConnection
    {
        private static readonly Lazy<dbConnection> instance = new Lazy<dbConnection>(() => new dbConnection());
        private MySqlConnection connection;

        private dbConnection()
        {
            string connectionString = "server=localhost;database=CarDB;user=root;password=;";
            connection = new MySqlConnection(connectionString);
        }

        public static dbConnection Instance => instance.Value;

        public MySqlConnection Connection
        {
            get
            {
                if (connection.State == ConnectionState.Closed)
                {
                    connection.Open();
                }
                return connection;
            }
        }

        public static bool AuthenticateUser(string username, string password)
        {
            string query = "SELECT COUNT(*) FROM user WHERE username = @username AND password = @password";
            using (MySqlCommand cmd = new MySqlCommand(query, Instance.Connection))
            {
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public int AddCustomer(string name, DateTime dob, string gender, string address, string licenseNo)
        {
            // IMPORTANT: Ensure 'customers' table in MySQL has 'licenseNo' as VARCHAR and 'id' as AUTO_INCREMENT.
            string addCustomerQuery = "INSERT INTO customer (name, dob, gender, address, licenseNo) " +
                                      "VALUES (@name, @dob, @gender, @address, @licenseNo); " +
                                      "SELECT LAST_INSERT_ID();"; // Get the ID of the newly inserted row

            using (MySqlCommand cmd = new MySqlCommand(addCustomerQuery, Connection)) // Use 'Connection' or Instance.Connection
            {
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@dob", dob);
                cmd.Parameters.AddWithValue("@gender", gender);
                cmd.Parameters.AddWithValue("@address", address);
                cmd.Parameters.AddWithValue("@licenseNo", licenseNo); // Pass the string licenseNo

                try
                {
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        return Convert.ToInt32(result); // Return the newly generated customer ID
                    }
                    return -1; // Indicate failure (or throw specific exception)
                }
                catch (MySqlException mex)
                {
                    // Handle specific database errors, e.g., duplicate license number if that's unique
                    // if (mex.Number == 1062) { throw new Exception("A customer with this license number already exists.", mex); }
                    throw new Exception("Database error while adding customer: " + mex.Message, mex);
                }
            }
        }

        public static bool AddVehicle(string brand, string model, string carType, string status, string color, double dailyRate, int currentMileage)
        {
            string addVehicle = "INSERT INTO vehicle (brand, model, carType, status, color, dailyRate, currentMileage) " +
                                "VALUES (@brand, @model, @carType, @status, @color, @dailyRate, @currentMileage)";

            using (MySqlCommand cmd = new MySqlCommand(addVehicle, Instance.Connection))
            {
                cmd.Parameters.Add("@brand", MySqlDbType.VarChar).Value = brand ?? (object)DBNull.Value;
                cmd.Parameters.Add("@model", MySqlDbType.VarChar).Value = model ?? (object)DBNull.Value;
                cmd.Parameters.Add("@carType", MySqlDbType.VarChar).Value = carType ?? (object)DBNull.Value;
                cmd.Parameters.Add("@status", MySqlDbType.VarChar).Value = status ?? (object)DBNull.Value;
                cmd.Parameters.Add("@color", MySqlDbType.VarChar).Value = color ?? (object)DBNull.Value;
                cmd.Parameters.Add("@dailyRate", MySqlDbType.Double).Value = dailyRate;
                cmd.Parameters.Add("@currentMileage", MySqlDbType.Int32).Value = currentMileage;

                try
                {
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch (MySqlException mex)
                {
                    throw new Exception("Database error: " + mex.Message, mex);
                }
            }
        }
        public static bool AddContact(string contactNo, string email, int? customerId)
        {
            string addContact = "INSERT INTO contact (contactNo, email, customerId) " +
                                "VALUES (@contactNo, @email, @customerId)";
            using (MySqlCommand cmd = new MySqlCommand(addContact, Instance.Connection))
            {
                cmd.Parameters.AddWithValue("@contactNo", string.IsNullOrEmpty(contactNo) ? (object)DBNull.Value : contactNo);
                cmd.Parameters.AddWithValue("@email", string.IsNullOrEmpty(email) ? (object)DBNull.Value : email);
                cmd.Parameters.AddWithValue("@customerId", customerId.HasValue ? (object)customerId.Value : DBNull.Value);
                try
                {
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch (MySqlException mex)
                {
                    throw new Exception("Database error: " + mex.Message, mex);
                }
            }
        }
    }
}
