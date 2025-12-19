<%@ Page Title="Tra cứu hoa" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="TraCuu.aspx.cs" Inherits="Lab05.TraCuu" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ValidationSummary ID="ValidationSummary1" runat="server" CssClass="text-danger mb-2" />

    <div class="row g-3 align-items-end mb-3">
        <div class="col-md-3">
            <label for="txtGiaTu" class="form-label">Giá bán từ</label>
            <asp:TextBox ID="txtGiaTu" runat="server" CssClass="form-control" />
            <asp:CompareValidator ID="cmpGiaTu" runat="server" ControlToValidate="txtGiaTu" Operator="DataTypeCheck"
                Type="Integer" ErrorMessage="Giá từ phải là số" CssClass="text-danger" Display="Dynamic" />
        </div>
        <div class="col-md-3">
            <label for="txtGiaDen" class="form-label">đến</label>
            <asp:TextBox ID="txtGiaDen" runat="server" CssClass="form-control" />
            <asp:CompareValidator ID="cmpGiaDen" runat="server" ControlToValidate="txtGiaDen" Operator="DataTypeCheck"
                Type="Integer" ErrorMessage="Giá đến phải là số" CssClass="text-danger" Display="Dynamic" />
        </div>
        <div class="col-md-2">
            <asp:Button ID="btnTimKiem" runat="server" Text="Tìm kiếm" CssClass="btn btn-primary w-100" OnClick="btnTimKiem_Click" />
        </div>
    </div>

    <asp:Label ID="lblTraCuuThongBao" runat="server" CssClass="text-danger mb-3 d-block"></asp:Label>

    <div class="row row-cols-1 row-cols-sm-2 row-cols-md-3 row-cols-lg-4 g-4">
        <asp:Repeater ID="rptTraCuu" runat="server">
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
