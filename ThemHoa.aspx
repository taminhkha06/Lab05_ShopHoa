<%@ Page Title="Thêm hoa" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="ThemHoa.aspx.cs" Inherits="Lab05.ThemHoa" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row justify-content-center">
        <div class="col-md-6 col-lg-5">
            <div class="card shadow-sm">
                <div class="card-body">
                    <h5 class="card-title mb-3">Thêm hoa mới</h5>
                    <asp:ValidationSummary ID="ValidationSummary1" runat="server" CssClass="text-danger mb-3" />

                    <div class="mb-3">
                        <label for="ddlLoai" class="form-label">Danh mục</label>
                        <asp:DropDownList ID="ddlLoai" runat="server" CssClass="form-select"></asp:DropDownList>
                    </div>

                    <div class="mb-3">
                        <label for="txtTenHoa" class="form-label">Tên hoa</label>
                        <asp:TextBox ID="txtTenHoa" runat="server" CssClass="form-control" />
                        <asp:RequiredFieldValidator ID="reqTenHoa" runat="server" ControlToValidate="txtTenHoa"
                            ErrorMessage="Tên hoa không được rỗng" CssClass="text-danger" Display="Dynamic" />
                    </div>

                    <div class="mb-3">
                        <label for="txtGia" class="form-label">Giá</label>
                        <asp:TextBox ID="txtGia" runat="server" CssClass="form-control" />
                        <asp:RequiredFieldValidator ID="reqGia" runat="server" ControlToValidate="txtGia"
                            ErrorMessage="Giá bán không được rỗng" CssClass="text-danger" Display="Dynamic" />
                        <asp:CompareValidator ID="cmpGiaSo" runat="server" ControlToValidate="txtGia" Operator="DataTypeCheck"
                            Type="Integer" ErrorMessage="Giá bán phải là kiểu số" CssClass="text-danger" Display="Dynamic" />
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Ngày cập nhật</label>
                        <asp:Calendar ID="calNgayCapNhat" runat="server" CssClass="w-100 border" />
                    </div>

                    <div class="mb-3">
                        <label for="fuHinh" class="form-label">Hình</label>
                        <asp:FileUpload ID="fuHinh" runat="server" CssClass="form-control" />
                        <small class="text-muted">Ảnh sẽ được lưu vào thư mục Hinh_San_Pham.</small>
                    </div>

                    <asp:Button ID="btnThem" runat="server" Text="Thêm mới" CssClass="btn btn-primary" OnClick="btnThem_Click" />
                    <asp:Label ID="lblKetQua" runat="server" CssClass="d-block mt-2"></asp:Label>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
