using System;
using System.Data;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using Lab05.Models;

namespace Lab05
{
    public partial class ThemHoa : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadLoai();
                calNgayCapNhat.SelectedDate = DateTime.Today;
                calNgayCapNhat.VisibleDate = DateTime.Today;
            }
        }

        protected void btnThem_Click(object sender, EventArgs e)
        {
            Page.Validate();
            if (!Page.IsValid)
            {
                return;
            }

            decimal gia;
            if (!decimal.TryParse(txtGia.Text, out gia))
            {
                lblKetQua.CssClass = "text-danger d-block mt-2";
                lblKetQua.Text = "Giá bán phải là kiểu số.";
                return;
            }

            // Tên file hình (có thể rỗng nếu không chọn file)
            string fileName = string.Empty;

            // Nếu người dùng chọn bất kỳ file nào thì lưu lại
            if (fuHinh.HasFile)
            {
                // Tạo tên file ngắn, chỉ dùng GUID + phần mở rộng để không vượt quá độ dài cột Hinh
                string ext = Path.GetExtension(fuHinh.FileName);
                fileName = $"{Guid.NewGuid():N}{ext}";
                string relativePath = $"~/Hinh_San_Pham/{fileName}";
                string savePath = Server.MapPath(relativePath);
                try
                {
                    fuHinh.SaveAs(savePath);
                }
                catch (Exception ex)
                {
                    lblKetQua.CssClass = "text-danger d-block mt-2";
                    lblKetQua.Text = $"Không lưu được hình: {ex.Message}";
                    return;
                }
            }

            // Xử lý ngày cập nhật, đảm bảo nằm trong khoảng hợp lệ của SQL Server
            DateTime ngayCapNhat = calNgayCapNhat.SelectedDate;
            if (ngayCapNhat == DateTime.MinValue)
            {
                ngayCapNhat = DateTime.Today;
            }
            if (ngayCapNhat < System.Data.SqlTypes.SqlDateTime.MinValue.Value)
            {
                ngayCapNhat = System.Data.SqlTypes.SqlDateTime.MinValue.Value;
            }
            if (ngayCapNhat > System.Data.SqlTypes.SqlDateTime.MaxValue.Value)
            {
                ngayCapNhat = System.Data.SqlTypes.SqlDateTime.MaxValue.Value;
            }

            int maLoai;
            int.TryParse(ddlLoai.SelectedValue, out maLoai);

            string errorMessage;
            bool success = DataHelper.InsertHoa(maLoai, txtTenHoa.Text.Trim(), gia, ngayCapNhat, fileName, out errorMessage);

            if (success)
            {
                lblKetQua.CssClass = "text-success d-block mt-2";
                lblKetQua.Text = "Thêm mới thành công.";
                txtTenHoa.Text = string.Empty;
                txtGia.Text = string.Empty;
                calNgayCapNhat.SelectedDate = DateTime.Today;
                calNgayCapNhat.VisibleDate = DateTime.Today;
            }
            else
            {
                lblKetQua.CssClass = "text-danger d-block mt-2";
                lblKetQua.Text = $"Thêm mới thất bại: {errorMessage}";
            }
        }

        private void LoadLoai()
        {
            try
            {
                DataTable data = DataHelper.GetLoai();
                ddlLoai.DataSource = data;
                ddlLoai.DataTextField = "TenLoai";
                ddlLoai.DataValueField = "MaLoai";
                ddlLoai.DataBind();
            }
            catch (Exception ex)
            {
                lblKetQua.CssClass = "text-danger d-block mt-2";
                lblKetQua.Text = $"Không tải được danh mục: {ex.Message}";
            }
        }
    }
}