using System.Data;
using System.Data.SqlClient;

namespace Emp_WebApplication.Models
{
    public class EmpDB
    {
        SqlConnection con = new SqlConnection(@"server=RICHU\SQLEXPRESS;database=empDB;integrated security=true;");
        public string InsertDB(EmpCls clsobj)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("sp_InsertEmp", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@nam", clsobj.Name);
                cmd.Parameters.AddWithValue("@adr", clsobj.Address);
                cmd.Parameters.AddWithValue("@sal", clsobj.Salary);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                return "Inserted Successfully";
            }
            catch (Exception ex)
            {
                if (con.State==ConnectionState.Open)
                {
                    con.Close();
                }
                return ex.Message.ToString();
            }

        }
        public int LoginDB(EmpCls clsobj)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("sp_LoginEmp", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", clsobj.Id);
                cmd.Parameters.AddWithValue("@na", clsobj.Name);
                con.Open();
                int i = (int)cmd.ExecuteScalar();
                con.Close();
                return i;
            }
            catch (Exception)
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                throw;
            }
        }
        public EmpCls ProfileDB(int id)
        {
            var getdata = new EmpCls();
            try
            {
                SqlCommand cmd = new SqlCommand("sp_ProfileEmp", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    getdata = new EmpCls
                    {
                        Id = (int)dr["Emp_ID"],
                        Name = dr["Emp_Name"].ToString(),
                        Address = (string)dr["Emp_Address"],
                        Salary = dr["Emp_Salary"].ToString()
                    };
                }
                return getdata;
            }
            catch (Exception)
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                throw;
            }
        }
        public string UpdateDB(EmpCls clsobj)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("sp_UpdateEmp", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", clsobj.Id);
                cmd.Parameters.AddWithValue("@na", clsobj.Name);
                cmd.Parameters.AddWithValue("@ad", clsobj.Address);
                cmd.Parameters.AddWithValue("@sa", clsobj.Salary);
                con.Open();
                int i = cmd.ExecuteNonQuery();
                con.Close();
                return "Updated Successfully";
            }
            catch(Exception e)
            {
                if(con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                return e.Message;
            }
        }
        public List<EmpCls> SelectDB()
        {
            var list = new List<EmpCls>();
            try
            {
                SqlCommand cmd = new SqlCommand("sp_SelectAllEmp", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                SqlDataReader sdr = cmd.ExecuteReader();
                while (sdr.Read())
                {
                    var obj = new EmpCls
                    {
                        Id = Convert.ToInt32(sdr["Emp_Id"]),
                        Name = sdr["Emp_Name"].ToString(),
                        Address = sdr["Emp_Address"].ToString(),
                        Salary = sdr["Emp_Salary"].ToString()
                    };
                    list.Add(obj);
                }
                con.Close();
                return list;
            }
            catch (Exception)
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                throw;
            }
        }
    }
}
