using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Console;


namespace Home3_StoredPro
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string constr = ConfigurationManager.ConnectionStrings["ShopDB"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(constr))
            {
                conn.Open();
                string cust_add = "dbo.stp_AddCategory77";

                SqlCommand cmd = new SqlCommand(cust_add, conn); cmd.CommandType = System.Data.CommandType.StoredProcedure;

                SqlCommandBuilder.DeriveParameters(cmd);

                cmd.Parameters[0].Value = DBNull.Value;

            

                cmd.Parameters[1].Value = "ball";
                cmd.Parameters[2].Value = "sport";
                cmd.Parameters[3].Value = new DateTime();
                cmd.ExecuteNonQuery();
                int new_id = (int)cmd.Parameters[0].Value;
                Console.WriteLine(new_id);


            }


        }
    }
}
