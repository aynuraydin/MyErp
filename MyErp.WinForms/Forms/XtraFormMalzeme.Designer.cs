namespace MyErp.WinForms.Forms
{
    partial class XtraFormMalzeme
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(XtraFormMalzeme));
            ribbonControl1 = new DevExpress.XtraBars.Ribbon.RibbonControl();
            barButtonItemKaydet = new DevExpress.XtraBars.BarButtonItem();
            ribbonPage1 = new DevExpress.XtraBars.Ribbon.RibbonPage();
            ribbonPageGroup1 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            textEdit1 = new DevExpress.XtraEditors.TextEdit();
            labelControl1 = new DevExpress.XtraEditors.LabelControl();
            labelControl2 = new DevExpress.XtraEditors.LabelControl();
            comboBoxEdit1 = new DevExpress.XtraEditors.ComboBoxEdit();
            labelControl3 = new DevExpress.XtraEditors.LabelControl();
            textEdit2 = new DevExpress.XtraEditors.TextEdit();
            labelControl4 = new DevExpress.XtraEditors.LabelControl();
            comboBoxEdit2 = new DevExpress.XtraEditors.ComboBoxEdit();
            ((System.ComponentModel.ISupportInitialize)ribbonControl1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)textEdit1.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)comboBoxEdit1.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)textEdit2.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)comboBoxEdit2.Properties).BeginInit();
            SuspendLayout();
            // 
            // ribbonControl1
            // 
            ribbonControl1.ExpandCollapseItem.Id = 0;
            ribbonControl1.Items.AddRange(new DevExpress.XtraBars.BarItem[] { ribbonControl1.ExpandCollapseItem, barButtonItemKaydet });
            ribbonControl1.Location = new System.Drawing.Point(0, 0);
            ribbonControl1.MaxItemId = 2;
            ribbonControl1.Name = "ribbonControl1";
            ribbonControl1.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] { ribbonPage1 });
            ribbonControl1.Size = new System.Drawing.Size(357, 150);
            // 
            // barButtonItemKaydet
            // 
            barButtonItemKaydet.Caption = "Kaydet";
            barButtonItemKaydet.Id = 1;
            barButtonItemKaydet.ImageOptions.Image = (System.Drawing.Image)resources.GetObject("barButtonItemKaydet.ImageOptions.Image");
            barButtonItemKaydet.ImageOptions.LargeImage = (System.Drawing.Image)resources.GetObject("barButtonItemKaydet.ImageOptions.LargeImage");
            barButtonItemKaydet.Name = "barButtonItemKaydet";
            barButtonItemKaydet.ItemClick += barButtonItemKaydet_ItemClick_1;
            // 
            // ribbonPage1
            // 
            ribbonPage1.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { ribbonPageGroup1 });
            ribbonPage1.Name = "ribbonPage1";
            ribbonPage1.Text = "ribbonPage1";
            // 
            // ribbonPageGroup1
            // 
            ribbonPageGroup1.ItemLinks.Add(barButtonItemKaydet);
            ribbonPageGroup1.Name = "ribbonPageGroup1";
            ribbonPageGroup1.Text = "ribbonPageGroup1";
            // 
            // textEdit1
            // 
            textEdit1.Location = new System.Drawing.Point(131, 167);
            textEdit1.MenuManager = ribbonControl1;
            textEdit1.Name = "textEdit1";
            textEdit1.Size = new System.Drawing.Size(100, 20);
            textEdit1.TabIndex = 1;
            // 
            // labelControl1
            // 
            labelControl1.Location = new System.Drawing.Point(12, 170);
            labelControl1.Name = "labelControl1";
            labelControl1.Size = new System.Drawing.Size(59, 13);
            labelControl1.TabIndex = 2;
            labelControl1.Text = "Malzeme Adı";
            // 
            // labelControl2
            // 
            labelControl2.Location = new System.Drawing.Point(12, 189);
            labelControl2.Name = "labelControl2";
            labelControl2.Size = new System.Drawing.Size(73, 13);
            labelControl2.TabIndex = 4;
            labelControl2.Text = "Malzeme Grubu";
            labelControl2.Click += labelControl2_Click;
            // 
            // comboBoxEdit1
            // 
            comboBoxEdit1.Location = new System.Drawing.Point(131, 193);
            comboBoxEdit1.MenuManager = ribbonControl1;
            comboBoxEdit1.Name = "comboBoxEdit1";
            comboBoxEdit1.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            comboBoxEdit1.Size = new System.Drawing.Size(100, 20);
            comboBoxEdit1.TabIndex = 5;
            comboBoxEdit1.SelectedIndexChanged += comboBoxEdit1_SelectedIndexChanged;
            // 
            // labelControl3
            // 
            labelControl3.Location = new System.Drawing.Point(12, 223);
            labelControl3.Name = "labelControl3";
            labelControl3.Size = new System.Drawing.Size(55, 13);
            labelControl3.TabIndex = 8;
            labelControl3.Text = "Stok Miktarı";
            // 
            // textEdit2
            // 
            textEdit2.Location = new System.Drawing.Point(131, 220);
            textEdit2.MenuManager = ribbonControl1;
            textEdit2.Name = "textEdit2";
            textEdit2.Size = new System.Drawing.Size(100, 20);
            textEdit2.TabIndex = 9;
            // 
            // labelControl4
            // 
            labelControl4.Location = new System.Drawing.Point(12, 261);
            labelControl4.Name = "labelControl4";
            labelControl4.Size = new System.Drawing.Size(50, 13);
            labelControl4.TabIndex = 12;
            labelControl4.Text = "Ölçü bİrimi";
            // 
            // comboBoxEdit2
            // 
            comboBoxEdit2.Location = new System.Drawing.Point(131, 258);
            comboBoxEdit2.MenuManager = ribbonControl1;
            comboBoxEdit2.Name = "comboBoxEdit2";
            comboBoxEdit2.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            comboBoxEdit2.Size = new System.Drawing.Size(100, 20);
            comboBoxEdit2.TabIndex = 13;
            // 
            // XtraFormMalzeme
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(357, 354);
            Controls.Add(comboBoxEdit2);
            Controls.Add(labelControl4);
            Controls.Add(textEdit2);
            Controls.Add(labelControl3);
            Controls.Add(comboBoxEdit1);
            Controls.Add(labelControl2);
            Controls.Add(labelControl1);
            Controls.Add(textEdit1);
            Controls.Add(ribbonControl1);
            Name = "XtraFormMalzeme";
            Text = "XtraFormMalzeme";
            Load += XtraFormMalzeme_Load;
            ((System.ComponentModel.ISupportInitialize)ribbonControl1).EndInit();
            ((System.ComponentModel.ISupportInitialize)textEdit1.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)comboBoxEdit1.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)textEdit2.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)comboBoxEdit2.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraBars.Ribbon.RibbonControl ribbonControl1;
        private DevExpress.XtraBars.BarButtonItem barButtonItemKaydet;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPage1;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup1;
        private DevExpress.XtraEditors.TextEdit textEdit1;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.ComboBoxEdit comboBoxEdit1;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.TextEdit textEdit2;
        private DevExpress.XtraEditors.LabelControl labelControl4;
        private DevExpress.XtraEditors.ComboBoxEdit comboBoxEdit2;
    }
}