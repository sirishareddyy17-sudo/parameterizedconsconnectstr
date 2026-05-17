using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace parameterizedconsconnectstr
{
    class Databaseconnection
    {
        string connectionstring;
        SqlConnection connection;
        public Databaseconnection(string connstring)
        {
            connectionstring = connstring;
            connection = new SqlConnection(connstring);
        }
        public void openconnection()
        {
            try
            {
                connection.Open();
                Console.WriteLine("connection opened successfully");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }
        public void closeconnection()
        {
            if (connection.State == System.Data.ConnectionState.Open)
            {
                connection.Close();
                Console.WriteLine("connection closed successfully");
            }
        }
        
        


    }
    internal class Program
    {
        static void Main(string[] args)
        {
            string connstring = "Data Source=ANSHUCHOTU\\SQLEXPRESS;Initial Catalog=LoginDB;Integrated Security=True;";
            Databaseconnection db = new Databaseconnection(connstring);
            db.openconnection();
            db.closeconnection();
        }
    }
}
