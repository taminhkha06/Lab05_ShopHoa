<%@ Page Title="Xem hoa" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="XemHoa.aspx.cs" Inherits="Lab05.XemHoa" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .filter-label {
            min-width: 110px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="d-flex align-items-center gap-3 mb-3">
        <label for="ddlLoai" class="filter-label form-label mb-0">Danh mục loại</label>
        <asp:DropDownList ID="ddlLoai" runat="server" CssClass="form-select w-auto"
            AutoPostBack="true" OnSelectedIndexChanged="ddlLoai_SelectedIndexChanged">
        </asp:DropDownList>
    </div>

    <asp:Label ID="lblThongBao" runat="server" CssClass="text-danger mb-3 d-block"></asp:Label>

    <div class="row row-cols-1 row-cols-sm-2 row-cols-md-3 row-cols-lg-4 g-4">
        <asp:Repeater ID="rptHoa" runat="server">
            <ItemTemplate>
                <div class="col">
                    <div class="card product-card h-100 text-center shadow-sm">
                        <asp:Image ID="imgHoa" runat="server"
                            ImageUrl='<%# ResolveUrl("~/Hinh_San_Pham/" + Eval("Hinh")) %>'
                            AlternateText='<%# Eval("TenHoa") %>'
                            CssClass="card-img-top" />
                        <div class="card-body p-2">
                            <div class="fw-semibold"><%# Eval("TenHoa") %></div>
                            <div class="text-danger small">Giá bán <%# string.Format("{0:N0}", Eval("Gia")) %> đồng</div>
                        </div>
                        <div class="card-footer bg-transparent">
                            <asp:Button ID="btnAddToCart" runat="server" Text="Add To Cart" CssClass="btn btn-success btn-sm w-100" Enabled="false" />
                        </div>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</asp:Content>
