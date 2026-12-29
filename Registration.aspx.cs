using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Input;

namespace Webform2
{
    public partial class Registration : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (TextBox2.Text != TextBox3.Text)
            {
                Label6.ForeColor = System.Drawing.Color.Red;
                Label6.Text = "Password do not match.";
                return;
            }
            if (string.IsNullOrWhiteSpace(RadioButtonList1.SelectedValue))
            {
                Label6.ForeColor = System.Drawing.Color.Red;
                Label6.Text = "Please select a user type.";
                return;
            }
            string connectionString = ConfigurationManager.ConnectionStrings["webapp"].ConnectionString;
            const string query = "INSERT INTO dbo.users(username, password, Email,Type)" + "VALUES(@Username," + "@Password,@Email,@Type)";
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Username", TextBox1.Text);
                    command.Parameters.AddWithValue("@Password", TextBox2.Text);
                    command.Parameters.AddWithValue("@Email", TextBox4.Text);
                    command.Parameters.AddWithValue("@Type", RadioButtonList1.SelectedValue);
                    connection.Open();
                    command.ExecuteNonQuery();

                }
                ClearForm();
                Label6.ForeColor = System.Drawing.Color.Green;
                Label6.Text = "Registration successful.";
                //GridView1,DataBind();
            }
            catch (SqlException)
            {
                Label6.ForeColor= System.Drawing.Color.Red;
                Label6.Text = "Registration could not be saved.";
            }


            
        } 


        private void ClearForm()
        {
            TextBox1.Text = string.Empty;
            TextBox2.Text = string.Empty;   
            TextBox3.Text = string.Empty;
            TextBox4.Text = string.Empty;
            RadioButtonList1 = new RadioButtonList();

        }

    
    }
}