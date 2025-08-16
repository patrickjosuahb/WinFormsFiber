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
using CRUDPatrick.Pages.OtherForms;

namespace CRUDPatrick.Pages
{
    public partial class address_layout : UserControl
    {
        public address_layout()
        {
            InitializeComponent();
        }

        private async void address_form_Load(object sender, EventArgs e)
        {
            dgv_address.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv_address.MultiSelect = false;
            dgv_address.ReadOnly = true;
            dgv_address.AutoGenerateColumns = true;

            var data = await ApiHelper.FetchDataAsDataTableAsync(API_ENDPOINT.Address);
            dgv_address.DataSource = data;
        }

        private void dgv_address_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgv_address.Rows[e.RowIndex];

                string id = row.Cells["addressId"].Value?.ToString();
                string barangay = row.Cells["barangay"].Value?.ToString();
                string city = row.Cells["city"].Value?.ToString();
                string country = row.Cells["country"].Value?.ToString();

                // Create the other form and pass the data
                view_address_form editForm = new view_address_form(id, barangay, city, country);

                editForm.DataUpdated += async (s, args) =>
                {
                    var data = await ApiHelper.FetchDataAsDataTableAsync(API_ENDPOINT.Address);
                    dgv_address.DataSource = data;
                };

                editForm.ShowDialog();
            }
        }
    }
}
