using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SmartHRM.BUS;
using SmartHRM.DTO;

namespace SmartHRM.GUI
{
    /// <summary>
    /// Màn hình Hợp đồng lao động có khung xem trước (giống Bảng lương): danh sách bên trái, bản hợp đồng đã điền sẵn
    /// dữ liệu nhân viên bên phải theo mẫu được chọn; in hoặc lưu thành file Word ngay tại màn hình.
    /// </summary>
    public partial class ContractForm : Form
    {
        readonly ContractBUS bus = new ContractBUS();
        List<ContractDTO> items = new List<ContractDTO>();
        Dictionary<int, ContractDTO> byId = new Dictionary<int, ContractDTO>();
        Dictionary<int, string> employeeNames = new Dictionary<int, string>();
        DataTable table;
        bool loading;
        string previewHtml;
        string shownKey;                       // "id|mẫu" của bản đang hiển thị (tránh vẽ lại khi không đổi)
        List<ContractTemplateInfo> templates = new List<ContractTemplateInfo>();

        public ContractForm()
        {
            InitializeComponent();
        }

        // ------------------------------------------------------------ nạp dữ liệu
        void ContractForm_Load(object sender, EventArgs e)
        {
            bool add = Session.Can(Const.M_CONTRACT, "add"), edit = Session.Can(Const.M_CONTRACT, "edit"), del = Session.Can(Const.M_CONTRACT, "delete");
            tsbAdd.Visible = add; tsbEdit.Visible = edit; tsbDelete.Visible = del;
            Reload();
        }

        public void Reload()
        {
            try
            {
                items = bus.GetAll();
                employeeNames = Ui.Lookup("employees|id|CONCAT(code,' - ',full_name)", false).Rows.Cast<DataRow>()
                    .ToDictionary(r => Convert.ToInt32(r["id"]), r => Convert.ToString(r["text"]));
            }
            catch (Exception ex) { Ui.Error(ex); items = new List<ContractDTO>(); }
            byId = items.ToDictionary(i => i.Id);
            Rebind();
            UpdateCards();
        }

        int WarnDays { get { return AppSettings.GetInt("ContractWarnDays", 30); } }

        bool IsExpiring(ContractDTO c)
        {
            return c.Status == "Hiệu lực" && c.EndDate.HasValue && c.EndDate.Value.Date >= DateTime.Today && c.EndDate.Value.Date <= DateTime.Today.AddDays(WarnDays);
        }

        void UpdateCards()
        {
            cardTotal.Value = items.Count.ToString("N0"); cardTotal.Hint = "hợp đồng đã lập";
            int active = items.Count(c => c.Status == "Hiệu lực");
            cardActive.Value = active.ToString("N0"); cardActive.Hint = "đang có hiệu lực";
            cardExpiring.Value = items.Count(IsExpiring).ToString("N0"); cardExpiring.Hint = "trong " + WarnDays + " ngày tới";
            cardEnded.Value = items.Count(c => c.Status == "Hết hạn" || c.Status == "Chấm dứt").ToString("N0"); cardEnded.Hint = "cần xử lý / lưu trữ";
        }

        void Rebind()
        {
            loading = true;
            int? keep = SelectedId();
            var dt = new DataTable();
            dt.Columns.Add("__id", typeof(int));
            dt.Columns.Add("Nhân viên", typeof(string));
            dt.Columns.Add("Số hợp đồng", typeof(string));
            dt.Columns.Add("Loại hợp đồng", typeof(string));
            dt.Columns.Add("Ngày bắt đầu", typeof(DateTime));
            dt.Columns.Add("Ngày kết thúc", typeof(DateTime));
            dt.Columns.Add("Lương theo HĐ", typeof(decimal));
            dt.Columns.Add("Trạng thái", typeof(string));
            dt.Columns.Add("Ghi chú", typeof(string));
            string q = (txtSearch.Text ?? "").Trim().ToLowerInvariant();
            foreach (var c in items)
            {
                string emp = c.EmployeeId.HasValue && employeeNames.ContainsKey(c.EmployeeId.Value) ? employeeNames[c.EmployeeId.Value] : "";
                if (q.Length > 0 && !(emp + "\t" + c.ContractNo + "\t" + c.Type + "\t" + c.Status + "\t" + c.Note).ToLowerInvariant().Contains(q)) continue;
                dt.Rows.Add(c.Id, emp, c.ContractNo, c.Type,
                    c.StartDate.HasValue ? (object)c.StartDate.Value : DBNull.Value,
                    c.EndDate.HasValue ? (object)c.EndDate.Value : DBNull.Value,
                    c.Salary, c.Status, c.Note);
            }
            table = dt;
            dgvContracts.DataSource = dt;
            dgvContracts.Columns["__id"].Visible = false;
            Ui.FormatGrid(dgvContracts);
            lblStatus.Text = dt.Rows.Count == items.Count ? items.Count.ToString("N0") + " hợp đồng"
                                                          : dt.Rows.Count.ToString("N0") + " / " + items.Count.ToString("N0") + " hợp đồng (đang lọc)";
            if (keep.HasValue)
                foreach (DataGridViewRow r in dgvContracts.Rows)
                    if (Convert.ToInt32(r.Cells["__id"].Value) == keep.Value) { SelectRow(r.Index); break; }
            loading = false;
            shownKey = null;
            ShowPreview();
        }

        void SelectRow(int index)
        {
            if (index < 0 || index >= dgvContracts.Rows.Count) return;
            var first = dgvContracts.Columns.Cast<DataGridViewColumn>().First(c => c.Visible);
            dgvContracts.CurrentCell = dgvContracts.Rows[index].Cells[first.Index];
            dgvContracts.Rows[index].Selected = true;
        }

        int? SelectedId()
        {
            if (dgvContracts.CurrentRow == null || table == null) return null;
            var v = dgvContracts.CurrentRow.Cells["__id"].Value;
            return v == null || v == DBNull.Value ? (int?)null : Convert.ToInt32(v);
        }

        ContractDTO Selected()
        {
            var id = SelectedId();
            ContractDTO c;
            return id.HasValue && byId.TryGetValue(id.Value, out c) ? c : null;
        }

        // ------------------------------------------------------------ màu dòng theo trạng thái
        void dgvContracts_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || table == null) return;
            var v = dgvContracts.Rows[e.RowIndex].Cells["__id"].Value;
            ContractDTO c;
            if (v == null || v == DBNull.Value || !byId.TryGetValue(Convert.ToInt32(v), out c)) return;
            if (dgvContracts.Rows[e.RowIndex].Selected) return;
            if (c.Status == "Hết hạn") e.CellStyle.BackColor = Color.FromArgb(255, 226, 226);
            else if (c.Status == "Chấm dứt") e.CellStyle.BackColor = Color.FromArgb(232, 232, 232);
            else if (IsExpiring(c)) e.CellStyle.BackColor = Color.FromArgb(255, 240, 214);
        }

        // ------------------------------------------------------------ khung xem trước
        void dgvContracts_SelectionChanged(object sender, EventArgs e)
        {
            if (!loading) ShowPreview();
        }

        void cboTemplate_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!loading) { shownKey = null; ShowPreview(); }
        }

        static string Msg(string text, bool error)
        {
            return "<html><body style='font-family:Segoe UI;color:" + (error ? "#b00" : "#888") + ";padding:30px'>" + System.Net.WebUtility.HtmlEncode(text) + "</body></html>";
        }

        ContractTemplateInfo CurrentTemplate()
        {
            return cboTemplate.SelectedItem as ContractTemplateInfo;
        }

        void ShowPreview()
        {
            if (splitMain.Panel2Collapsed) return;
            var c = Selected();
            previewHtml = null;
            if (c == null)
            {
                FillTemplates(null);
                wbPreview.DocumentText = Msg("Chọn một hợp đồng để xem bản in.", false);
                shownKey = null;
                return;
            }
            FillTemplates(c.Type);
            var tpl = CurrentTemplate();
            if (tpl == null) { wbPreview.DocumentText = Msg("Chưa có mẫu hợp đồng cho loại \"" + c.Type + "\".", true); return; }
            string key = c.Id + "|" + tpl.Name + "|" + c.ContractNo + "|" + c.Type + "|" + c.Salary + "|" + c.StartDate + "|" + c.EndDate;
            if (key == shownKey) return;
            try
            {
                previewHtml = ContractDocument.Build(c, tpl);
                wbPreview.DocumentText = previewHtml;
                shownKey = key;
            }
            catch (Exception ex) { wbPreview.DocumentText = Msg(Ui.Describe(ex), true); shownKey = null; }
        }

        string filledForType;
        /// <summary>Nạp danh sách mẫu phù hợp với loại hợp đồng; giữ lại mẫu người dùng đang chọn nếu còn phù hợp.</summary>
        void FillTemplates(string type)
        {
            string key = type ?? "";
            if (filledForType == key && cboTemplate.Items.Count > 0) return;
            var keepName = CurrentTemplate() == null ? null : CurrentTemplate().Name;
            bool was = loading; loading = true;
            cboTemplate.Items.Clear();
            templates = type == null ? new List<ContractTemplateInfo>() : ContractDocument.TemplatesFor(type);
            foreach (var t in templates) cboTemplate.Items.Add(t);
            if (templates.Count > 0)
            {
                int idx = keepName == null ? 0 : templates.FindIndex(t => t.Name == keepName);
                cboTemplate.SelectedIndex = idx >= 0 ? idx : 0;
            }
            filledForType = key;
            loading = was;
        }

        void tsbPreview_CheckedChanged(object sender, EventArgs e)
        {
            splitMain.Panel2Collapsed = !tsbPreview.Checked;
            if (tsbPreview.Checked) { shownKey = null; ShowPreview(); }
        }

        void dgvContracts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (tsbEdit.Visible) tsbEdit_Click(sender, e);
            else if (!tsbPreview.Checked) tsbPreview.Checked = true;
        }

        void dgvContracts_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete) { e.Handled = true; tsbDelete_Click(sender, e); }
            else if (e.KeyCode == Keys.Enter) { e.Handled = true; e.SuppressKeyPress = true; tsbEdit_Click(sender, e); }
        }

        // ------------------------------------------------------------ in / lưu file Word
        bool EnsurePreview()
        {
            var c = Selected();
            if (c == null) { Ui.Warn("Hãy chọn một hợp đồng."); return false; }
            if (splitMain.Panel2Collapsed) tsbPreview.Checked = true;
            shownKey = null; ShowPreview();
            if (previewHtml == null) { Ui.Warn("Không có bản hợp đồng để in. Kiểm tra mẫu hợp đồng và dữ liệu nhân viên."); return false; }
            return true;
        }

        void tsbPrint_Click(object sender, EventArgs e)
        {
            if (!EnsurePreview()) return;
            try
            {
                wbPreview.ShowPrintPreviewDialog();
                AuditBUS.Log("In hợp đồng", Const.M_CONTRACT, Selected().ContractNo + " - mẫu " + CurrentTemplate().Name);
            }
            catch (Exception ex) { Ui.Error(ex); }
        }

        void tsbSaveDoc_Click(object sender, EventArgs e)
        {
            if (!EnsurePreview()) return;
            var c = Selected();
            using (var d = new SaveFileDialog
            {
                Filter = "Tài liệu Word (*.doc)|*.doc|Trang web (*.html)|*.html",
                FileName = "HopDong_" + c.ContractNo + ".doc"
            })
            {
                if (d.ShowDialog() != DialogResult.OK) return;
                try
                {
                    File.WriteAllText(d.FileName, previewHtml, new UTF8Encoding(true));        // Word mở được file HTML đặt đuôi .doc
                    AuditBUS.Log("Xuất hợp đồng", Const.M_CONTRACT, c.ContractNo + " → " + d.FileName);
                    if (Ui.Confirm("Đã lưu hợp đồng:\n" + d.FileName + "\n\nMở file ngay?")) System.Diagnostics.Process.Start(d.FileName);
                }
                catch (Exception ex) { Ui.Error(ex); }
            }
        }

        // ------------------------------------------------------------ thêm / sửa / xóa
        void tsbAdd_Click(object sender, EventArgs e)
        {
            try { Editor(bus.CreateNew()); } catch (Exception ex) { Ui.Error(ex); }
        }

        void tsbEdit_Click(object sender, EventArgs e)
        {
            if (!tsbEdit.Visible) return;
            var c = Selected();
            if (c == null) { Ui.Warn("Hãy chọn một hợp đồng cần sửa."); return; }
            Editor((ContractDTO)Ui.CloneObject(c));
        }

        void tsbDelete_Click(object sender, EventArgs e)
        {
            if (!tsbDelete.Visible) return;
            var c = Selected();
            if (c == null) { Ui.Warn("Hãy chọn một hợp đồng cần xóa."); return; }
            if (!Ui.Confirm("Bạn có chắc muốn xóa hợp đồng " + c.ContractNo + "?")) return;
            try { bus.Delete(c); Reload(); } catch (Exception ex) { Ui.Error(ex); }
        }

        void Editor(ContractDTO work)
        {
            while (true)
            {
                using (var dlg = new EntityEditForm(work, "Hợp đồng lao động"))
                    if (dlg.ShowDialog(this) != DialogResult.OK) return;
                try { bus.Save(work); break; }
                catch (Exception ex) { Ui.Error(ex); }       // mở lại hộp thoại để người dùng sửa tiếp
            }
            Reload();
        }

        void tsbRefresh_Click(object sender, EventArgs e) { Reload(); }

        void txtSearch_TextChanged(object sender, EventArgs e) { Rebind(); }

        void tsbExport_Click(object sender, EventArgs e)
        {
            if (table == null || table.Rows.Count == 0) { Ui.Warn("Không có dữ liệu để xuất."); return; }
            Ui.ExportTable(table, "Hợp đồng lao động");
        }

        void tsbExpiring_Click(object sender, EventArgs e)
        {
            try
            {
                var dt = bus.GetExpiring();
                dt.Columns["contract_no"].ColumnName = "Số HĐ"; dt.Columns["code"].ColumnName = "Mã NV"; dt.Columns["full_name"].ColumnName = "Họ tên";
                dt.Columns["type"].ColumnName = "Loại HĐ"; dt.Columns["end_date"].ColumnName = "Ngày hết hạn"; dt.Columns["days_left"].ColumnName = "Còn (ngày)";
                using (var f = new Form { Text = "Hợp đồng sắp hết hạn", Size = new Size(760, 420), StartPosition = FormStartPosition.CenterParent, Font = Font })
                {
                    var g = Ui.NewGrid(); g.DataSource = dt; Ui.FormatGrid(g);
                    f.Controls.Add(g);
                    f.ShowDialog(this);
                }
            }
            catch (Exception ex) { Ui.Error(ex); }
        }
    }
}