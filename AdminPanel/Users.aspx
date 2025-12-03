<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPanel/Site1.Master" AutoEventWireup="true" CodeBehind="Users.aspx.cs" Inherits="SpeakBook.AdminPanel.Users" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <style>
        .searchTextBox {
            padding: 10px;
            border-radius: 5px;
            border: 1px solid #ccc;
            margin-left: 70px;
            margin-top: 10px;
            width: 60%;
        }

        .searchButton {
            padding: 10px 20px;
            border-radius: 5px;
            background-color: #45f3ff;
            border: none;
            color: black;
            cursor: pointer;
        }

        .GridView1 {
            width: 80%;
            border-collapse: collapse;
            margin-top: 20px;
            color: white;
            margin-left: 70px;
            margin-top: 80px;
        }

        .GridView1 th, .GridView1 td {
            border: 1px solid #333;
            padding: 8px;
            text-align: center;
        }

        .GridView1 th {
            background-color: #2a2a2a;
        }

        h1 {
            margin-left: 80px;
            color: white;
            font-size: 33px;
            margin-top: 40px;
        }

        .delete-btn {
            background-color: #e74c3c;
            color: white !important;
            padding: 6px 12px;
            border-radius: 4px;
            border: none;
            font-size: 14px;
            text-decoration: none;
            cursor: pointer;
            display: inline-block;
        }

        .delete-btn:hover {
            background-color: #c0392b;
            text-decoration: none;
            color: white !important;
        }
    </style>

    <div style="padding: 20px; background-color: #18191a; border-radius: 10px;">
        <h1>Users</h1>
        <asp:TextBox ID="txtSearch" runat="server" CssClass="searchTextBox" Placeholder="Search by Email or Phone"></asp:TextBox>
        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="searchButton" OnClick="btnSearch_Click" />

        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CssClass="GridView1"
            OnRowDeleting="GridView1_RowDeleting" DataKeyNames="ID">
            <Columns>
                <asp:BoundField DataField="ID" HeaderText="ID" ReadOnly="true" />
                <asp:BoundField DataField="Name" HeaderText="Name" />
                <asp:BoundField DataField="Email" HeaderText="Email" />
                <asp:BoundField DataField="Phone" HeaderText="Phone" />
                <asp:BoundField DataField="Dob" HeaderText="Dob" />
                <asp:TemplateField HeaderText="Delete">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkDelete" runat="server"
                            CommandName="Delete"
                            Text="Delete"
                            CssClass="delete-btn"
                            OnClientClick="return confirm('Are you sure you want to delete this user?');">
                        </asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>