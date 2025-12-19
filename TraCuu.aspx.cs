using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Lab05.Models;

namespace Lab05
{
    public partial class TraCuu : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtGiaTu.Text = "200000";
                txtGiaDen.Text = "400000";
                TimKiem();
            }
        }

        protected void btnTimKiem_Click(object sender, EventArgs e)
        {
            Page.Validate();
            if (!Page.IsValid)
            {
                return;
            }

            TimKiem();
        }

        private void TimKiem()
        {
            decimal giaTu;
            decimal giaDen;

            if (!decimal.TryParse(txtGiaTu.Text, out giaTu) || !decimal.TryParse(txtGiaDen.Text, out giaDen))
            {
                lblTraCuuThongBao.Text = "Giá bán phải là kiểu số.";
                rptTraCuu.DataSource = null;
                rptTraCuu.DataBind();
                return;
            }

            if (giaTu > giaDen)
            {
                lblTraCuuThongBao.Text = "Giá từ phải nhỏ hơn hoặc bằng giá đến.";
                rptTraCuu.DataSource = null;
                rptTraCuu.DataBind();
                return;
            }

            try
            {
                DataTable data = DataHelper.FindHoaByPrice(giaTu, giaDen);
                rptTraCuu.DataSource = data;
                rptTraCuu.DataBind();
                lblTraCuuThongBao.Text = data.Rows.Count == 0 ? "Không tìm thấy hoa phù hợp." : string.Empty;
            }
            catch (Exception ex)
            {
                lblTraCuuThongBao.Text = "Lỗi tìm kiếm: " + ex.Message;
            }
        }
    }
}