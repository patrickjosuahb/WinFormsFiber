using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CRUDPatrick.Pages;

namespace CRUDPatrick
{
    public partial class main_form : Form
    {
        public main_form()
        {
            InitializeComponent();
        }

        public void ShowUserControl(UserControl uc)
        {
            panel_main.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            panel_main.Controls.Add(uc);
            uc.BringToFront();
        }

        private void btn_names_Click(object sender, EventArgs e)
        {
            ShowUserControl(new names_layout());
        }

        private void btn_add_names_Click(object sender, EventArgs e)
        {
            ShowUserControl(new add_names_layout());
        }

        private void btn_address_Click(object sender, EventArgs e)
        {
            ShowUserControl(new address_layout());
        }

        private void btn_add_address_Click(object sender, EventArgs e)
        {
            ShowUserControl(new add_address_layout());
        }
    }
}
