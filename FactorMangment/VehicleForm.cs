using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FactorMangment.Person;
using FactorMangment.Vehicle;


namespace FactorMangment
{
    public partial class VehicleForm : Form
    {
        private readonly VehicleService _vehicleService = new VehicleService();
        private int selectedVehicleId = -1; // To track the selected vehicle for update

        public VehicleForm()
        {
           
            InitializeComponent();
            LoadVehicles();

        }
        private void LoadVehicles()
        {
            dataGridView1.DataSource = _vehicleService.GetAllVehicles();
        }

        private void addbutton_Click(object sender, EventArgs e)
        {
            VehicleModel v = new VehicleModel
            {
                VehicleNumber = Vnumber.Text,
                VehicleType = Vtype.Text,
                OwnerName = Vowner.Text,
            
            };
            _vehicleService.AddVehicle(v);
            LoadVehicles();
        }

        private void deletebutton_Click(object sender, EventArgs e)
        {
            //if (selectedVehicleId != -1)
            //{
            //    _vehicleService.DeleteVehicle(selectedVehicleId);
            //    MessageBox.Show("Vehicle deleted successfully!");
            //    ClearInputs();
            //    LoadVehicles();
            //}

            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a vehicle to delete.");
                return;
            }

            int vehicleId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["VehicleId"].Value);

            DialogResult result = MessageBox.Show("Are you sure you want to delete this vehicle?",
                                                  "Confirm Delete",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                bool success = _vehicleService.DeleteVehicle(vehicleId);

                if (success)
                {
                    MessageBox.Show("Vehicle deleted successfully!");
                    LoadVehicles();   // Refresh the grid
                }
                else
                {
                    MessageBox.Show("Failed to delete vehicle.");
                }
            }
        }

        private void updatebutton_Click(object sender, EventArgs e)
        {
            //if (selectedVehicleId != -1)
            //{
            //    VehicleModel v = new VehicleModel
            //    {
            //        VehicleId = selectedVehicleId,
            //        VehicleNumber = Vnumber.Text,
            //        VehicleType = Vtype.Text,
            //        OwnerName = Vowner.Text
            //    };

            //    _vehicleService.UpdateVehicle(v);
            //    MessageBox.Show("Vehicle updated successfully!");
            //    ClearInputs();
            //    LoadVehicles();
            //}


            if (selectedVehicleId == -1)
            {
                MessageBox.Show("Please select a vehicle from the list to update.");
                return;
            }

            if (string.IsNullOrWhiteSpace(Vnumber.Text))
            {
                MessageBox.Show("Vehicle number cannot be empty.");
                return;
            }

            if (string.IsNullOrWhiteSpace(Vtype.Text))
            {
                MessageBox.Show("Vehicle type cannot be empty.");
                return;
            }

            VehicleModel v = new VehicleModel
            {
                VehicleId = selectedVehicleId,
                VehicleNumber = Vnumber.Text.Trim(),
                VehicleType = Vtype.Text.Trim(),
                OwnerName = Vowner.Text.Trim()
            };

            bool success = _vehicleService.UpdateVehicle(v);

            if (success)
            {
                MessageBox.Show("Vehicle updated successfully!");

                LoadVehicles();   // Refresh grid
                ClearInputs();    // Clear textboxes
            }
            else
            {
                MessageBox.Show("Update failed!");
            }

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                selectedVehicleId = Convert.ToInt32(row.Cells["VehicleId"].Value);
                Vnumber.Text = row.Cells["VehicleNumber"].Value.ToString();
                Vtype.Text = row.Cells["VehicleType"].Value.ToString();
                Vowner.Text = row.Cells["OwnerName"].Value.ToString();
            }
        }
        private void ClearInputs()
        {
            Vnumber.Clear();
            Vtype.Clear();
            Vowner.Clear();
            selectedVehicleId = -1;
        }

        private void VehicleForm_Load(object sender, EventArgs e)
        {

        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                selectedVehicleId = Convert.ToInt32(row.Cells["VehicleId"].Value);

                Vnumber.Text = row.Cells["VehicleNumber"].Value.ToString();
                Vtype.Text = row.Cells["VehicleType"].Value.ToString();
                Vowner.Text = row.Cells["OwnerName"].Value.ToString();
            }
        }

    }
}
