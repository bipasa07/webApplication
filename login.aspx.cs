using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services.Description;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Webform2
{
    public partial class login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string username = TextBox1.Text;
            string password = TextBox2.Text;
            string connectionString = ConfigurationManager.ConnectionStrings["webapp"].ConnectionString;
            const string query = "SELECT Type FROM dbo.users WHERE username = @username AND password=@password";
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@username", username);
                command.Parameters.AddWithValue("@password", password);
                connection.Open();
                object userType = command.ExecuteScalar();
                if (userType != null)
                {
                    Session["username"] = username;
                    Session["userType"] = userType.ToString();
                    Label4.ForeColor = System.Drawing.Color.Green;
                    Label4.Text = "Login successful.welcome," + username + "!";
                    if (userType.ToString() == "admin") 
                    {
                        Response.Redirect("Adminpanel.aspx");
                    }

                    else
                    {
                        Response.Redirect("Home.aspx");

                    }

                }

                else
                {
                    Label4.ForeColor = System.Drawing.Color.Red;
                    Label4.Text = "invalid username or password.";
                } 
            }
        }
    }
}