namespace MyErp.WinForms.Forms
{
    partial class XtraFormMalzemeGrup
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
            gridControl1 = new DevExpress.XtraGrid.GridControl();
            gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            textkod = new System.Windows.Forms.TextBox();
            textad = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)gridControl1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).BeginInit();
            SuspendLayout();
            // 
            // gridControl1
            // 
            gridControl1.Location = new System.Drawing.Point(449, 436);
            gridControl1.MainView = gridView1;
            gridControl1.Name = "gridControl1";
            gridControl1.Size = new System.Drawing.Size(324, 257);
            gridControl1.TabIndex = 0;
            gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView1 });
            // 
            // gridView1
            // 
            gridView1.GridControl = gridControl1;
            gridView1.Name = "gridView1";
            // 
            // textkod
            // 
            textkod.Location = new System.Drawing.Point(80, 277);
            textkod.Name = "textkod";
            textkod.Size = new System.Drawing.Size(100, 21);
            textkod.TabIndex = 1;
            // 
            // textad
            // 
            textad.Location = new System.Drawing.Point(80, 331);
            textad.Name = "textad";
            textad.Size = new System.Drawing.Size(100, 21);
            textad.TabIndex = 2;
            // 
            // XtraFormMalzemeGrup
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(797, 705);
            Controls.Add(textad);
            Controls.Add(textkod);
            Controls.Add(gridControl1);
            Name = "XtraFormMalzemeGrup";
            Text = "XtraFormMalzemeGrup";
            Load += XtraFormMalzemeGrup_Load;
            ((System.ComponentModel.ISupportInitialize)gridControl1).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private System.Windows.Forms.TextBox textkod;
        private System.Windows.Forms.TextBox textad;
    }
}