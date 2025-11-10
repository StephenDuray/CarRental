using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace CarRentalsSystem.WindowsForm
{
    public partial class frmMainDashboard : Form
    {
        public frmMainDashboard()
        {
            InitializeComponent();
            dataGridView1.Hide();
        }

        private void frmMainDashboard_Load(object sender, EventArgs e)
        {

        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            // Determine mode from the current label (robust to extra spaces/casing)
            var text = (label1?.Text ?? string.Empty).Trim();
            FormMode mode = FormMode.Customer;
            if (text.IndexOf("Vehicle", StringComparison.OrdinalIgnoreCase) >= 0)
                mode = FormMode.Vehicle;
            else if (text.IndexOf("Customer", StringComparison.OrdinalIgnoreCase) >= 0)
                mode = FormMode.Customer;

            using (var dlg = new frmAdd(mode))
            {
                dlg.ShowDialog();
            }
        }

       
        private void DashboardButton_Click(object sender, EventArgs e)
        {
            var view = Factory.CreateView("Car Rental Dashboard");
            view.module(this);


            TotalCarsCard.Show();
            TotalCustomersCard.Show();
            ActiveRentalsCard.Show();
            AvailableCarsCard.Show();
            dataGridView1.Show();

        }

        private void CustomerButton_Click(object sender, EventArgs e)
        {
            TotalCarsCard.Hide();
            TotalCustomersCard.Hide();
            ActiveRentalsCard.Hide();
            AvailableCarsCard.Hide();
            dataGridView1.Hide();

            var view = Factory.CreateView("Customer");
            view.module(this);
        }

        private void VehicleButton_Click(object sender, EventArgs e)
        {
            var view = Factory.CreateView("Vehicle");
            view.module(this);

           
            TotalCarsCard.Show();
            TotalCustomersCard.Hide();
            ActiveRentalsCard.Show();
            AvailableCarsCard.Show();
            dataGridView1.Hide();

        }

      

        private void label1_Click(object sender, EventArgs e)
        {

        }

       

        
    }
}
