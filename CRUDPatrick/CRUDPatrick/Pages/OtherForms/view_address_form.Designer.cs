
namespace CRUDPatrick.Pages.OtherForms
{
    partial class view_address_form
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lbl_address_details = new System.Windows.Forms.Label();
            this.panel_input = new System.Windows.Forms.Panel();
            this.btn_delete = new System.Windows.Forms.Button();
            this.btn_edit = new System.Windows.Forms.Button();
            this.lbl_addressId = new System.Windows.Forms.Label();
            this.txt_addressId = new System.Windows.Forms.TextBox();
            this.btn_submit = new System.Windows.Forms.Button();
            this.lbl_country = new System.Windows.Forms.Label();
            this.lbl_city = new System.Windows.Forms.Label();
            this.lbl_brgy = new System.Windows.Forms.Label();
            this.txt_country = new System.Windows.Forms.TextBox();
            this.txt_city = new System.Windows.Forms.TextBox();
            this.txt_barangay = new System.Windows.Forms.TextBox();
            this.panel_input.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbl_address_details
            // 
            this.lbl_address_details.AutoSize = true;
            this.lbl_address_details.Font = new System.Drawing.Font("Microsoft YaHei UI", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_address_details.Location = new System.Drawing.Point(273, 21);
            this.lbl_address_details.Name = "lbl_address_details";
            this.lbl_address_details.Size = new System.Drawing.Size(264, 41);
            this.lbl_address_details.TabIndex = 12;
            this.lbl_address_details.Text = "Address  Details";
            // 
            // panel_input
            // 
            this.panel_input.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.panel_input.Controls.Add(this.btn_delete);
            this.panel_input.Controls.Add(this.btn_edit);
            this.panel_input.Controls.Add(this.lbl_addressId);
            this.panel_input.Controls.Add(this.txt_addressId);
            this.panel_input.Controls.Add(this.btn_submit);
            this.panel_input.Controls.Add(this.lbl_country);
            this.panel_input.Controls.Add(this.lbl_city);
            this.panel_input.Controls.Add(this.lbl_brgy);
            this.panel_input.Controls.Add(this.txt_country);
            this.panel_input.Controls.Add(this.txt_city);
            this.panel_input.Controls.Add(this.txt_barangay);
            this.panel_input.Location = new System.Drawing.Point(0, 73);
            this.panel_input.MaximumSize = new System.Drawing.Size(803, 379);
            this.panel_input.MinimumSize = new System.Drawing.Size(803, 379);
            this.panel_input.Name = "panel_input";
            this.panel_input.Size = new System.Drawing.Size(803, 379);
            this.panel_input.TabIndex = 13;
            // 
            // btn_delete
            // 
            this.btn_delete.Font = new System.Drawing.Font("Modern No. 20", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_delete.Location = new System.Drawing.Point(617, 16);
            this.btn_delete.Name = "btn_delete";
            this.btn_delete.Size = new System.Drawing.Size(171, 50);
            this.btn_delete.TabIndex = 10;
            this.btn_delete.Text = "Delete";
            this.btn_delete.UseVisualStyleBackColor = true;
            this.btn_delete.Visible = false;
            this.btn_delete.Click += new System.EventHandler(this.btn_delete_Click);
            // 
            // btn_edit
            // 
            this.btn_edit.Font = new System.Drawing.Font("Modern No. 20", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_edit.Location = new System.Drawing.Point(299, 306);
            this.btn_edit.Name = "btn_edit";
            this.btn_edit.Size = new System.Drawing.Size(171, 50);
            this.btn_edit.TabIndex = 9;
            this.btn_edit.Text = "Edit";
            this.btn_edit.UseVisualStyleBackColor = true;
            this.btn_edit.Click += new System.EventHandler(this.btn_edit_Click);
            // 
            // lbl_addressId
            // 
            this.lbl_addressId.AutoSize = true;
            this.lbl_addressId.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_addressId.Location = new System.Drawing.Point(37, 72);
            this.lbl_addressId.Name = "lbl_addressId";
            this.lbl_addressId.Size = new System.Drawing.Size(32, 24);
            this.lbl_addressId.TabIndex = 8;
            this.lbl_addressId.Text = "ID:";
            // 
            // txt_addressId
            // 
            this.txt_addressId.Enabled = false;
            this.txt_addressId.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_addressId.Location = new System.Drawing.Point(235, 69);
            this.txt_addressId.Name = "txt_addressId";
            this.txt_addressId.Size = new System.Drawing.Size(314, 29);
            this.txt_addressId.TabIndex = 7;
            // 
            // btn_submit
            // 
            this.btn_submit.Font = new System.Drawing.Font("Modern No. 20", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_submit.Location = new System.Drawing.Point(299, 306);
            this.btn_submit.Name = "btn_submit";
            this.btn_submit.Size = new System.Drawing.Size(171, 50);
            this.btn_submit.TabIndex = 6;
            this.btn_submit.Text = "Submit";
            this.btn_submit.UseVisualStyleBackColor = true;
            this.btn_submit.Visible = false;
            this.btn_submit.Click += new System.EventHandler(this.btn_submit_Click);
            // 
            // lbl_country
            // 
            this.lbl_country.AutoSize = true;
            this.lbl_country.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_country.Location = new System.Drawing.Point(37, 257);
            this.lbl_country.Name = "lbl_country";
            this.lbl_country.Size = new System.Drawing.Size(80, 24);
            this.lbl_country.TabIndex = 5;
            this.lbl_country.Text = "Country:";
            // 
            // lbl_city
            // 
            this.lbl_city.AutoSize = true;
            this.lbl_city.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_city.Location = new System.Drawing.Point(37, 199);
            this.lbl_city.Name = "lbl_city";
            this.lbl_city.Size = new System.Drawing.Size(45, 24);
            this.lbl_city.TabIndex = 4;
            this.lbl_city.Text = "City:";
            // 
            // lbl_brgy
            // 
            this.lbl_brgy.AutoSize = true;
            this.lbl_brgy.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_brgy.Location = new System.Drawing.Point(37, 135);
            this.lbl_brgy.Name = "lbl_brgy";
            this.lbl_brgy.Size = new System.Drawing.Size(94, 24);
            this.lbl_brgy.TabIndex = 3;
            this.lbl_brgy.Text = "Barangay:";
            // 
            // txt_country
            // 
            this.txt_country.Enabled = false;
            this.txt_country.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_country.Location = new System.Drawing.Point(235, 254);
            this.txt_country.Name = "txt_country";
            this.txt_country.Size = new System.Drawing.Size(314, 29);
            this.txt_country.TabIndex = 2;
            // 
            // txt_city
            // 
            this.txt_city.Enabled = false;
            this.txt_city.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_city.Location = new System.Drawing.Point(235, 196);
            this.txt_city.Name = "txt_city";
            this.txt_city.Size = new System.Drawing.Size(314, 29);
            this.txt_city.TabIndex = 1;
            // 
            // txt_barangay
            // 
            this.txt_barangay.Enabled = false;
            this.txt_barangay.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_barangay.Location = new System.Drawing.Point(235, 132);
            this.txt_barangay.Name = "txt_barangay";
            this.txt_barangay.Size = new System.Drawing.Size(314, 29);
            this.txt_barangay.TabIndex = 0;
            // 
            // view_address_form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panel_input);
            this.Controls.Add(this.lbl_address_details);
            this.MaximumSize = new System.Drawing.Size(816, 489);
            this.MinimumSize = new System.Drawing.Size(816, 489);
            this.Name = "view_address_form";
            this.Text = "view_address_form";
            this.panel_input.ResumeLayout(false);
            this.panel_input.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_address_details;
        private System.Windows.Forms.Panel panel_input;
        private System.Windows.Forms.Button btn_delete;
        private System.Windows.Forms.Button btn_edit;
        private System.Windows.Forms.Label lbl_addressId;
        private System.Windows.Forms.TextBox txt_addressId;
        private System.Windows.Forms.Button btn_submit;
        private System.Windows.Forms.Label lbl_country;
        private System.Windows.Forms.Label lbl_city;
        private System.Windows.Forms.Label lbl_brgy;
        private System.Windows.Forms.TextBox txt_country;
        private System.Windows.Forms.TextBox txt_city;
        private System.Windows.Forms.TextBox txt_barangay;
    }
}