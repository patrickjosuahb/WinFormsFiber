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
using CRUDPatrick.Models;
using CRUDPatrick.Data;

namespace CRUDPatrick.Pages
{
    public partial class add_address_layout : UserControl
    {
        public add_address_layout()
        {
            InitializeComponent();
        }

        private async void btn_submit_Click(object sender, EventArgs e)
        {
            //Call the Helper to get the data from the textboxes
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

            await ApiHelper.SendDataAsync(addressModel, API_ENDPOINT.Address);

            DataHelper.ClearTextBoxes(panel_input);
        }
    }
}
