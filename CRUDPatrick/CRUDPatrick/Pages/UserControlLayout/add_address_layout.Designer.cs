
namespace CRUDPatrick.Pages
{
    partial class add_address_layout
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel_input = new System.Windows.Forms.Panel();
            this.btn_submit = new System.Windows.Forms.Button();
            this.lbl_country = new System.Windows.Forms.Label();
            this.lbl_city = new System.Windows.Forms.Label();
            this.lbl_brgy = new System.Windows.Forms.Label();
            this.txt_country = new System.Windows.Forms.TextBox();
            this.txt_city = new System.Windows.Forms.TextBox();
            this.txt_barangay = new System.Windows.Forms.TextBox();
            this.lbl_info = new System.Windows.Forms.Label();
            this.panel_input.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel_input
            // 
            this.panel_input.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.panel_input.Controls.Add(this.btn_submit);
            this.panel_input.Controls.Add(this.lbl_country);
            this.panel_input.Controls.Add(this.lbl_city);
            this.panel_input.Controls.Add(this.lbl_brgy);
            this.panel_input.Controls.Add(this.txt_country);
            this.panel_input.Controls.Add(this.txt_city);
            this.panel_input.Controls.Add(this.txt_barangay);
            this.panel_input.Location = new System.Drawing.Point(0, 82);
            this.panel_input.MinimumSize = new System.Drawing.Size(611, 282);
            this.panel_input.Name = "panel_input";
            this.panel_input.Size = new System.Drawing.Size(611, 282);
            this.panel_input.TabIndex = 7;
            // 
            // btn_submit
            // 
            this.btn_submit.Font = new System.Drawing.Font("Modern No. 20", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_submit.Location = new System.Drawing.Point(241, 214);
            this.btn_submit.Name = "btn_submit";
            this.btn_submit.Size = new System.Drawing.Size(171, 50);
            this.btn_submit.TabIndex = 6;
            this.btn_submit.Text = "Submit";
            this.btn_submit.UseVisualStyleBackColor = true;
            this.btn_submit.Click += new System.EventHandler(this.btn_submit_Click);
            // 
            // lbl_country
            // 
            this.lbl_country.AutoSize = true;
            this.lbl_country.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_country.Location = new System.Drawing.Point(52, 169);
            this.lbl_country.Name = "lbl_country";
            this.lbl_country.Size = new System.Drawing.Size(80, 24);
            this.lbl_country.TabIndex = 5;
            this.lbl_country.Text = "Country:";
            // 
            // lbl_city
            // 
            this.lbl_city.AutoSize = true;
            this.lbl_city.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_city.Location = new System.Drawing.Point(52, 107);
            this.lbl_city.Name = "lbl_city";
            this.lbl_city.Size = new System.Drawing.Size(45, 24);
            this.lbl_city.TabIndex = 4;
            this.lbl_city.Text = "City:";
            // 
            // lbl_brgy
            // 
            this.lbl_brgy.AutoSize = true;
            this.lbl_brgy.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_brgy.Location = new System.Drawing.Point(52, 43);
            this.lbl_brgy.Name = "lbl_brgy";
            this.lbl_brgy.Size = new System.Drawing.Size(94, 24);
            this.lbl_brgy.TabIndex = 3;
            this.lbl_brgy.Text = "Barangay:";
            // 
            // txt_country
            // 
            this.txt_country.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_country.Location = new System.Drawing.Point(177, 164);
            this.txt_country.Name = "txt_country";
            this.txt_country.Size = new System.Drawing.Size(314, 29);
            this.txt_country.TabIndex = 2;
            // 
            // txt_city
            // 
            this.txt_city.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_city.Location = new System.Drawing.Point(177, 104);
            this.txt_city.Name = "txt_city";
            this.txt_city.Size = new System.Drawing.Size(314, 29);
            this.txt_city.TabIndex = 1;
            // 
            // txt_barangay
            // 
            this.txt_barangay.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_barangay.Location = new System.Drawing.Point(177, 40);
            this.txt_barangay.Name = "txt_barangay";
            this.txt_barangay.Size = new System.Drawing.Size(314, 29);
            this.txt_barangay.TabIndex = 0;
            // 
            // lbl_info
            // 
            this.lbl_info.AutoSize = true;
            this.lbl_info.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_info.Location = new System.Drawing.Point(204, 22);
            this.lbl_info.Name = "lbl_info";
            this.lbl_info.Size = new System.Drawing.Size(218, 31);
            this.lbl_info.TabIndex = 8;
            this.lbl_info.Text = "Information Input";
            // 
            // add_address_layout
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lbl_info);
            this.Controls.Add(this.panel_input);
            this.MaximumSize = new System.Drawing.Size(611, 450);
            this.MinimumSize = new System.Drawing.Size(611, 450);
            this.Name = "add_address_layout";
            this.Size = new System.Drawing.Size(611, 450);
            this.panel_input.ResumeLayout(false);
            this.panel_input.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel_input;
        private System.Windows.Forms.Button btn_submit;
        private System.Windows.Forms.Label lbl_country;
        private System.Windows.Forms.Label lbl_city;
        private System.Windows.Forms.Label lbl_brgy;
        private System.Windows.Forms.TextBox txt_country;
        private System.Windows.Forms.TextBox txt_city;
        private System.Windows.Forms.TextBox txt_barangay;
        private System.Windows.Forms.Label lbl_info;
    }
}
