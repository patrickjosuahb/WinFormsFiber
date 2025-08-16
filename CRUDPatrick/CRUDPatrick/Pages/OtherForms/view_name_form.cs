using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CRUDPatrick.Helpers;
using CRUDPatrick.Data;
using CRUDPatrick.Models;

namespace CRUDPatrick.Pages.OtherForms
{
    public partial class view_name_form : Form
    {

        public event EventHandler DataUpdated; // Event to notify parent

        public view_name_form(string id, string firstName, string middlename ,string lastName)
        {
            InitializeComponent();

            txt_nameId.Text = id;
            txt_firstname.Text = firstName;
            txt_middlename.Text = middlename;
            txt_lastname.Text = lastName;
        }

        private void btn_edit_Click(object sender, EventArgs e)
        {
            txt_firstname.Enabled = true;
            txt_middlename.Enabled = true;
            txt_lastname.Enabled = true;
            btn_submit.Visible = true;
            btn_delete.Visible = true;
            btn_edit.Visible = false;
        }

        private async void btn_submit_Click(object sender, EventArgs e)
        {
            var data = DataHelper.GetTextBoxData(panel_input);

            if (data == null)
            {
                return;
            }

            //Set the data to the Name model
            var nameModel = new NameModel
            {
                firstname = data.ContainsKey("firstname") ? data["firstname"] : "",
                middlename = data.ContainsKey("middlename") ? data["middlename"] : "",
                lastname = data.ContainsKey("lastname") ? data["lastname"] : ""
            };

            string id = txt_nameId.Text;
            string endpoint = API_ENDPOINT.Names + "/" + id;
            await ApiHelper.UpdateDataAsync(nameModel, endpoint);
            DataHelper.ClearTextBoxes(panel_input);
            // Trigger event to notify parent form
            DataUpdated?.Invoke(this, EventArgs.Empty);

            this.Close();
        }

        private async void btn_delete_Click(object sender, EventArgs e)
        {
            string id = txt_nameId.Text;
            string endpoint = API_ENDPOINT.Names + "/" + id;

            // Optional confirmation dialog
            var confirm = MessageBox.Show("Are you sure you want to delete this record?",
                                           "Confirm Delete",
                                           MessageBoxButtons.YesNo,
                                           MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                await ApiHelper.DeleteDataAsync(endpoint);
                // Trigger event to notify parent form
                DataUpdated?.Invoke(this, EventArgs.Empty);

                this.Close();
            }
        }
    }
}
