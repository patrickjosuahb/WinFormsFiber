
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace CRUDPatrick.Helpers
{
    public static class DataHelper
    {
        // Get textboxes data and name
        public static Dictionary<string, string> GetTextBoxData(Control parent)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();

            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is TextBox textBox)
                {
                    string fieldName = textBox.Name;

                    // Remove "txt_"
                    if (fieldName.StartsWith("txt_"))
                    {
                        fieldName = fieldName.Replace("txt_", "");
                    }

                    string value = textBox.Text;

                    // Stop and show message if empty
                    if (string.IsNullOrWhiteSpace(value))
                    {
                        MessageBox.Show("Please fill in all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return null;
                    }

                    // Capitalize first letter
                    value = CapitalizeFirstLetter(value);

                    data[fieldName] = value;
                }
                else if (ctrl.HasChildren)
                {
                    // Checks for nested panels
                    var childData = GetTextBoxData(ctrl);
                    if (childData == null)
                        return null;

                    foreach (var kv in childData)
                    {
                        data[kv.Key] = kv.Value;
                    }
                }
            }

            return data;
        }

        //Capitalizes the first letter
        public static string CapitalizeFirstLetter(string value)
        {
            if (string.IsNullOrEmpty(value))
                return value;

            return char.ToUpper(value[0]) + value.Substring(1);
        }

        public static void ClearTextBoxes(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is TextBox textBox)
                {
                    textBox.Clear();
                }
                else if (ctrl.HasChildren)
                {
                    //Call again for nested containers
                    ClearTextBoxes(ctrl);
                }
            }
        }
    }
}
