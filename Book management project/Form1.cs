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
using System.IO;

namespace Book_management_project
{
    public partial class Form1 : Form
    {
        // VAR FOR MOVE FORM WITHOUT BORDER
        int mave ;
        int mavx ;
        int mavy;

        // VAR FOR SQLCON
        SqlConnection con = new SqlConnection();
        SqlDataAdapter da = new SqlDataAdapter();
        SqlCommand cmd = new SqlCommand();
        List<string> list = new List<string>();

        public Form1()
        {
            InitializeComponent();
        }

        private void bunifuImageButton1_Click(object sender, EventArgs e)
        {
            this.Close();
            
        }

        private void bunifuImageButton2_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        private void bunifuImageButton5_Click(object sender, EventArgs e)
        {
           
                WindowState = FormWindowState.Maximized;
                bunifuImageButton6.Visible = true;
            
        }

        private void bunifuImageButton6_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Normal;
            bunifuImageButton6.Visible = false;
        }

        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            mave = 1;
            mavx = e.X;
            mavy = e.Y; 
        }

        private void panel1_MouseUp(object sender, MouseEventArgs e)
        {
            mave = 0; 
        }

        private void panel1_MouseMove(object sender, MouseEventArgs e)
        {
            if (mave == 1)
            {
                this.SetDesktopLocation(MousePosition.X - mavx, MousePosition.Y - mavy);
            }
        }

        private void Form1_Activated(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();

            con.ConnectionString=( @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\بلتوث\Book management project\Book management project\DBBOOK.mdf;Integrated Security=True");
            var sql = "SELECT ID,TATLE,AUTHER,PRICE,CAT,date as التاريخ,RATE,COVER  FROM BOOKS";
            da = new SqlDataAdapter(sql,con);
            da.Fill(dt);
            dataGridView1.DataSource = dt;

            dataGridView1.Columns[0].HeaderText = "التسلسل";
            dataGridView1.Columns[1].HeaderText = "عنوان الكتاب";
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void bunifuThinButton21_Click(object sender, EventArgs e)
        {
            Form2 fom_add = new Form2();
            fom_add.btn.ButtonText = "أضافة";
            fom_add.state = 0;
            bunifuTransition1.ShowSync(fom_add);
        }

        private void bunifuThinButton22_Click(object sender, EventArgs e)
        {
            Form2 fom_add = new Form2();
            fom_add.btn.ButtonText = "تعديل";
            fom_add.state = Convert.ToInt16(dataGridView1.CurrentRow.Cells[0].Value);
            bunifuTransition1.ShowSync(fom_add);
            try
            {
                con.ConnectionString = (@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\بلتوث\Book management project\Book management project\DBBOOK.mdf;Integrated Security=True");
                cmd.Connection = con;
                con.Open();
                cmd.CommandText = "SELECT TATLE,AUTHER,PRICE,CAT,DATE,RATE,COVER FROM BOOKS WHERE ID=@ID";
                cmd.Parameters.AddWithValue("@ID",Convert.ToInt16( dataGridView1.CurrentRow.Cells[0].Value));
                var rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    list.Add(Convert.ToString(rd[0]));
                    list.Add(Convert.ToString(rd[1]));
                    list.Add(Convert.ToString(rd[2]));
                    list.Add(Convert.ToString(rd[3]));
                    list.Add(Convert.ToString(rd[4]));
                    list.Add(Convert.ToString(rd[5]));
                    list.Add(Convert.ToString(rd[6]));

                }
                fom_add.TXT_TATLE.Text = list[0];
                fom_add.TXT_AUTHER.Text = list[1];
                fom_add.TXT_PRICE.Text = list[2];
                fom_add.comboBox1.Text = list[3];
                fom_add.VALUE_DATE.Value =Convert.ToDateTime( list[4]);
                fom_add.VALUE_RATE.Value = Convert.ToInt16( list[5]);
               
                Byte[] img = (byte[])cmd.ExecuteScalar();
                MemoryStream ms = new MemoryStream();
                ms.Write(img,0,img.Length);
                fom_add.cover.Image = Image.FromStream(ms);
               

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
            cmd.Parameters.Clear();
        }

        private void bunifuThinButton23_Click(object sender, EventArgs e)
        {
            con.ConnectionString = (@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\بلتوث\Book management project\Book management project\DBBOOK.mdf;Integrated Security=True");
            cmd.Connection = con;
            con.Open();
            cmd.CommandText = "DELETE  FROM BOOKS WHERE ID=@ID";
            cmd.Parameters.AddWithValue("@ID", dataGridView1.CurrentRow.Cells[0].Value);
            cmd.ExecuteNonQuery();
            con.Close();
            FRM_DIDELETE FORMDELETE = new FRM_DIDELETE();
            FORMDELETE.Show();
            cmd.Parameters.Clear();
        }

        private void bunifuThinButton24_Click(object sender, EventArgs e)
        {
            FRM_DETTIELS fom_DETTIL = new FRM_DETTIELS();
            bunifuTransition1.ShowSync(fom_DETTIL);
            fom_DETTIL.TXT_TATLE.Text =Convert.ToString( dataGridView1.CurrentRow.Cells[1].Value);
            fom_DETTIL.TXT_AUTHER.Text = Convert.ToString(dataGridView1.CurrentRow.Cells[2].Value);
            fom_DETTIL.TXT_PRICE.Text = Convert.ToString(dataGridView1.CurrentRow.Cells[3].Value);
            fom_DETTIL.TXT_CAT.Text = Convert.ToString(dataGridView1.CurrentRow.Cells[4].Value);
            fom_DETTIL.VALUE_DATE.Value = Convert.ToDateTime(dataGridView1.CurrentRow.Cells[5].Value);
            fom_DETTIL.VALUE_RATE.Value = Convert.ToInt16(dataGridView1.CurrentRow.Cells[6].Value);
            /*
            FRM_DETTIELS fom_DETTIL = new FRM_DETTIELS();
            bunifuTransition1.ShowSync(fom_DETTIL);
            try
            {
                con.ConnectionString = (@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\بلتوث\Book management project\Book management project\DBBOOK.mdf;Integrated Security=True");
                cmd.Connection = con;
                con.Open();
                cmd.CommandText = "SELECT TATLE,AUTHER,PRICE,CAT,DATE,RATE FROM BOOKS WHERE ID=@ID";
                cmd.Parameters.AddWithValue("@ID", Convert.ToInt16(dataGridView1.CurrentRow.Cells[0].Value));
                var rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    list.Add(Convert.ToString(rd[0]));
                    list.Add(Convert.ToString(rd[1]));
                    list.Add(Convert.ToString(rd[2]));
                    list.Add(Convert.ToString(rd[3]));
                    list.Add(Convert.ToString(rd[4]));
                    list.Add(Convert.ToString(rd[5]));
                }
                fom_DETTIL.TXT_TATLE.Text = list[0];
                fom_DETTIL.TXT_AUTHER.Text = list[1];
                fom_DETTIL.TXT_PRICE.Text = list[2];
                fom_DETTIL.TXT_CAT.Text = list[3];
                fom_DETTIL.VALUE_DATE.Value = Convert.ToDateTime(list[4]);
                fom_DETTIL.VALUE_RATE.Value = Convert.ToInt16(list[5]);
                con.Close();

                con.Open();
                cmd.CommandText = "SELECT COVER FROM BOOKS WHERE ID=@IDIMG";
                cmd.Parameters.AddWithValue("@IDIMG", dataGridView1.CurrentRow.Cells[0].Value);
                Byte[] img = (byte[])cmd.ExecuteScalar();
                MemoryStream ms = new MemoryStream();
                ms.Write(img, 0, img.Length);
                fom_DETTIL.cover.Image = Image.FromStream(ms);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
            cmd.Parameters.Clear();
            */
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
