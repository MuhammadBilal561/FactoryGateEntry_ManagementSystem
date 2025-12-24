using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FactorMangment.Entryrecord;
using FactorMangment.Person;
using FactorMangment.Vehicle;

namespace FactorMangment
{
    public partial class EntryForm : Form
    {
        List<EntryModel> entryList = new List<EntryModel>();
        private readonly EntryService _entryService = new EntryService();
        private readonly PersonService _personService = new PersonService();
        private readonly VehicleService _vehicleService = new VehicleService();

        private int selectedEntryId = -1;
        public EntryForm()
        {
            InitializeComponent();
            LoadPersons();
            LoadVehicles();
            LoadEntries();
        }
        private void LoadPersons()
        {
            DataTable dt = _personService.GetAllPersons();
            comboPerson.DisplayMember = "Name";
            comboPerson.ValueMember = "PersonId";
            comboPerson.DataSource = dt;
        }
        private void LoadVehicles()
        {
            DataTable dt = _vehicleService.GetAllVehicles();
            comboVehicle.DisplayMember = "VehicleNumber";
            comboVehicle.ValueMember = "VehicleId";
            comboVehicle.DataSource = dt;
        }

        // Load all entries into DataGridView
        private void LoadEntries()
        {
            dataGridView1.DataSource = _entryService.GetAllEntries();
        }

        private void addbutton_Click(object sender, EventArgs e)
        {
            try
            {
                EntryModel entry = new EntryModel
                {
                    PersonId = comboPerson.SelectedValue != null ? Convert.ToInt32(comboPerson.SelectedValue) : (int?)null,
                    VehicleId = comboVehicle.SelectedValue != null ? Convert.ToInt32(comboVehicle.SelectedValue) : (int?)null,
                    EntryType = GetEntryType()
                };

                _entryService.AddEntry(entry);
                MessageBox.Show("Entry added successfully!");
                LoadEntries();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private string GetEntryType()
        {
            if (comboPerson.SelectedValue != null && comboVehicle.SelectedValue != null)
                return "Both";
            if (comboPerson.SelectedValue != null)
                return "Person";
            if (comboVehicle.SelectedValue != null)
                return "Vehicle";
            return "Unknown";
        }

        private void exitbutton_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a record.");
                return;
            }

            // Get selected row
            DataGridViewRow row = dataGridView1.SelectedRows[0];

            int entryId = Convert.ToInt32(row.Cells["EntryId"].Value);

            // Create model to update
            EntryModel entry = new EntryModel
            {
                EntryId = entryId,
                ExitTime = DateTime.Now
            };

            // Call update function
            bool success = _entryService.MarkExit(entry);

            if (success)
            {
                MessageBox.Show("Exit marked successfully!");
                LoadEntries();
            }
            else
            {
                MessageBox.Show("Failed to update exit time.");
            }
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            comboPerson.SelectedIndex = -1;
            comboVehicle.SelectedIndex = -1;
            selectedEntryId = -1;
        }

        private void clearbutton_Click(object sender, EventArgs e)
        {
            comboPerson.SelectedIndex = -1;

            // Reset vehicle dropdown
            comboVehicle.SelectedIndex = -1;

            //// Reset entry type if you have one
            //if (cmbEntryType != null)
            //    cmbEntryType.SelectedIndex = -1;

            //// Clear textboxes if you use any
            //txtRemarks?.Clear();

            // Reset selected entry ID
            selectedEntryId = -1;

            // Clear DataGridView selection
            dataGridView1.ClearSelection();

            MessageBox.Show("Form cleared.");
        }
    }
}
