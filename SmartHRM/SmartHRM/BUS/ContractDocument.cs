using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using SmartHRM.DAL;
using SmartHRM.DTO;

namespace SmartHRM.BUS
{
    /// <summary>Đọc số tiền bằng chữ tiếng Việt, dùng trong hợp đồng (ví dụ: 15.000.000 → "Mười lăm triệu đồng chẵn").</summary>
    public static class VietnameseNumber
    {
        static readonly string[] Digits = { "không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín" };
        static readonly string[] Units = { "", " nghìn", " triệu", " tỷ", " nghìn tỷ", " triệu tỷ" };

        static string Triple(int n, bool full)
        {
            int h = n / 100, t = (n % 100) / 10, u = n % 10;
            var sb = new StringBuilder();
            if (full || h > 0) sb.Append(Digits[h]).Append(" trăm");
            if (t > 1)
            {
                sb.Append(' ').Append(Digits[t]).Append(" mươi");
                if (u == 1) sb.Append(" mốt");
                else if (u == 4) sb.Append(" tư");
                else if (u == 5) sb.Append(" lăm");
                else if (u > 0) sb.Append(' ').Append(Digits[u]);
            }
            else if (t == 1)
            {
                sb.Append(" mười");
                if (u == 5) sb.Append(" lăm");
                else if (u > 0) sb.Append(' ').Append(Digits[u]);
            }
            else if (u > 0)
            {
                if (full || h > 0) sb.Append(" linh");
                sb.Append(' ').Append(Digits[u]);
            }
            return sb.ToString().Trim();
        }

        public static string ToWords(long n)
        {
            if (n <= 0) return "không";
            var groups = new List<int>();
            while (n > 0) { groups.Add((int)(n % 1000)); n /= 1000; }
            var sb = new StringBuilder();
            for (int i = groups.Count - 1; i >= 0; i--)
            {
                if (groups[i] == 0) continue;
                bool leading = sb.Length == 0;
                sb.Append(leading ? "" : " ").Append(Triple(groups[i], !leading)).Append(i < Units.Length ? Units[i] : "");
            }
            return sb.ToString().Trim();
        }

        public static string MoneyToWords(decimal amount)
        {
            var w = ToWords((long)Math.Round(amount, 0));
            return char.ToUpper(w[0]) + w.Substring(1) + " đồng chẵn";
        }
    }

    /// <summary>Một mẫu hợp đồng (HTML có biến dạng {{HO_TEN}}) và các loại hợp đồng mà mẫu áp dụng.</summary>
    public class ContractTemplateInfo
    {
        public string Name;
        public string[] Types = { "Tất cả" };
        public string Html;
        public bool IsBuiltIn;

        public bool AppliesTo(string contractType)
        {
            return Types.Any(t => string.Equals(t.Trim(), "Tất cả", StringComparison.OrdinalIgnoreCase) ||
                                  string.Equals(t.Trim(), contractType, StringComparison.OrdinalIgnoreCase));
        }
        public override string ToString() { return Name; }
    }

    /// <summary>
    /// Bảng mẫu hợp đồng lao động và bộ điền dữ liệu. Có 2 mẫu dựng sẵn; có thể thêm mẫu riêng bằng cách đặt file .html vào thư mục
    /// "Templates" cạnh file chạy (dòng đầu của file: &lt;!--name=Tên mẫu;types=Thử việc,1 năm--&gt;).
    /// </summary>
    public static class ContractDocument
    {
        static readonly CultureInfo VN = new CultureInfo("vi-VN");
        static readonly Regex VarRx = new Regex(@"\{\{([A-Z_]+)\}\}", RegexOptions.Compiled);

        public const string VariablesHelp =
            "HỢP ĐỒNG: {{SO_HD}} {{LOAI_HD}} {{TIEU_DE}} {{THOI_HAN}} {{NGAY_BD}} {{NGAY_KT}} {{LUONG}} {{LUONG_CHU}} {{LUONG_LABEL}} {{PHU_CAP}} {{GHI_CHU}} {{DIEU_BAO_HIEM}}\r\n" +
            "NGƯỜI LAO ĐỘNG: {{HO_TEN}} {{MA_NV}} {{GIOI_TINH}} {{NGAY_SINH}} {{CCCD}} {{DIA_CHI}} {{DIEN_THOAI}} {{EMAIL}} {{MA_SO_THUE}} {{SO_TK}} {{NGAN_HANG}} {{CHUC_VU}} {{PHONG_BAN}}\r\n" +
            "CÔNG TY (Tham số hệ thống: CompanyName, CompanyAddress, CompanyPhone, CompanyTaxCode, CompanyRepresentative, CompanyRepresentativeTitle): " +
            "{{TEN_CONG_TY}} {{DIA_CHI_CONG_TY}} {{DIEN_THOAI_CONG_TY}} {{MST_CONG_TY}} {{DAI_DIEN}} {{CHUC_VU_DAI_DIEN}}\r\n" +
            "NGÀY LẬP: {{NGAY_LAP}}";

        // ------------------------------------------------------------------ mẫu dựng sẵn
        const string FullBody = @"
<p class='center'><b>CỘNG HÒA XÃ HỘI CHỦ NGHĨA VIỆT NAM</b><br/><b>Độc lập – Tự do – Hạnh phúc</b><br/>— — — — —</p>
<h1>{{TIEU_DE}}</h1>
<p class='center'><i>Số: {{SO_HD}}</i></p>
<p class='center'><i>Căn cứ Bộ luật Lao động số 45/2019/QH14 và các văn bản hướng dẫn thi hành;</i></p>
<p>Hôm nay, {{NGAY_LAP}}, tại {{DIA_CHI_CONG_TY}}, chúng tôi gồm:</p>
<p><b>BÊN A – NGƯỜI SỬ DỤNG LAO ĐỘNG:</b> {{TEN_CONG_TY}}</p>
<p>Địa chỉ: {{DIA_CHI_CONG_TY}} &nbsp;&nbsp; Điện thoại: {{DIEN_THOAI_CONG_TY}} &nbsp;&nbsp; Mã số thuế: {{MST_CONG_TY}}</p>
<p>Đại diện: Ông/Bà <b>{{DAI_DIEN}}</b> &nbsp;&nbsp; Chức vụ: {{CHUC_VU_DAI_DIEN}}</p>
<p><b>BÊN B – NGƯỜI LAO ĐỘNG:</b> Ông/Bà <b>{{HO_TEN}}</b> &nbsp;&nbsp; Mã nhân viên: {{MA_NV}}</p>
<p>Giới tính: {{GIOI_TINH}} &nbsp;&nbsp; Ngày sinh: {{NGAY_SINH}} &nbsp;&nbsp; Căn cước công dân số: {{CCCD}}</p>
<p>Nơi cư trú: {{DIA_CHI}}</p>
<p>Điện thoại: {{DIEN_THOAI}} &nbsp;&nbsp; Email: {{EMAIL}} &nbsp;&nbsp; Mã số thuế cá nhân: {{MA_SO_THUE}}</p>
<p>Tài khoản nhận lương: {{SO_TK}} {{NGAN_HANG}}</p>
<p>Hai bên thỏa thuận ký kết hợp đồng và cam kết thực hiện đúng các điều khoản sau:</p>
<h2>Điều 1. Thời hạn và công việc</h2>
<p>1. Loại hợp đồng: {{LOAI_HD}}. Thời hạn: {{THOI_HAN}}.</p>
<p>2. Chức danh chuyên môn: {{CHUC_VU}}; bộ phận công tác: {{PHONG_BAN}}.</p>
<p>3. Địa điểm làm việc: {{DIA_CHI_CONG_TY}} hoặc địa điểm khác theo sự phân công hợp lý của Bên A.</p>
<p>4. Công việc phải làm: theo bản mô tả công việc của chức danh và sự phân công của người quản lý trực tiếp.</p>
<h2>Điều 2. Chế độ làm việc</h2>
<p>1. Thời giờ làm việc: 08 giờ/ngày, từ thứ Hai đến thứ Sáu (ca hành chính 08:00 – 17:00, nghỉ trưa 60 phút) hoặc theo ca làm việc được phân công; tối đa 48 giờ/tuần.</p>
<p>2. Làm thêm giờ chỉ thực hiện khi có đề nghị được duyệt và được thanh toán theo quy định của pháp luật.</p>
<p>3. Được nghỉ hằng tuần, nghỉ lễ, tết, nghỉ phép năm và nghỉ việc riêng theo Bộ luật Lao động và quy chế của Bên A.</p>
<p>4. Được Bên A trang bị phương tiện, công cụ cần thiết để làm việc và bảo hộ lao động nếu công việc yêu cầu.</p>
<h2>Điều 3. Tiền lương và phụ cấp</h2>
<p>1. {{LUONG_LABEL}}: <b>{{LUONG}}</b> đồng/tháng (bằng chữ: <i>{{LUONG_CHU}}</i>).</p>
<p>2. Phụ cấp chức vụ: {{PHU_CAP}} đồng/tháng (nếu có).</p>
<p>3. Hình thức trả lương: chuyển khoản vào tài khoản của Bên B; kỳ trả lương hằng tháng.</p>
<p>4. Chế độ nâng lương: theo quy chế lương, kết quả đánh giá hiệu suất và tình hình hoạt động của Bên A.</p>
<h2>Điều 4. Bảo hiểm và phúc lợi</h2>
<p>{{DIEU_BAO_HIEM}}</p>
<h2>Điều 5. Đào tạo, bảo mật thông tin</h2>
<p>1. Bên B được tham gia các khóa đào tạo, bồi dưỡng nâng cao trình độ, kỹ năng nghề theo kế hoạch của Bên A.</p>
<p>2. Bên B có nghĩa vụ giữ bí mật thông tin kinh doanh, dữ liệu khách hàng và dữ liệu cá nhân của người lao động khác mà mình tiếp cận trong quá trình làm việc.</p>
<h2>Điều 6. Quyền, nghĩa vụ và chấm dứt hợp đồng</h2>
<p>1. Quyền và nghĩa vụ của mỗi bên thực hiện theo Bộ luật Lao động, nội quy lao động và quy chế của Bên A.</p>
<p>2. Việc sửa đổi, bổ sung, chấm dứt hợp đồng thực hiện theo quy định của pháp luật; bên muốn chấm dứt phải báo trước theo thời hạn luật định.</p>
<p>3. Ghi chú thêm: {{GHI_CHU}}</p>
<h2>Điều 7. Điều khoản chung</h2>
<p>Hợp đồng được lập thành 02 bản có giá trị pháp lý như nhau, mỗi bên giữ 01 bản và có hiệu lực kể từ ngày {{NGAY_BD}}.</p>
<table style='margin-top:18px'><tr>
<td class='center' style='width:50%'><b>ĐẠI DIỆN BÊN A</b><br/><i>(Ký, ghi rõ họ tên, đóng dấu)</i><br/><br/><br/><br/><b>{{DAI_DIEN}}</b></td>
<td class='center' style='width:50%'><b>NGƯỜI LAO ĐỘNG</b><br/><i>(Ký, ghi rõ họ tên)</i><br/><br/><br/><br/><b>{{HO_TEN}}</b></td>
</tr></table>";

        const string ShortBody = @"
<p class='center'><b>CỘNG HÒA XÃ HỘI CHỦ NGHĨA VIỆT NAM</b><br/><b>Độc lập – Tự do – Hạnh phúc</b></p>
<h1>{{TIEU_DE}}</h1>
<p class='center'><i>Số: {{SO_HD}}</i></p>
<p><b>Bên A:</b> {{TEN_CONG_TY}} – {{DIA_CHI_CONG_TY}} – Đại diện: {{DAI_DIEN}}, {{CHUC_VU_DAI_DIEN}}.</p>
<p><b>Bên B:</b> {{HO_TEN}} (Mã NV: {{MA_NV}}) – Sinh ngày {{NGAY_SINH}} – CCCD: {{CCCD}} – Cư trú: {{DIA_CHI}}.</p>
<p><b>1. Thời hạn:</b> {{LOAI_HD}} – {{THOI_HAN}}.</p>
<p><b>2. Công việc:</b> chức danh {{CHUC_VU}}, bộ phận {{PHONG_BAN}}, làm việc tại {{DIA_CHI_CONG_TY}}.</p>
<p><b>3. {{LUONG_LABEL}}:</b> {{LUONG}} đồng/tháng (bằng chữ: <i>{{LUONG_CHU}}</i>); phụ cấp chức vụ: {{PHU_CAP}} đồng/tháng; trả lương chuyển khoản hằng tháng.</p>
<p><b>4. Thời giờ làm việc:</b> 08 giờ/ngày, thứ Hai đến thứ Sáu; nghỉ phép, lễ, tết theo Bộ luật Lao động.</p>
<p><b>5. Bảo hiểm:</b> {{DIEU_BAO_HIEM}}</p>
<p><b>6. Điều khoản chung:</b> hợp đồng lập thành 02 bản, mỗi bên giữ 01 bản, có hiệu lực từ ngày {{NGAY_BD}}. Các nội dung khác thực hiện theo Bộ luật Lao động và nội quy lao động của Bên A. Ghi chú: {{GHI_CHU}}</p>
<table style='margin-top:18px'><tr>
<td class='center' style='width:50%'><b>ĐẠI DIỆN BÊN A</b><br/><i>(Ký, đóng dấu)</i><br/><br/><br/><br/><b>{{DAI_DIEN}}</b></td>
<td class='center' style='width:50%'><b>NGƯỜI LAO ĐỘNG</b><br/><i>(Ký, ghi rõ họ tên)</i><br/><br/><br/><br/><b>{{HO_TEN}}</b></td>
</tr></table>";

        static IEnumerable<ContractTemplateInfo> BuiltIn()
        {
            yield return new ContractTemplateInfo { Name = "Mẫu đầy đủ (theo Bộ luật Lao động 2019)", Html = FullBody, IsBuiltIn = true };
            yield return new ContractTemplateInfo { Name = "Mẫu rút gọn (1 trang)", Html = ShortBody, IsBuiltIn = true };
        }

        /// <summary>Mẫu thêm từ thư mục "Templates" cạnh file chạy (nếu có).</summary>
        static IEnumerable<ContractTemplateInfo> FromFiles()
        {
            var list = new List<ContractTemplateInfo>();
            try
            {
                var dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Templates");
                if (!Directory.Exists(dir)) return list;
                foreach (var f in Directory.GetFiles(dir, "*.html").OrderBy(x => x))
                {
                    var html = File.ReadAllText(f, Encoding.UTF8);
                    var t = new ContractTemplateInfo { Name = Path.GetFileNameWithoutExtension(f), Html = html };
                    var m = Regex.Match(html, @"^\s*<!--\s*name\s*=\s*(.*?)\s*;\s*types\s*=\s*(.*?)\s*-->", RegexOptions.IgnoreCase);
                    if (m.Success)
                    {
                        if (m.Groups[1].Value.Length > 0) t.Name = m.Groups[1].Value;
                        t.Types = m.Groups[2].Value.Split(',').Select(x => x.Trim()).Where(x => x.Length > 0).ToArray();
                        if (t.Types.Length == 0) t.Types = new[] { "Tất cả" };
                    }
                    list.Add(t);
                }
            }
            catch { /* mẫu hỏng thì bỏ qua, vẫn còn mẫu dựng sẵn */ }
            return list;
        }

        /// <summary>Các mẫu phù hợp với loại hợp đồng (mẫu tự thêm xếp sau mẫu dựng sẵn).</summary>
        public static List<ContractTemplateInfo> TemplatesFor(string contractType)
        {
            return BuiltIn().Concat(FromFiles()).Where(t => t.AppliesTo(contractType)).ToList();
        }

        // ------------------------------------------------------------------ điền dữ liệu
        public static string Build(ContractDTO c, ContractTemplateInfo tpl)
        {
            var emp = c.EmployeeId.HasValue ? new EmployeeDAL().GetById(c.EmployeeId.Value) : null;
            if (emp == null) throw new ValidationException("Không tìm thấy nhân viên của hợp đồng.");
            var dept = emp.DepartmentId.HasValue ? new DepartmentDAL().GetById(emp.DepartmentId.Value) : null;
            var pos = emp.PositionId.HasValue ? new GenericDAL<PositionDTO>().GetById(emp.PositionId.Value) : null;

            Func<DateTime?, string> d = x => x.HasValue ? x.Value.ToString("dd/MM/yyyy") : "...";
            bool probation = c.Type == "Thử việc";
            decimal salary = c.Salary > 0 ? c.Salary : emp.BasicSalary;
            string term = c.Type == "Không thời hạn"
                ? "không xác định thời hạn, bắt đầu từ ngày " + d(c.StartDate)
                : "xác định thời hạn " + (probation ? "thử việc" : c.Type) + ", từ ngày " + d(c.StartDate) + " đến ngày " + d(c.EndDate);
            var today = DateTime.Today;

            var v = new Dictionary<string, string>
            {
                { "TIEU_DE", probation ? "HỢP ĐỒNG THỬ VIỆC" : "HỢP ĐỒNG LAO ĐỘNG" },
                { "SO_HD", c.ContractNo }, { "LOAI_HD", c.Type }, { "THOI_HAN", term },
                { "NGAY_BD", d(c.StartDate) }, { "NGAY_KT", c.EndDate.HasValue ? d(c.EndDate) : "không xác định" },
                { "LUONG", salary.ToString("N0", VN) }, { "LUONG_CHU", VietnameseNumber.MoneyToWords(salary) },
                { "LUONG_LABEL", probation ? "Mức lương thử việc (không thấp hơn 85% mức lương của công việc đó)" : "Mức lương chính" },
                { "PHU_CAP", (pos == null ? 0m : pos.Allowance).ToString("N0", VN) }, { "GHI_CHU", string.IsNullOrWhiteSpace(c.Note) ? "không" : c.Note },
                { "DIEU_BAO_HIEM", probation
                    ? "Trong thời gian thử việc, hai bên thực hiện theo quy định của pháp luật về thử việc; bảo hiểm xã hội, bảo hiểm y tế, bảo hiểm thất nghiệp bắt buộc được thực hiện từ khi giao kết hợp đồng lao động chính thức."
                    : "Bên A và Bên B tham gia và đóng bảo hiểm xã hội, bảo hiểm y tế, bảo hiểm thất nghiệp theo quy định của pháp luật hiện hành; phần người lao động đóng được khấu trừ vào lương hằng tháng." },
                { "HO_TEN", emp.FullName }, { "MA_NV", emp.Code }, { "GIOI_TINH", emp.Gender }, { "NGAY_SINH", d(emp.BirthDate) }, { "CCCD", emp.IdCard },
                { "DIA_CHI", emp.Address }, { "DIEN_THOAI", emp.Phone }, { "EMAIL", emp.Email }, { "MA_SO_THUE", emp.TaxCode },
                { "SO_TK", emp.BankAccount }, { "NGAN_HANG", emp.BankName },
                { "CHUC_VU", pos == null ? "" : pos.Name }, { "PHONG_BAN", dept == null ? "" : dept.Name },
                { "TEN_CONG_TY", AppSettings.Get("CompanyName", "CÔNG TY .................................") },
                { "DIA_CHI_CONG_TY", AppSettings.Get("CompanyAddress", ".................................") },
                { "DIEN_THOAI_CONG_TY", AppSettings.Get("CompanyPhone", "...............") },
                { "MST_CONG_TY", AppSettings.Get("CompanyTaxCode", "...............") },
                { "DAI_DIEN", AppSettings.Get("CompanyRepresentative", ".................................") },
                { "CHUC_VU_DAI_DIEN", AppSettings.Get("CompanyRepresentativeTitle", "Giám đốc") },
                { "NGAY_LAP", "ngày " + today.Day + " tháng " + today.Month + " năm " + today.Year }
            };
            string body = VarRx.Replace(tpl.Html, m =>
            {
                string val;
                if (!v.TryGetValue(m.Groups[1].Value, out val)) return m.Value;          // biến lạ giữ nguyên để người soạn mẫu thấy
                return WebUtility.HtmlEncode(val ?? "");
            });

            return "<html xmlns:w=\"urn:schemas-microsoft-com:office:word\"><head><meta charset=\"utf-8\"><title>" + WebUtility.HtmlEncode(c.ContractNo ?? "") + "</title>" +
                   "<style>@page{size:21cm 29.7cm;margin:2cm 2cm 2cm 3cm}body{font-family:'Times New Roman',serif;font-size:13pt;line-height:1.45;color:#000;margin:10px 22px}" +
                   "p{margin:5px 0;text-align:justify}h1,h2{margin:8px 0}h1{font-size:16pt;text-align:center}h2{font-size:13.5pt}" +
                   "table{border-collapse:collapse;width:100%}td{vertical-align:top;padding:4px}.center{text-align:center}</style></head><body>" + body + "</body></html>";
        }
    }
}
