<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPanel/Site1.Master" AutoEventWireup="true" CodeBehind="Feedback.aspx.cs" Inherits="SpeakBook.AdminPanel.Feedback" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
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

        .reply-btn {
            background-color: #45f3ff;
            color: black !important;
            padding: 6px 12px;
            border-radius: 4px;
            border: none;
            font-size: 14px;
            text-decoration: none;
            cursor: pointer;
            display: inline-block;
        }

        .reply-btn:hover {
            background-color: #00c4cc;
            text-decoration: none;
            color: black !important;
        }

        /* Modal Styling */
        .modal {
            display: none;
            position: fixed;
            z-index: 1000;
            left: 0;
            top: 0;
            width: 100%;
            height: 100%;
            overflow: auto;
            background-color: rgba(0,0,0,0.7);
        }

        .modal-content {
            background-color: #2a2a2a;
            margin: 10% auto;
            padding: 20px;
            border-radius: 10px;
            width: 40%;
            color: white;
        }

        .close {
            color: white;
            float: right;
            font-size: 24px;
            cursor: pointer;
        }

        .replyTextBox {
            width: 100%;
            padding: 10px;
            border-radius: 6px;
            border: 1px solid #ccc;
            margin-top: 10px;
            margin-bottom: 15px;
        }

        .submitReplyBtn {
            background-color: #45f3ff;
            border: none;
            color: black;
            padding: 10px 20px;
            border-radius: 6px;
            cursor: pointer;
        }

        .submitReplyBtn:hover {
            background-color: #00c4cc;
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
            width: 650px;
            margin-left:0px;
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
    </style>

    <div style="padding: 20px; background-color: #18191a; border-radius: 10px;">
        <h1>User Feedbacks</h1>

        <!-- Search -->
        <div class="search-box">
            <asp:TextBox ID="txtSearchEmail" runat="server" CssClass="search-input" Placeholder="Search by Email"></asp:TextBox>
            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="search-btn" OnClick="btnSearch_Click" />
            <asp:Button ID="btnShowAll" runat="server" Text="Show All" CssClass="search-btn" OnClick="btnShowAll_Click" />
        </div>

        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CssClass="GridView1"
            DataKeyNames="ID" OnRowCommand="GridView1_RowCommand">
            <Columns>
                <asp:BoundField DataField="ID" HeaderText="ID" ReadOnly="true" />
                <asp:BoundField DataField="email" HeaderText="Email" />
                <asp:BoundField DataField="rating" HeaderText="Rating" />
                <asp:BoundField DataField="query" HeaderText="Query" />
                <asp:BoundField DataField="Reply" HeaderText="Reply" />
                <asp:TemplateField HeaderText="Action">
                    <ItemTemplate>
                        <asp:LinkButton ID="btnReply" runat="server" CommandName="Reply" 
                            CommandArgument='<%# Eval("ID") %>' 
                            Text="Reply" CssClass="reply-btn"
                            Visible='<%# string.IsNullOrEmpty(Eval("Reply").ToString()) %>'>
                        </asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>


    <div id="replyModal" class="modal">
        <div class="modal-content">
            <span class="close" onclick="closeModal()">&times;</span>
            <h2>Reply to Feedback</h2>
            <asp:HiddenField ID="hdnFeedbackID" runat="server" />
            <asp:TextBox ID="txtReply" runat="server" TextMode="MultiLine" Rows="5" CssClass="replyTextBox" Placeholder="Write your reply..."></asp:TextBox>
            <br />
            <asp:Button ID="btnSubmitReply" runat="server" Text="Submit Reply" CssClass="submitReplyBtn" OnClick="btnSubmitReply_Click" />
        </div>
    </div>

    <script>
        function openModal() {
            document.getElementById("replyModal").style.display = "block";
        }
        function closeModal() {
            document.getElementById("replyModal").style.display = "none";
        }
    </script>
</asp:Content>
