using System.Data;
using Microsoft.Extensions.Configuration;
using MySqlConnector;

namespace CAmysql
{
    public class Productlayer
    {
        private string? _connectionString;
        public Productlayer(IConfiguration iconfiguration)
        {
            _connectionString = iconfiguration.GetConnectionString("Default");
        }
        public void Products()
        {
            using (MySqlConnection con = new MySqlConnection(_connectionString))
            {
                // Pass the connection to the command object, so the command object knows on which
                // connection to execute the command
                MySqlCommand cmd = new MySqlCommand("Select * from Product", con);
                // Open the connection. Otherwise you get a runtime error. An open connection is
                // required to execute the command            
                con.Open();
                Console.WriteLine("connected");
                MySqlDataReader rdr = cmd.ExecuteReader(); //returns object of sqldatareder
                if (rdr.HasRows)
                {
                    while (rdr.Read())
                    {
                        Console.WriteLine("{0} {1} {2} {3}", rdr["Id"], rdr["Name"], rdr["Price"], rdr["Qty"]);
                    }
                }
            }
        }
        public void product_insert()
        {
            using (MySqlConnection connection = new MySqlConnection(_connectionString))
            {
                try
                {
                    MySqlCommand cmd = new MySqlCommand(
                        "insert into Product (Name, Price, Qty) values ('Lenevo L69', 1150000, 269)",
                        connection);

                    connection.Open();

                    int rowsAffected = cmd.ExecuteNonQuery();
                    Console.WriteLine("Inserted Rows = " + rowsAffected);

                    cmd.CommandText = "update Product set Price = 15000 where Id = 2";

                    rowsAffected = cmd.ExecuteNonQuery();
                    Console.WriteLine("Updated Rows = " + rowsAffected);

                    cmd.CommandText = "delete from Product where Id = 1002";

                    rowsAffected = cmd.ExecuteNonQuery();
                    Console.WriteLine("Deleted Rows = " + rowsAffected);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }

        public int Product_cnt
        {
            get
            {
                int TotalRows = 0;
                using (MySqlConnection connection = new MySqlConnection(_connectionString))
                {

                    try
                    {
                        MySqlCommand cmd = new MySqlCommand("Select Count(Id) from product", connection);
                        connection.Open();
                        //As the T-SQL statement that we want to execute return a single value, 
                        //use ExecuteScalar() method of the command object.
                        //Since the return type of ExecuteScalar() is object, we are type casting to int datatype
                        TotalRows = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                    catch (Exception ex)
                    {
                        // Handle Exceptions, if any
                        Console.WriteLine(ex.Message);
                    }
                }
                return TotalRows;
            }
        }
        public void displayproduct(string pname)//"T"
        {
            using (MySqlConnection connection = new MySqlConnection(_connectionString))
            {
                try
                {  //"v'; Delete from Product;Select * from Product where Name like 'v"

                    //Build the query dynamically, by concatenating the text, that the user has 
                    //typed into the ProductNameTextBox. This is a bad way of constructing
                    //queries. This line of code will open doors for sql injection attack
                    // Select* from Product where Name like 'T%';
                    MySqlCommand cmd = new MySqlCommand("Select * from product where Name like @name", connection);  // variable in query causes sql injection

                    // MySqlCommand cmd = new MySqlCommand("spGetProductsByName",connection);
                    // cmd.CommandType = CommandType.StoredProcedure;
                    // cmd.Parameters.AddWithValue("@p_ProductName", pname + "%");


                    cmd.Parameters.AddWithValue("@name", pname + "%");


                    connection.Open();
                    MySqlDataReader rd = cmd.ExecuteReader();

                    while (rd.Read())
                        Console.WriteLine("{0} {1} {2}", rd["Id"], rd["Name"], rd["Price"]);
                }

                catch (Exception ex)
                {
                    Console.Write(ex.Message);
                }
            }

        }
    }
}
