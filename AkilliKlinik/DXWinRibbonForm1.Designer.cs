namespace AkilliKlinik
{
    partial class DXWinRibbonForm1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            ribbonControl1 = new DevExpress.XtraBars.Ribbon.RibbonControl();
            ribbonPage1 = new DevExpress.XtraBars.Ribbon.RibbonPage();
            ribbonPageGroup1 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();

            ((System.ComponentModel.ISupportInitialize)(ribbonControl1)).BeginInit();

            SuspendLayout();
            ribbonControl1.ExpandCollapseItem.Id = 0;
            ribbonControl1.Items.AddRange(new DevExpress.XtraBars.BarItem[]
            {
                ribbonControl1.ExpandCollapseItem
            });
            ribbonControl1.Location = new System.Drawing.Point(0, 0);
            ribbonControl1.MaxItemId = 1;
            ribbonControl1.Name = "ribbonControl1";
            ribbonControl1.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[]
            {
                ribbonPage1
            });
            ribbonControl1.Size = new System.Drawing.Size(758, 144);
            ribbonPage1.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[]
            {
                ribbonPageGroup1
            });
            ribbonPage1.Name = "ribbonPage1";
            ribbonPage1.Text = "Klinik Yönetimi";
            ribbonPageGroup1.Name = "ribbonPageGroup1";
            ribbonPageGroup1.Text = "Genel";

            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1150, 720);
            Controls.Add(ribbonControl1);
            Name = "DXWinRibbonForm1";
            Ribbon = ribbonControl1;
            Text = "Akıllı Klinik & Randevu / Reçete Asistanı";
            ((System.ComponentModel.ISupportInitialize)(ribbonControl1)).EndInit();

            ResumeLayout(false);
        }

        private DevExpress.XtraBars.Ribbon.RibbonControl ribbonControl1;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPage1;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup1;
    }
}