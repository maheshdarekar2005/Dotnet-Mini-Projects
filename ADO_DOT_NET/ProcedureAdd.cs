using System.Data;
using Microsoft.Extensions.Configuration;
using MySqlConnector;

internal class ProcedureAdd
{
    private string _connectionString;
    public ProcedureAdd(IConfiguration iconfiguration)
    {
        _connectionString = iconfiguration.GetConnectionString("Default");
    }
    public MySqlConnection getconnection()
    {
        MySqlConnection sqlconn = new MySqlConnection();
        sqlconn.ConnectionString = _connectionString;
        return sqlconn;
    }

    public int AddData(product e)
    {
        MySqlConnection? sqlconn = null;
        MySqlCommand sqlcmd;
        int record = 0;
        try
        { //p_id, p_name, p_price, p_qty
            sqlconn = getconnection();
            sqlcmd = new MySqlCommand("storedata", sqlconn);
            sqlcmd.CommandType = CommandType.StoredProcedure;
            sqlcmd.Parameters.Add("p_id", MySqlDbType.Int32).Value = e.Id;
            sqlcmd.Parameters.Add("p_name", MySqlDbType.VarChar).Value = e.name;
            sqlcmd.Parameters.Add("p_price", MySqlDbType.Float).Value = e.price;
            sqlcmd.Parameters.Add("p_qty", MySqlDbType.Float).Value = e.qty;
            sqlconn.Open();
            record = sqlcmd.ExecuteNonQuery();
        }
        catch (MySqlException se)
        { Console.WriteLine(se.Message); }
        finally
        {
            sqlconn.Close();
        }
        return record;

    }
    public int Del(int id)
        {
            MySqlConnection? sqlconn = null;
            MySqlCommand sqlcmd;
            int no = 0;

            using (sqlconn = getconnection())
            {
                try
                {
                    sqlconn.Open();
                    sqlcmd = new MySqlCommand("delete from product where id=@p_id", sqlconn);
                    sqlcmd.Parameters.AddWithValue("@p_id", id);
                    no = sqlcmd.ExecuteNonQuery();
                }
                catch (MySqlException se)
                { Console.WriteLine(se.Message); }
             }
                
          
            return no;
        }

}
