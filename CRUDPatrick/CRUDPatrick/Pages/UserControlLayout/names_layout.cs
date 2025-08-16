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
    public partial class names_layout : UserControl
    {
        public names_layout()
        {
            InitializeComponent();
        }

        private async void names_form_Load(object sender, EventArgs e)
        {
            dgv_names.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv_names.MultiSelect = false;
            dgv_names.ReadOnly = true;
            dgv_names.AutoGenerateColumns = true;

            var data = await ApiHelper.FetchDataAsDataTableAsync(API_ENDPOINT.Names);
            dgv_names.DataSource = data;
        }

        private void dgv_names_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgv_names.Rows[e.RowIndex];

                string id = row.Cells["nameId"].Value?.ToString();
                string firstName = row.Cells["firstname"].Value?.ToString();
                string middlename = row.Cells["middlename"].Value?.ToString();
                string lastName = row.Cells["lastName"].Value?.ToString();

                // Create the other form and pass the data
                view_name_form editForm = new view_name_form(id, firstName, middlename ,lastName);

                editForm.DataUpdated += async (s, args) =>
                {
                    var data = await ApiHelper.FetchDataAsDataTableAsync(API_ENDPOINT.Names);
                    dgv_names.DataSource = data;
                };


                editForm.ShowDialog();
            }
        }
    }
}
