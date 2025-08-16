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
    public partial class view_address_form : Form
    {
        public event EventHandler DataUpdated; // Event to notify parent

        public view_address_form(string id, string barangay, string city, string country)
        {
            InitializeComponent();

            txt_addressId.Text = id;
            txt_barangay.Text = barangay;
            txt_city.Text = city;
            txt_country.Text = country;
        }

        private void btn_edit_Click(object sender, EventArgs e)
        {
            txt_barangay.Enabled = true;
            txt_city.Enabled = true;
            txt_country.Enabled = true;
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

            //Set the data to the Address model
            var addressModel = new AddressModel
            {
                barangay = data.ContainsKey("barangay") ? data["barangay"] : "",
                city = data.ContainsKey("city") ? data["city"] : "",
                country = data.ContainsKey("country") ? data["country"] : ""
            };

            string id = txt_addressId.Text;
            string endpoint = API_ENDPOINT.Address + "/" + id;
            await ApiHelper.UpdateDataAsync(addressModel, endpoint);
            DataHelper.ClearTextBoxes(panel_input);
            // Trigger event to notify parent form
            DataUpdated?.Invoke(this, EventArgs.Empty);
            this.Close();
        }

        private async void btn_delete_Click(object sender, EventArgs e)
        {
            string id = txt_addressId.Text;
            string endpoint = API_ENDPOINT.Address + "/" + id;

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
