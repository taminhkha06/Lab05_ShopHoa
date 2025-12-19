using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Lab05.Models;

namespace Lab05
{
    public partial class XemHoa : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadLoai();
                // Chọn mặc định loại Hoa tươi bó (MaLoai = 1) nếu có
                if (ddlLoai.Items.FindByValue("1") != null)
                {
                    ddlLoai.SelectedValue = "1";
                }
                LoadHoa();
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
                lblThongBao.Text = "Lỗi tải danh mục: " + ex.Message;
            }
        }

        private void LoadHoa()
        {
            int maLoai;
            if (!int.TryParse(ddlLoai.SelectedValue, out maLoai))
            {
                maLoai = 0;
            }

            try
            {
                DataTable data = DataHelper.GetHoaByLoai(maLoai);
                rptHoa.DataSource = data;
                rptHoa.DataBind();
                lblThongBao.Text = data.Rows.Count == 0 ? "Chưa có sản phẩm cho loại này." : string.Empty;
            }
            catch (Exception ex)
            {
                lblThongBao.Text = "Lỗi tải dữ liệu: " + ex.Message;
            }
        }

        protected void ddlLoai_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadHoa();
        }
    }
}