
namespace CRUDPatrick
{
    partial class main_form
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
            this.panel_navigation = new System.Windows.Forms.Panel();
            this.btn_add_address = new System.Windows.Forms.Button();
            this.btn_address = new System.Windows.Forms.Button();
            this.btn_add_names = new System.Windows.Forms.Button();
            this.btn_names = new System.Windows.Forms.Button();
            this.panel_main = new System.Windows.Forms.Panel();
            this.panel_navigation.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel_navigation
            // 
            this.panel_navigation.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panel_navigation.Controls.Add(this.btn_add_address);
            this.panel_navigation.Controls.Add(this.btn_address);
            this.panel_navigation.Controls.Add(this.btn_add_names);
            this.panel_navigation.Controls.Add(this.btn_names);
            this.panel_navigation.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel_navigation.Location = new System.Drawing.Point(0, 0);
            this.panel_navigation.Name = "panel_navigation";
            this.panel_navigation.Size = new System.Drawing.Size(200, 450);
            this.panel_navigation.TabIndex = 0;
            // 
            // btn_add_address
            // 
            this.btn_add_address.Location = new System.Drawing.Point(41, 284);
            this.btn_add_address.Name = "btn_add_address";
            this.btn_add_address.Size = new System.Drawing.Size(113, 37);
            this.btn_add_address.TabIndex = 3;
            this.btn_add_address.Text = "Add Address";
            this.btn_add_address.UseVisualStyleBackColor = true;
            this.btn_add_address.Click += new System.EventHandler(this.btn_add_address_Click);
            // 
            // btn_address
            // 
            this.btn_address.Location = new System.Drawing.Point(41, 194);
            this.btn_address.Name = "btn_address";
            this.btn_address.Size = new System.Drawing.Size(113, 37);
            this.btn_address.TabIndex = 2;
            this.btn_address.Text = "Address";
            this.btn_address.UseVisualStyleBackColor = true;
            this.btn_address.Click += new System.EventHandler(this.btn_address_Click);
            // 
            // btn_add_names
            // 
            this.btn_add_names.Location = new System.Drawing.Point(41, 108);
            this.btn_add_names.Name = "btn_add_names";
            this.btn_add_names.Size = new System.Drawing.Size(113, 37);
            this.btn_add_names.TabIndex = 1;
            this.btn_add_names.Text = "Add Names";
            this.btn_add_names.UseVisualStyleBackColor = true;
            this.btn_add_names.Click += new System.EventHandler(this.btn_add_names_Click);
            // 
            // btn_names
            // 
            this.btn_names.Location = new System.Drawing.Point(41, 32);
            this.btn_names.Name = "btn_names";
            this.btn_names.Size = new System.Drawing.Size(113, 37);
            this.btn_names.TabIndex = 0;
            this.btn_names.Text = "View Names";
            this.btn_names.UseVisualStyleBackColor = true;
            this.btn_names.Click += new System.EventHandler(this.btn_names_Click);
            // 
            // panel_main
            // 
            this.panel_main.Location = new System.Drawing.Point(197, 0);
            this.panel_main.MaximumSize = new System.Drawing.Size(611, 450);
            this.panel_main.MinimumSize = new System.Drawing.Size(611, 450);
            this.panel_main.Name = "panel_main";
            this.panel_main.Size = new System.Drawing.Size(611, 450);
            this.panel_main.TabIndex = 1;
            // 
            // main_form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panel_main);
            this.Controls.Add(this.panel_navigation);
            this.MaximumSize = new System.Drawing.Size(816, 489);
            this.MinimumSize = new System.Drawing.Size(816, 489);
            this.Name = "main_form";
            this.Text = "Main";
            this.panel_navigation.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel_navigation;
        private System.Windows.Forms.Button btn_add_address;
        private System.Windows.Forms.Button btn_address;
        private System.Windows.Forms.Button btn_add_names;
        private System.Windows.Forms.Button btn_names;
        private System.Windows.Forms.Panel panel_main;
    }
}