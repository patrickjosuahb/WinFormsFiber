
namespace CRUDPatrick.Pages
{
    partial class address_layout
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
            this.dgv_address = new System.Windows.Forms.DataGridView();
            this.lbl_address = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_address)).BeginInit();
            this.SuspendLayout();
            // 
            // dgv_address
            // 
            this.dgv_address.AllowUserToAddRows = false;
            this.dgv_address.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_address.Location = new System.Drawing.Point(0, 170);
            this.dgv_address.MaximumSize = new System.Drawing.Size(611, 282);
            this.dgv_address.MinimumSize = new System.Drawing.Size(611, 282);
            this.dgv_address.Name = "dgv_address";
            this.dgv_address.Size = new System.Drawing.Size(611, 282);
            this.dgv_address.TabIndex = 8;
            this.dgv_address.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_address_CellDoubleClick);
            // 
            // lbl_address
            // 
            this.lbl_address.AutoSize = true;
            this.lbl_address.Font = new System.Drawing.Font("Microsoft YaHei UI", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_address.Location = new System.Drawing.Point(243, 72);
            this.lbl_address.Name = "lbl_address";
            this.lbl_address.Size = new System.Drawing.Size(141, 41);
            this.lbl_address.TabIndex = 10;
            this.lbl_address.Text = "Address";
            // 
            // address_layout
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lbl_address);
            this.Controls.Add(this.dgv_address);
            this.MaximumSize = new System.Drawing.Size(611, 450);
            this.MinimumSize = new System.Drawing.Size(611, 450);
            this.Name = "address_layout";
            this.Size = new System.Drawing.Size(611, 450);
            this.Load += new System.EventHandler(this.address_form_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_address)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgv_address;
        private System.Windows.Forms.Label lbl_address;
    }
}
