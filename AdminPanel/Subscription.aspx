<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPanel/Site1.Master" AutoEventWireup="true" CodeBehind="Subscription.aspx.cs" Inherits="SpeakBook.AdminPanel.Subscription" %>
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
            margin-left: 70px;
            color: white;
            font-size: 33px;
            margin-top: 40px;
        }
    </style>

    <div style="padding: 20px; background-color: #18191a; border-radius: 10px;">
        <h1>Subscriptions</h1>
        <asp:TextBox ID="txtSearchEmail" runat="server" CssClass="searchTextBox" Placeholder="Search by Email"></asp:TextBox>
        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="searchButton" OnClick="btnSearch_Click" />
        <asp:Button ID="btnShowAll" runat="server" Text="Show All" CssClass="searchButton" OnClick="btnShowAll_Click" />

        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CssClass="GridView1"
            DataKeyNames="ID">
            <Columns>
                <asp:BoundField DataField="ID" HeaderText="ID" ReadOnly="true" />
                <asp:BoundField DataField="Email" HeaderText="Email" />
                <asp:BoundField DataField="Phone" HeaderText="Phone" />
                <asp:BoundField DataField="SubscriptionName" HeaderText="SubscriptionName" />
                <asp:BoundField DataField="StartDate" HeaderText="StartDate" />
                <asp:BoundField DataField="ExpiryDate" HeaderText="ExpiryDate" />
                <asp:BoundField DataField="Status" HeaderText="Status" />
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
