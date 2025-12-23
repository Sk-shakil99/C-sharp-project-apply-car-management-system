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

namespace car_management_system
{
    public partial class Cars 
    {
        public Cars()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection sqlcon = new SqlConnection("Data Source=(localdb)\\car;Initial Catalog=master;User ID=sa;Password=123;Encrypt=False");
            sqlcon.Open();
            SqlCommand sqlcom = new SqlCommand("Select * from Car;", sqlcon);
            SqlDataAdapter sda = new SqlDataAdapter(sqlcom);   
            DataSet ds = new DataSet();
            sda.Fill(ds);
            this.dgvCar.DataSource = ds.Tables[0];
        }
    }
}
