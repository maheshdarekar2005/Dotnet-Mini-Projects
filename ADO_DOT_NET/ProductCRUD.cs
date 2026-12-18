using Microsoft.Extensions.Configuration;
using MySqlConnector;

class ProductCrud
{
    private String? connectionString;
    public ProductCrud(IConfiguration iconfiguration)
    {
        connectionString = iconfiguration.GetConnectionString("Default");
    }
    internal List<product> GetProducts
    {
        get
        {
            List<product>? products = new List<product>();
            using(MySqlConnection con = new MySqlConnection(connectionString))
            {
                MySqlCommand cmd = new MySqlCommand();
                cmd.CommandText = "Select * from product";
                cmd.Connection = con;
                con.Open();
                Console.WriteLine("Connected");
                MySqlDataReader rdr = cmd.ExecuteReader(); // return object of sqldatareader

                if (rdr.HasRows)
                {
                    while (rdr.Read())
                    {
                        product prod = new product();
                        prod.Id = Convert.ToInt32(rdr["Id"]);
                        prod.name = rdr["name"].ToString();
                        prod.price = Convert.ToDecimal(rdr["price"]);
                        prod.qty = Convert.ToInt32(rdr["qty"]);
                        products.Add(prod);
                    }
                }
            }
            return products;
        }
    }
}