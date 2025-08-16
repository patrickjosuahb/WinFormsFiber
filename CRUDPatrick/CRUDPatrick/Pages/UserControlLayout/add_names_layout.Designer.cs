
namespace CRUDPatrick.Pages
{
    partial class add_names_layout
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
            this.lbl_lname = new System.Windows.Forms.Label();
            this.lbl_mname = new System.Windows.Forms.Label();
            this.lbl_fname = new System.Windows.Forms.Label();
            this.txt_lastname = new System.Windows.Forms.TextBox();
            this.txt_middlename = new System.Windows.Forms.TextBox();
            this.txt_firstname = new System.Windows.Forms.TextBox();
            this.lbl_info = new System.Windows.Forms.Label();
            this.panel_input.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel_input
            // 
            this.panel_input.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.panel_input.Controls.Add(this.btn_submit);
            this.panel_input.Controls.Add(this.lbl_lname);
            this.panel_input.Controls.Add(this.lbl_mname);
            this.panel_input.Controls.Add(this.lbl_fname);
            this.panel_input.Controls.Add(this.txt_lastname);
            this.panel_input.Controls.Add(this.txt_middlename);
            this.panel_input.Controls.Add(this.txt_firstname);
            this.panel_input.Location = new System.Drawing.Point(0, 82);
            this.panel_input.MaximumSize = new System.Drawing.Size(611, 282);
            this.panel_input.MinimumSize = new System.Drawing.Size(611, 282);
            this.panel_input.Name = "panel_input";
            this.panel_input.Size = new System.Drawing.Size(611, 282);
            this.panel_input.TabIndex = 1;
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
            // lbl_lname
            // 
            this.lbl_lname.AutoSize = true;
            this.lbl_lname.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_lname.Location = new System.Drawing.Point(31, 167);
            this.lbl_lname.Name = "lbl_lname";
            this.lbl_lname.Size = new System.Drawing.Size(104, 24);
            this.lbl_lname.TabIndex = 5;
            this.lbl_lname.Text = "Last Name:";
            // 
            // lbl_mname
            // 
            this.lbl_mname.AutoSize = true;
            this.lbl_mname.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_mname.Location = new System.Drawing.Point(31, 104);
            this.lbl_mname.Name = "lbl_mname";
            this.lbl_mname.Size = new System.Drawing.Size(128, 24);
            this.lbl_mname.TabIndex = 4;
            this.lbl_mname.Text = "Middle Name:";
            // 
            // lbl_fname
            // 
            this.lbl_fname.AutoSize = true;
            this.lbl_fname.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_fname.Location = new System.Drawing.Point(31, 43);
            this.lbl_fname.Name = "lbl_fname";
            this.lbl_fname.Size = new System.Drawing.Size(106, 24);
            this.lbl_fname.TabIndex = 3;
            this.lbl_fname.Text = "First Name:";
            // 
            // txt_lastname
            // 
            this.txt_lastname.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_lastname.Location = new System.Drawing.Point(177, 162);
            this.txt_lastname.Name = "txt_lastname";
            this.txt_lastname.Size = new System.Drawing.Size(314, 29);
            this.txt_lastname.TabIndex = 2;
            // 
            // txt_middlename
            // 
            this.txt_middlename.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_middlename.Location = new System.Drawing.Point(177, 104);
            this.txt_middlename.Name = "txt_middlename";
            this.txt_middlename.Size = new System.Drawing.Size(314, 29);
            this.txt_middlename.TabIndex = 1;
            // 
            // txt_firstname
            // 
            this.txt_firstname.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_firstname.Location = new System.Drawing.Point(177, 40);
            this.txt_firstname.Name = "txt_firstname";
            this.txt_firstname.Size = new System.Drawing.Size(314, 29);
            this.txt_firstname.TabIndex = 0;
            // 
            // lbl_info
            // 
            this.lbl_info.AutoSize = true;
            this.lbl_info.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_info.Location = new System.Drawing.Point(204, 22);
            this.lbl_info.Name = "lbl_info";
            this.lbl_info.Size = new System.Drawing.Size(218, 31);
            this.lbl_info.TabIndex = 9;
            this.lbl_info.Text = "Information Input";
            // 
            // add_names_layout
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lbl_info);
            this.Controls.Add(this.panel_input);
            this.MaximumSize = new System.Drawing.Size(611, 450);
            this.MinimumSize = new System.Drawing.Size(611, 450);
            this.Name = "add_names_layout";
            this.Size = new System.Drawing.Size(611, 450);
            this.panel_input.ResumeLayout(false);
            this.panel_input.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel_input;
        private System.Windows.Forms.Button btn_submit;
        private System.Windows.Forms.Label lbl_lname;
        private System.Windows.Forms.Label lbl_mname;
        private System.Windows.Forms.Label lbl_fname;
        private System.Windows.Forms.TextBox txt_lastname;
        private System.Windows.Forms.TextBox txt_middlename;
        private System.Windows.Forms.TextBox txt_firstname;
        private System.Windows.Forms.Label lbl_info;
    }
}
