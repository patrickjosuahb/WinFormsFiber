
namespace CRUDPatrick.Pages.OtherForms
{
    partial class view_name_form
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
            this.lbl_name_details = new System.Windows.Forms.Label();
            this.panel_input = new System.Windows.Forms.Panel();
            this.btn_edit = new System.Windows.Forms.Button();
            this.lbl_nameId = new System.Windows.Forms.Label();
            this.txt_nameId = new System.Windows.Forms.TextBox();
            this.btn_submit = new System.Windows.Forms.Button();
            this.lbl_lname = new System.Windows.Forms.Label();
            this.lbl_mname = new System.Windows.Forms.Label();
            this.lbl_fname = new System.Windows.Forms.Label();
            this.txt_lastname = new System.Windows.Forms.TextBox();
            this.txt_middlename = new System.Windows.Forms.TextBox();
            this.txt_firstname = new System.Windows.Forms.TextBox();
            this.btn_delete = new System.Windows.Forms.Button();
            this.panel_input.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbl_name_details
            // 
            this.lbl_name_details.AutoSize = true;
            this.lbl_name_details.Font = new System.Drawing.Font("Microsoft YaHei UI", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_name_details.Location = new System.Drawing.Point(273, 21);
            this.lbl_name_details.Name = "lbl_name_details";
            this.lbl_name_details.Size = new System.Drawing.Size(224, 41);
            this.lbl_name_details.TabIndex = 11;
            this.lbl_name_details.Text = "Name Details";
            // 
            // panel_input
            // 
            this.panel_input.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.panel_input.Controls.Add(this.btn_delete);
            this.panel_input.Controls.Add(this.btn_edit);
            this.panel_input.Controls.Add(this.lbl_nameId);
            this.panel_input.Controls.Add(this.txt_nameId);
            this.panel_input.Controls.Add(this.btn_submit);
            this.panel_input.Controls.Add(this.lbl_lname);
            this.panel_input.Controls.Add(this.lbl_mname);
            this.panel_input.Controls.Add(this.lbl_fname);
            this.panel_input.Controls.Add(this.txt_lastname);
            this.panel_input.Controls.Add(this.txt_middlename);
            this.panel_input.Controls.Add(this.txt_firstname);
            this.panel_input.Location = new System.Drawing.Point(0, 73);
            this.panel_input.MaximumSize = new System.Drawing.Size(803, 379);
            this.panel_input.MinimumSize = new System.Drawing.Size(803, 379);
            this.panel_input.Name = "panel_input";
            this.panel_input.Size = new System.Drawing.Size(803, 379);
            this.panel_input.TabIndex = 12;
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
            // lbl_nameId
            // 
            this.lbl_nameId.AutoSize = true;
            this.lbl_nameId.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_nameId.Location = new System.Drawing.Point(37, 72);
            this.lbl_nameId.Name = "lbl_nameId";
            this.lbl_nameId.Size = new System.Drawing.Size(32, 24);
            this.lbl_nameId.TabIndex = 8;
            this.lbl_nameId.Text = "ID:";
            // 
            // txt_nameId
            // 
            this.txt_nameId.Enabled = false;
            this.txt_nameId.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_nameId.Location = new System.Drawing.Point(235, 69);
            this.txt_nameId.Name = "txt_nameId";
            this.txt_nameId.Size = new System.Drawing.Size(314, 29);
            this.txt_nameId.TabIndex = 7;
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
            // lbl_lname
            // 
            this.lbl_lname.AutoSize = true;
            this.lbl_lname.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_lname.Location = new System.Drawing.Point(37, 257);
            this.lbl_lname.Name = "lbl_lname";
            this.lbl_lname.Size = new System.Drawing.Size(104, 24);
            this.lbl_lname.TabIndex = 5;
            this.lbl_lname.Text = "Last Name:";
            // 
            // lbl_mname
            // 
            this.lbl_mname.AutoSize = true;
            this.lbl_mname.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_mname.Location = new System.Drawing.Point(37, 199);
            this.lbl_mname.Name = "lbl_mname";
            this.lbl_mname.Size = new System.Drawing.Size(128, 24);
            this.lbl_mname.TabIndex = 4;
            this.lbl_mname.Text = "Middle Name:";
            // 
            // lbl_fname
            // 
            this.lbl_fname.AutoSize = true;
            this.lbl_fname.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_fname.Location = new System.Drawing.Point(37, 135);
            this.lbl_fname.Name = "lbl_fname";
            this.lbl_fname.Size = new System.Drawing.Size(106, 24);
            this.lbl_fname.TabIndex = 3;
            this.lbl_fname.Text = "First Name:";
            // 
            // txt_lastname
            // 
            this.txt_lastname.Enabled = false;
            this.txt_lastname.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_lastname.Location = new System.Drawing.Point(235, 254);
            this.txt_lastname.Name = "txt_lastname";
            this.txt_lastname.Size = new System.Drawing.Size(314, 29);
            this.txt_lastname.TabIndex = 2;
            // 
            // txt_middlename
            // 
            this.txt_middlename.Enabled = false;
            this.txt_middlename.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_middlename.Location = new System.Drawing.Point(235, 196);
            this.txt_middlename.Name = "txt_middlename";
            this.txt_middlename.Size = new System.Drawing.Size(314, 29);
            this.txt_middlename.TabIndex = 1;
            // 
            // txt_firstname
            // 
            this.txt_firstname.Enabled = false;
            this.txt_firstname.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_firstname.Location = new System.Drawing.Point(235, 132);
            this.txt_firstname.Name = "txt_firstname";
            this.txt_firstname.Size = new System.Drawing.Size(314, 29);
            this.txt_firstname.TabIndex = 0;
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
            // view_name_form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panel_input);
            this.Controls.Add(this.lbl_name_details);
            this.MaximumSize = new System.Drawing.Size(816, 489);
            this.MinimumSize = new System.Drawing.Size(816, 489);
            this.Name = "view_name_form";
            this.Text = "view_name_form";
            this.panel_input.ResumeLayout(false);
            this.panel_input.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_name_details;
        private System.Windows.Forms.Panel panel_input;
        private System.Windows.Forms.Button btn_submit;
        private System.Windows.Forms.Label lbl_lname;
        private System.Windows.Forms.Label lbl_mname;
        private System.Windows.Forms.Label lbl_fname;
        private System.Windows.Forms.TextBox txt_lastname;
        private System.Windows.Forms.TextBox txt_middlename;
        private System.Windows.Forms.TextBox txt_firstname;
        private System.Windows.Forms.Label lbl_nameId;
        private System.Windows.Forms.TextBox txt_nameId;
        private System.Windows.Forms.Button btn_edit;
        private System.Windows.Forms.Button btn_delete;
    }
}