namespace SmartHRM.GUI
{
    partial class ContractForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle altStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSub = new System.Windows.Forms.Label();
            this.tsMain = new System.Windows.Forms.ToolStrip();
            this.tsbAdd = new System.Windows.Forms.ToolStripButton();
            this.tsbEdit = new System.Windows.Forms.ToolStripButton();
            this.tsbDelete = new System.Windows.Forms.ToolStripButton();
            this.tss1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbRefresh = new System.Windows.Forms.ToolStripButton();
            this.tsbExport = new System.Windows.Forms.ToolStripButton();
            this.tsbExpiring = new System.Windows.Forms.ToolStripButton();
            this.tss2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbPrint = new System.Windows.Forms.ToolStripButton();
            this.tsbSaveDoc = new System.Windows.Forms.ToolStripButton();
            this.tsbPreview = new System.Windows.Forms.ToolStripButton();
            this.txtSearch = new System.Windows.Forms.ToolStripTextBox();
            this.lblSearch = new System.Windows.Forms.ToolStripLabel();
            this.flpCards = new System.Windows.Forms.FlowLayoutPanel();
            this.cardTotal = new SmartHRM.GUI.KpiCard();
            this.cardActive = new SmartHRM.GUI.KpiCard();
            this.cardExpiring = new SmartHRM.GUI.KpiCard();
            this.cardEnded = new SmartHRM.GUI.KpiCard();
            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.dgvContracts = new System.Windows.Forms.DataGridView();
            this.wbPreview = new System.Windows.Forms.WebBrowser();
            this.pnlPreviewHead = new System.Windows.Forms.Panel();
            this.lblPreviewTitle = new System.Windows.Forms.Label();
            this.cboTemplate = new System.Windows.Forms.ComboBox();
            this.statusMain = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblHint = new System.Windows.Forms.ToolStripStatusLabel();
            this.pnlTop.SuspendLayout();
            this.tsMain.SuspendLayout();
            this.flpCards.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvContracts)).BeginInit();
            this.pnlPreviewHead.SuspendLayout();
            this.statusMain.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlTop
            //
            this.pnlTop.BackColor = System.Drawing.Color.White;
            this.pnlTop.Controls.Add(this.lblSub);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1200, 56);
            this.pnlTop.TabIndex = 0;
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblTitle.Location = new System.Drawing.Point(14, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Hợp đồng lao động";
            //
            // lblSub
            //
            this.lblSub.AutoSize = true;
            this.lblSub.ForeColor = System.Drawing.Color.Gray;
            this.lblSub.Location = new System.Drawing.Point(260, 22);
            this.lblSub.Name = "lblSub";
            this.lblSub.Text = "Chọn một hợp đồng để xem bản in sẵn bên phải";
            //
            // tsMain
            //
            this.tsMain.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tsMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.tsbAdd, this.tsbEdit, this.tsbDelete, this.tss1, this.tsbRefresh, this.tsbExport, this.tsbExpiring, this.tss2,
                this.tsbPrint, this.tsbSaveDoc, this.tsbPreview, this.txtSearch, this.lblSearch });
            this.tsMain.Name = "tsMain";
            this.tsMain.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.tsMain.TabIndex = 1;
            //
            // tsbAdd
            //
            this.tsbAdd.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAdd.Name = "tsbAdd";
            this.tsbAdd.Text = "＋ Thêm";
            this.tsbAdd.Click += new System.EventHandler(this.tsbAdd_Click);
            //
            // tsbEdit
            //
            this.tsbEdit.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbEdit.Name = "tsbEdit";
            this.tsbEdit.Text = "✎ Sửa";
            this.tsbEdit.Click += new System.EventHandler(this.tsbEdit_Click);
            //
            // tsbDelete
            //
            this.tsbDelete.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbDelete.Name = "tsbDelete";
            this.tsbDelete.Text = "🗑 Xóa";
            this.tsbDelete.Click += new System.EventHandler(this.tsbDelete_Click);
            //
            // tss1
            //
            this.tss1.Name = "tss1";
            //
            // tsbRefresh
            //
            this.tsbRefresh.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRefresh.Name = "tsbRefresh";
            this.tsbRefresh.Text = "⟳ Làm mới";
            this.tsbRefresh.Click += new System.EventHandler(this.tsbRefresh_Click);
            //
            // tsbExport
            //
            this.tsbExport.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbExport.Name = "tsbExport";
            this.tsbExport.Text = "📊 Xuất Excel";
            this.tsbExport.Click += new System.EventHandler(this.tsbExport_Click);
            //
            // tsbExpiring
            //
            this.tsbExpiring.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbExpiring.Name = "tsbExpiring";
            this.tsbExpiring.Text = "⚠ HĐ sắp hết hạn";
            this.tsbExpiring.Click += new System.EventHandler(this.tsbExpiring_Click);
            //
            // tss2
            //
            this.tss2.Name = "tss2";
            //
            // tsbPrint
            //
            this.tsbPrint.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbPrint.Name = "tsbPrint";
            this.tsbPrint.Text = "🖨 In hợp đồng";
            this.tsbPrint.Click += new System.EventHandler(this.tsbPrint_Click);
            //
            // tsbSaveDoc
            //
            this.tsbSaveDoc.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbSaveDoc.Name = "tsbSaveDoc";
            this.tsbSaveDoc.Text = "💾 Lưu file Word";
            this.tsbSaveDoc.Click += new System.EventHandler(this.tsbSaveDoc_Click);
            //
            // tsbPreview
            //
            this.tsbPreview.Checked = true;
            this.tsbPreview.CheckOnClick = true;
            this.tsbPreview.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsbPreview.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbPreview.Name = "tsbPreview";
            this.tsbPreview.Text = "👁 Xem trước hợp đồng";
            this.tsbPreview.CheckedChanged += new System.EventHandler(this.tsbPreview_CheckedChanged);
            //
            // txtSearch
            //
            this.txtSearch.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(200, 27);
            this.txtSearch.ToolTipText = "Lọc theo nhân viên, số hợp đồng, loại, trạng thái...";
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            //
            // lblSearch
            //
            this.lblSearch.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Text = "🔍 Tìm:";
            //
            // flpCards
            //
            this.flpCards.Controls.Add(this.cardTotal);
            this.flpCards.Controls.Add(this.cardActive);
            this.flpCards.Controls.Add(this.cardExpiring);
            this.flpCards.Controls.Add(this.cardEnded);
            this.flpCards.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpCards.Name = "flpCards";
            this.flpCards.Padding = new System.Windows.Forms.Padding(8, 8, 0, 0);
            this.flpCards.Size = new System.Drawing.Size(1200, 104);
            this.flpCards.TabIndex = 2;
            //
            // cardTotal
            //
            this.cardTotal.AccentColor = System.Drawing.Color.FromArgb(31, 78, 121);
            this.cardTotal.Margin = new System.Windows.Forms.Padding(0, 0, 12, 8);
            this.cardTotal.Name = "cardTotal";
            this.cardTotal.Size = new System.Drawing.Size(206, 88);
            this.cardTotal.TabIndex = 0;
            this.cardTotal.Title = "Tổng số hợp đồng";
            //
            // cardActive
            //
            this.cardActive.AccentColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.cardActive.Margin = new System.Windows.Forms.Padding(0, 0, 12, 8);
            this.cardActive.Name = "cardActive";
            this.cardActive.Size = new System.Drawing.Size(206, 88);
            this.cardActive.TabIndex = 1;
            this.cardActive.Title = "Đang hiệu lực";
            //
            // cardExpiring
            //
            this.cardExpiring.AccentColor = System.Drawing.Color.FromArgb(230, 126, 34);
            this.cardExpiring.Margin = new System.Windows.Forms.Padding(0, 0, 12, 8);
            this.cardExpiring.Name = "cardExpiring";
            this.cardExpiring.Size = new System.Drawing.Size(206, 88);
            this.cardExpiring.TabIndex = 2;
            this.cardExpiring.Title = "Sắp hết hạn";
            //
            // cardEnded
            //
            this.cardEnded.AccentColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.cardEnded.Margin = new System.Windows.Forms.Padding(0, 0, 12, 8);
            this.cardEnded.Name = "cardEnded";
            this.cardEnded.Size = new System.Drawing.Size(206, 88);
            this.cardEnded.TabIndex = 3;
            this.cardEnded.Title = "Hết hạn / chấm dứt";
            //
            // splitMain
            //
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.Name = "splitMain";
            this.splitMain.Panel1.Controls.Add(this.dgvContracts);
            this.splitMain.Panel2.Controls.Add(this.wbPreview);
            this.splitMain.Panel2.Controls.Add(this.pnlPreviewHead);
            this.splitMain.Size = new System.Drawing.Size(1200, 440);
            this.splitMain.SplitterDistance = 700;
            this.splitMain.TabIndex = 3;
            //
            // dgvContracts
            //
            this.dgvContracts.AllowUserToAddRows = false;
            this.dgvContracts.AllowUserToDeleteRows = false;
            this.dgvContracts.AllowUserToResizeRows = false;
            altStyle.BackColor = System.Drawing.Color.FromArgb(245, 248, 252);
            this.dgvContracts.AlternatingRowsDefaultCellStyle = altStyle;
            this.dgvContracts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.dgvContracts.BackgroundColor = System.Drawing.Color.White;
            this.dgvContracts.BorderStyle = System.Windows.Forms.BorderStyle.None;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(31, 78, 121);
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.White;
            headerStyle.SelectionBackColor = System.Drawing.Color.FromArgb(31, 78, 121);
            this.dgvContracts.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvContracts.ColumnHeadersHeight = 32;
            this.dgvContracts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvContracts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvContracts.EnableHeadersVisualStyles = false;
            this.dgvContracts.MultiSelect = false;
            this.dgvContracts.Name = "dgvContracts";
            this.dgvContracts.ReadOnly = true;
            this.dgvContracts.RowHeadersVisible = false;
            this.dgvContracts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvContracts.TabIndex = 0;
            this.dgvContracts.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvContracts_CellDoubleClick);
            this.dgvContracts.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvContracts_CellFormatting);
            this.dgvContracts.SelectionChanged += new System.EventHandler(this.dgvContracts_SelectionChanged);
            this.dgvContracts.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvContracts_KeyDown);
            //
            // pnlPreviewHead
            //
            this.pnlPreviewHead.BackColor = System.Drawing.Color.FromArgb(236, 242, 249);
            this.pnlPreviewHead.Controls.Add(this.cboTemplate);
            this.pnlPreviewHead.Controls.Add(this.lblPreviewTitle);
            this.pnlPreviewHead.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlPreviewHead.Name = "pnlPreviewHead";
            this.pnlPreviewHead.Size = new System.Drawing.Size(496, 34);
            this.pnlPreviewHead.TabIndex = 1;
            //
            // lblPreviewTitle
            //
            this.lblPreviewTitle.AutoSize = true;
            this.lblPreviewTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPreviewTitle.Location = new System.Drawing.Point(8, 8);
            this.lblPreviewTitle.Name = "lblPreviewTitle";
            this.lblPreviewTitle.Text = "Xem trước hợp đồng  |  Mẫu:";
            //
            // cboTemplate
            //
            this.cboTemplate.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.cboTemplate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTemplate.FormattingEnabled = true;
            this.cboTemplate.Location = new System.Drawing.Point(196, 5);
            this.cboTemplate.Name = "cboTemplate";
            this.cboTemplate.Size = new System.Drawing.Size(292, 25);
            this.cboTemplate.TabIndex = 0;
            this.cboTemplate.SelectedIndexChanged += new System.EventHandler(this.cboTemplate_SelectedIndexChanged);
            //
            // wbPreview
            //
            this.wbPreview.AllowWebBrowserDrop = false;
            this.wbPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.wbPreview.IsWebBrowserContextMenuEnabled = false;
            this.wbPreview.MinimumSize = new System.Drawing.Size(20, 20);
            this.wbPreview.Name = "wbPreview";
            this.wbPreview.ScriptErrorsSuppressed = true;
            this.wbPreview.TabIndex = 0;
            //
            // statusMain
            //
            this.statusMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.lblStatus, this.lblHint });
            this.statusMain.Name = "statusMain";
            this.statusMain.TabIndex = 4;
            //
            // lblStatus
            //
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Text = "";
            //
            // lblHint
            //
            this.lblHint.ForeColor = System.Drawing.Color.Gray;
            this.lblHint.Name = "lblHint";
            this.lblHint.Spring = true;
            this.lblHint.Text = "Đỏ nhạt: hết hạn   |   Cam nhạt: sắp hết hạn   |   Xám: chấm dứt";
            this.lblHint.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // ContractForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.splitMain);
            this.Controls.Add(this.flpCards);
            this.Controls.Add(this.tsMain);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.statusMain);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "ContractForm";
            this.Text = "Hợp đồng lao động";
            this.Load += new System.EventHandler(this.ContractForm_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.tsMain.ResumeLayout(false);
            this.tsMain.PerformLayout();
            this.flpCards.ResumeLayout(false);
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvContracts)).EndInit();
            this.pnlPreviewHead.ResumeLayout(false);
            this.pnlPreviewHead.PerformLayout();
            this.statusMain.ResumeLayout(false);
            this.statusMain.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.ToolStrip tsMain;
        private System.Windows.Forms.ToolStripButton tsbAdd;
        private System.Windows.Forms.ToolStripButton tsbEdit;
        private System.Windows.Forms.ToolStripButton tsbDelete;
        private System.Windows.Forms.ToolStripSeparator tss1;
        private System.Windows.Forms.ToolStripButton tsbRefresh;
        private System.Windows.Forms.ToolStripButton tsbExport;
        private System.Windows.Forms.ToolStripButton tsbExpiring;
        private System.Windows.Forms.ToolStripSeparator tss2;
        private System.Windows.Forms.ToolStripButton tsbPrint;
        private System.Windows.Forms.ToolStripButton tsbSaveDoc;
        private System.Windows.Forms.ToolStripButton tsbPreview;
        private System.Windows.Forms.ToolStripTextBox txtSearch;
        private System.Windows.Forms.ToolStripLabel lblSearch;
        private System.Windows.Forms.FlowLayoutPanel flpCards;
        private SmartHRM.GUI.KpiCard cardTotal;
        private SmartHRM.GUI.KpiCard cardActive;
        private SmartHRM.GUI.KpiCard cardExpiring;
        private SmartHRM.GUI.KpiCard cardEnded;
        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.DataGridView dgvContracts;
        private System.Windows.Forms.WebBrowser wbPreview;
        private System.Windows.Forms.Panel pnlPreviewHead;
        private System.Windows.Forms.Label lblPreviewTitle;
        private System.Windows.Forms.ComboBox cboTemplate;
        private System.Windows.Forms.StatusStrip statusMain;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.ToolStripStatusLabel lblHint;
    }
}