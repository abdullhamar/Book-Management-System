using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace Book_management_project
{
  
    public partial class ADD_CAT : Form
    {
        SqlConnection con = new SqlConnection();
        SqlCommand cmd =new SqlCommand();
        public ADD_CAT()
        {
            InitializeComponent();
        }

        private void bunifuThinButton22_Click(object sender, EventArgs e)
        {
            if (TXT_CAT.Text != "")
            {
                con.ConnectionString = (@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\بلتوث\Book management project\Book management project\DBBOOK.mdf;Integrated Security=True");
                con.Open();
                cmd.Connection = con;
                cmd.CommandText = "INSERT INTO TBCAT (CAT) VALUES (@CAT)";
                cmd.Parameters.AddWithValue("@CAT", TXT_CAT.Text);
                cmd.ExecuteNonQuery();
                cmd.Clone();
                Form FormAdd = new FRM_DIADD();
                FormAdd.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("قم بادخال الصنف اولاً");
            }
            
        }

        private void bunifuImageButton1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
