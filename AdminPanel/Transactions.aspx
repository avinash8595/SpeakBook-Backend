<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPanel/Site1.Master" AutoEventWireup="true" CodeBehind="Transactions.aspx.cs" Inherits="SpeakBook.AdminPanel.Transactions" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .GridView1 {
            width: 80%;
            border-collapse: collapse;
            margin-top: 20px;
            color: white;
            margin-left: 70px;
            margin-top: 30px;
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

        .action-btn {
            background-color: #45f3ff;
            color: black !important;
            padding: 6px 12px;
            border-radius: 4px;
            border: none;
            font-size: 14px;
            text-decoration: none;
            cursor: pointer;
            display: inline-block;
            margin: 2px;
        }

        .action-btn:hover {
            background-color: #00c4cc;
            text-decoration: none;
            color: black !important;
        }

        /* Search box style */
        .search-box {
            margin-left: 80px;
            margin-top: 20px;
        }

        .search-input {
            padding: 6px;
            border-radius: 4px;
            border: 1px solid #ccc;
            width: 400px;
        }

        .search-btn {
            background-color: #45f3ff;
            border: none;
            padding: 7px 15px;
            border-radius: 4px;
            cursor: pointer;
            margin-left: 5px;
        }

        .search-btn:hover {
            background-color: #00c4cc;
        }

        .filter-dropdown {
            padding: 6px;
            border-radius: 4px;
            border: 1px solid #ccc;
            margin-left: 5px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div style="padding: 20px; background-color: #18191a; border-radius: 10px;">
        <h1>Transactions</h1>

        <!-- Search -->
        <div class="search-box">
            <asp:TextBox ID="txtSearch" runat="server" CssClass="search-input" Placeholder="Search by Transaction ID or Phone"></asp:TextBox>
            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="search-btn" OnClick="btnSearch_Click" />

            <!-- Filter Dropdown -->
            <asp:DropDownList ID="ddlStatusFilter" runat="server" CssClass="filter-dropdown" AutoPostBack="true" OnSelectedIndexChanged="ddlStatusFilter_SelectedIndexChanged">
                <asp:ListItem Text="All" Value="All"></asp:ListItem>
                <asp:ListItem Text="Pending" Value="Pending"></asp:ListItem>
                <asp:ListItem Text="Accepted" Value="Accepted"></asp:ListItem>
                <asp:ListItem Text="Declined" Value="Declined"></asp:ListItem>
            </asp:DropDownList>

            <asp:Button ID="btnShowAll" runat="server" Text="Show All" CssClass="search-btn" OnClick="btnShowAll_Click" />
        </div>

        <!-- GridView -->
        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CssClass="GridView1" DataKeyNames="id">
            <Columns>
                <asp:BoundField DataField="id" HeaderText="ID" ReadOnly="true" />
                <asp:BoundField DataField="TransactionID" HeaderText="Transaction ID" />
                <asp:BoundField DataField="Dates" HeaderText="Date" />
                <asp:BoundField DataField="Amount" HeaderText="Amount" />
                <asp:BoundField DataField="Phone" HeaderText="Phone" />
                <asp:BoundField DataField="Status" HeaderText="Status" />
        
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
