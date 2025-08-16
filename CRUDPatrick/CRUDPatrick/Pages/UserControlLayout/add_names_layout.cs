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
    public partial class add_names_layout : UserControl
    {
        public add_names_layout()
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

            //Set the data to the Name model
            var nameModel = new NameModel
            {
                firstname = data.ContainsKey("firstname") ? data["firstname"] : "",
                middlename = data.ContainsKey("middlename") ? data["middlename"] : "",
                lastname = data.ContainsKey("lastname") ? data["lastname"] : ""
            };

            await ApiHelper.SendDataAsync(nameModel, API_ENDPOINT.Names);

            DataHelper.ClearTextBoxes(panel_input);
        }
    }
}
