using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using FactorMangment.Person;

namespace FactorMangment
{
    public partial class PersonForm : Form
    {
        private readonly PersonService _service = new PersonService();
        public PersonForm()
        {
           
            InitializeComponent();
            LoadPersons();
        }
        private void LoadPersons()
        {
            dataGridView1.DataSource = _service.GetAllPersons();
        }

        private void addbutton_Click(object sender, EventArgs e)
        {
            PersonModel p = new PersonModel
            {
                Name = namebox.Text,
                CNIC = cnicbox.Text,
                Contact = phonebox.Text,
                PurposeOfVisit = purposebox.Text
            };
            _service.AddPerson(p);
            LoadPersons();
        }

        private void deletebutton_Click(object sender, EventArgs e)
        {
            //if (dataGridView1.CurrentRow != null)
            //{
            //    int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PersonId"].Value);
            //    _service.DeletePerson(id);
            //    LoadPersons();
            //}



            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a person to delete.");
                return;
            }

            int personId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["PersonId"].Value);

            DialogResult result = MessageBox.Show("Are you sure you want to delete this person?",
                                                  "Confirm Delete",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                bool success = _service.DeletePerson(personId);

                if (success)
                {
                    MessageBox.Show("Person deleted successfully!");
                    LoadPersons();  // Refresh the grid
                }
                else
                {
                    MessageBox.Show("Failed to delete person.");
                }
            }

        }
    }
}
