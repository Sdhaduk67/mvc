using mvc.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace mvc.dbcontext
{
    public class studentdb
    {
        public void ADDSTUDENT(student S)
        {
            SqlConnection con = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\23SOECE11013_Shreya Dhaduk_\\BD\\mvc\\mvc\\App_Data\\student.mdf\";Integrated Security=True");
            SqlCommand cmd = new SqlCommand("INSERT INTO student values(@sname,@scity)", con);

            cmd.Parameters.AddWithValue("@sname", S.studentname);
            cmd.Parameters.AddWithValue("@scity", S.studentcity);

            con.Open();

            cmd.ExecuteNonQuery();

            con.Close();
        }
    }
}