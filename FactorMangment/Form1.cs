using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FactorMangment
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void personbutton_Click(object sender, EventArgs e)
        {
            PersonForm personForm = new PersonForm();
            personForm.Show(); // Opens in a new window
        }

        private void vehiclebutton_Click(object sender, EventArgs e)
        {
            VehicleForm vehicleForm = new VehicleForm();
            vehicleForm.Show();
        }

        private void entrybutton_Click(object sender, EventArgs e)
        {
            EntryForm entryForm = new EntryForm();
            entryForm.Show();
        }
    }
}
