
namespace CRUDPatrick.Pages
{
    partial class names_layout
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
            this.dgv_names = new System.Windows.Forms.DataGridView();
            this.lbl_names = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_names)).BeginInit();
            this.SuspendLayout();
            // 
            // dgv_names
            // 
            this.dgv_names.AllowUserToAddRows = false;
            this.dgv_names.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_names.Location = new System.Drawing.Point(0, 170);
            this.dgv_names.MaximumSize = new System.Drawing.Size(611, 282);
            this.dgv_names.MinimumSize = new System.Drawing.Size(611, 282);
            this.dgv_names.Name = "dgv_names";
            this.dgv_names.Size = new System.Drawing.Size(611, 282);
            this.dgv_names.TabIndex = 7;
            this.dgv_names.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_names_CellDoubleClick);
            // 
            // lbl_names
            // 
            this.lbl_names.AutoSize = true;
            this.lbl_names.Font = new System.Drawing.Font("Microsoft YaHei UI", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_names.Location = new System.Drawing.Point(243, 72);
            this.lbl_names.Name = "lbl_names";
            this.lbl_names.Size = new System.Drawing.Size(125, 41);
            this.lbl_names.TabIndex = 9;
            this.lbl_names.Text = "Names";
            // 
            // names_layout
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lbl_names);
            this.Controls.Add(this.dgv_names);
            this.MaximumSize = new System.Drawing.Size(611, 450);
            this.MinimumSize = new System.Drawing.Size(611, 450);
            this.Name = "names_layout";
            this.Size = new System.Drawing.Size(611, 450);
            this.Load += new System.EventHandler(this.names_form_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_names)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgv_names;
        private System.Windows.Forms.Label lbl_names;
    }
}
