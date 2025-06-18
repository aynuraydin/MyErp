namespace MyErp.WinForms.Forms
{
    partial class XtraFormMalzemes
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(XtraFormMalzemes));
            ribbonControl1 = new DevExpress.XtraBars.Ribbon.RibbonControl();
            barButtonItemEkle = new DevExpress.XtraBars.BarButtonItem();
            barButtonItemGüncelle = new DevExpress.XtraBars.BarButtonItem();
            ribbonPage1 = new DevExpress.XtraBars.Ribbon.RibbonPage();
            ribbonPageGroup1 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            ribbonPageGroup2 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            gridControl1 = new DevExpress.XtraGrid.GridControl();
            malzemeBindingSource = new System.Windows.Forms.BindingSource(components);
            gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            colId = new DevExpress.XtraGrid.Columns.GridColumn();
            colAd = new DevExpress.XtraGrid.Columns.GridColumn();
            colMalzemeGrupId = new DevExpress.XtraGrid.Columns.GridColumn();
            colMalzemeGrup = new DevExpress.XtraGrid.Columns.GridColumn();
            colOlcuBirimiId = new DevExpress.XtraGrid.Columns.GridColumn();
            colOlcuBırımı = new DevExpress.XtraGrid.Columns.GridColumn();
            colstokMiktari = new DevExpress.XtraGrid.Columns.GridColumn();
            colReceteBasliklari = new DevExpress.XtraGrid.Columns.GridColumn();
            colReceteDetaylari = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)ribbonControl1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridControl1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)malzemeBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).BeginInit();
            SuspendLayout();
            // 
            // ribbonControl1
            // 
            ribbonControl1.ExpandCollapseItem.Id = 0;
            ribbonControl1.Items.AddRange(new DevExpress.XtraBars.BarItem[] { ribbonControl1.ExpandCollapseItem, barButtonItemEkle, barButtonItemGüncelle });
            ribbonControl1.Location = new System.Drawing.Point(0, 0);
            ribbonControl1.MaxItemId = 3;
            ribbonControl1.Name = "ribbonControl1";
            ribbonControl1.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] { ribbonPage1 });
            ribbonControl1.Size = new System.Drawing.Size(545, 150);
            // 
            // barButtonItemEkle
            // 
            barButtonItemEkle.Caption = "Ekle";
            barButtonItemEkle.Id = 1;
            barButtonItemEkle.ImageOptions.Image = (System.Drawing.Image)resources.GetObject("barButtonItemEkle.ImageOptions.Image");
            barButtonItemEkle.ImageOptions.LargeImage = (System.Drawing.Image)resources.GetObject("barButtonItemEkle.ImageOptions.LargeImage");
            barButtonItemEkle.Name = "barButtonItemEkle";
            barButtonItemEkle.ItemClick += barButtonItemEkle_ItemClick;
            // 
            // barButtonItemGüncelle
            // 
            barButtonItemGüncelle.Caption = "Güncelle";
            barButtonItemGüncelle.Id = 2;
            barButtonItemGüncelle.ImageOptions.Image = (System.Drawing.Image)resources.GetObject("barButtonItemGüncelle.ImageOptions.Image");
            barButtonItemGüncelle.ImageOptions.LargeImage = (System.Drawing.Image)resources.GetObject("barButtonItemGüncelle.ImageOptions.LargeImage");
            barButtonItemGüncelle.Name = "barButtonItemGüncelle";
            barButtonItemGüncelle.ItemClick += barButtonItemGüncelle_ItemClick;
            // 
            // ribbonPage1
            // 
            ribbonPage1.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { ribbonPageGroup1, ribbonPageGroup2 });
            ribbonPage1.Name = "ribbonPage1";
            ribbonPage1.Text = "ribbonPage1";
            // 
            // ribbonPageGroup1
            // 
            ribbonPageGroup1.ItemLinks.Add(barButtonItemEkle);
            ribbonPageGroup1.Name = "ribbonPageGroup1";
            ribbonPageGroup1.Text = "ribbonPageGroup1";
            // 
            // ribbonPageGroup2
            // 
            ribbonPageGroup2.ItemLinks.Add(barButtonItemGüncelle);
            ribbonPageGroup2.Name = "ribbonPageGroup2";
            ribbonPageGroup2.Text = "ribbonPageGroup2";
            // 
            // gridControl1
            // 
            gridControl1.DataSource = malzemeBindingSource;
            gridControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            gridControl1.Location = new System.Drawing.Point(0, 150);
            gridControl1.MainView = gridView1;
            gridControl1.MenuManager = ribbonControl1;
            gridControl1.Name = "gridControl1";
            gridControl1.Size = new System.Drawing.Size(545, 314);
            gridControl1.TabIndex = 1;
            gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView1 });
            // 
            // malzemeBindingSource
            // 
            malzemeBindingSource.DataSource = typeof(Entities.DbClass.Malzeme);
            // 
            // gridView1
            // 
            gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colId, colAd, colMalzemeGrupId, colMalzemeGrup, colOlcuBirimiId, colOlcuBırımı, colstokMiktari, colReceteBasliklari, colReceteDetaylari });
            gridView1.GridControl = gridControl1;
            gridView1.Name = "gridView1";
            // 
            // colId
            // 
            colId.FieldName = "Id";
            colId.Name = "colId";
            // 
            // colAd
            // 
            colAd.FieldName = "Ad";
            colAd.Name = "colAd";
            colAd.Visible = true;
            colAd.VisibleIndex = 0;
            // 
            // colMalzemeGrupId
            // 
            colMalzemeGrupId.FieldName = "MalzemeGrupId";
            colMalzemeGrupId.Name = "colMalzemeGrupId";
            colMalzemeGrupId.Visible = true;
            colMalzemeGrupId.VisibleIndex = 1;
            // 
            // colMalzemeGrup
            // 
            colMalzemeGrup.FieldName = "MalzemeGrup";
            colMalzemeGrup.Name = "colMalzemeGrup";
            colMalzemeGrup.Visible = true;
            colMalzemeGrup.VisibleIndex = 2;
            // 
            // colOlcuBirimiId
            // 
            colOlcuBirimiId.FieldName = "OlcuBirimiId";
            colOlcuBirimiId.Name = "colOlcuBirimiId";
            colOlcuBirimiId.Visible = true;
            colOlcuBirimiId.VisibleIndex = 3;
            // 
            // colOlcuBırımı
            // 
            colOlcuBırımı.FieldName = "OlcuBırımı";
            colOlcuBırımı.Name = "colOlcuBırımı";
            colOlcuBırımı.Visible = true;
            colOlcuBırımı.VisibleIndex = 4;
            // 
            // colstokMiktari
            // 
            colstokMiktari.FieldName = "stokMiktari";
            colstokMiktari.Name = "colstokMiktari";
            colstokMiktari.Visible = true;
            colstokMiktari.VisibleIndex = 5;
            // 
            // colReceteBasliklari
            // 
            colReceteBasliklari.FieldName = "ReceteBasliklari";
            colReceteBasliklari.Name = "colReceteBasliklari";
            colReceteBasliklari.Visible = true;
            colReceteBasliklari.VisibleIndex = 6;
            // 
            // colReceteDetaylari
            // 
            colReceteDetaylari.FieldName = "ReceteDetaylari";
            colReceteDetaylari.Name = "colReceteDetaylari";
            colReceteDetaylari.Visible = true;
            colReceteDetaylari.VisibleIndex = 7;
            // 
            // XtraFormMalzemes
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(545, 464);
            Controls.Add(gridControl1);
            Controls.Add(ribbonControl1);
            Name = "XtraFormMalzemes";
            Text = "XtraFormMalzemes";
            Load += XtraFormMalzemes_Load_1;
            ((System.ComponentModel.ISupportInitialize)ribbonControl1).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridControl1).EndInit();
            ((System.ComponentModel.ISupportInitialize)malzemeBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraBars.Ribbon.RibbonControl ribbonControl1;
        private DevExpress.XtraBars.BarButtonItem barButtonItemEkle;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPage1;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup1;
        private DevExpress.XtraBars.BarButtonItem barButtonItemGüncelle;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup2;
        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private System.Windows.Forms.BindingSource malzemeBindingSource;
        private DevExpress.XtraGrid.Columns.GridColumn colId;
        private DevExpress.XtraGrid.Columns.GridColumn colAd;
        private DevExpress.XtraGrid.Columns.GridColumn colMalzemeGrupId;
        private DevExpress.XtraGrid.Columns.GridColumn colMalzemeGrup;
        private DevExpress.XtraGrid.Columns.GridColumn colOlcuBirimiId;
        private DevExpress.XtraGrid.Columns.GridColumn colOlcuBırımı;
        private DevExpress.XtraGrid.Columns.GridColumn colstokMiktari;
        private DevExpress.XtraGrid.Columns.GridColumn colReceteBasliklari;
        private DevExpress.XtraGrid.Columns.GridColumn colReceteDetaylari;
    }
}