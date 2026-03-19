using System;
using System.Data.SqlClient;
using System.Data;

namespace DeletionWithSPExample
{
    class Program
    {
        static void Main()
        {
            //accept values from keyboard
            Console.Write("Enter Existing EmpID: ");
            int empId = Convert.ToInt32(Console.ReadLine());

         
            //create objects
            SqlConnection cn = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            SqlParameter p1 = new SqlParameter();

            //calling properties
            cn.ConnectionString = "data source=DESKTOP-13B42NJ; integrated security=yes; initial catalog=company";
            cmd.CommandText = "DeleteEmployee";//This is stored procedure name
            cmd.Connection = cn;
            cmd.CommandType = CommandType.StoredProcedure;//we need to tell this is stored procedure.other wise if you are not  mentioned this one,it will throw runtime error.
            p1.ParameterName = "@EmpID";
            p1.Value = empId;
            cmd.Parameters.Add(p1);

            //calling methods
            cn.Open();
            int n = cmd.ExecuteNonQuery();
            cn.Close();

            Console.WriteLine(n + " rows deleted");
            Console.ReadKey();
        }
    }
    /*output:
    ==========
    Enter Existing EmpID: 200
1 rows deleted
    */
}


