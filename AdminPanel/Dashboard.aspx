<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPanel/Site1.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="SpeakBook.AdminPanel.Dashboard" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <link rel="stylesheet" href="Dashboard.css" />

 <style>
     .GridView1 {
         text-align: center;
         color: white;
         border: none;
         border-width: 1px;
         border-color: #323232;
     }

     .LinkButton1 {
         background: #f6881f;
         color: black;
         padding: 10px;
         border-radius: 5px;
         text-decoration: none;
     }

     .button1 {
         width: 18%;
         background-color: #f6881f;
         color: white;
         float: right;
         padding: 14px 20px;
         border: none;
         border-radius: 4px;
         cursor: pointer;
     }

     .button1:hover {
         background-color: #d26700;
     }
 </style>




    <section style="background:#18191a; height:auto">

        <div class="text">
            Dashboard
            <asp:Button ID="Button1" runat="server" Text="Logout" CssClass="button1" />
        </div>

        <div class="home-content">
            <div class="overview-boxes">
                <div class="box">
                    <div class="right-side">
                        <div class="box-topic" style="color:#A020F0">Total Users</div>
                        <div class="number">
                            <asp:LinkButton ID="Labelll" runat="server" Style="color:white; text-decoration:none"></asp:LinkButton>
                        </div>
                        <br />
                        <div class="indicator">
                            <i class='bx bx-up-arrow-alt'></i>
                            <span class="textaa">Refreshed a minute ago</span>
                        </div>
                    </div>
                    <i class='bx bx-user cart'></i>
                </div>

                <div class="box">
                    <div class="right-side">
                        <div class="box-topic" style="color:#A020F0">Subscribers</div>
                        <div class="number">
                            <asp:LinkButton ID="LinkButton2" runat="server" Style="color:white; text-decoration:none"></asp:LinkButton>
                        </div>
                        <br />
                        <div class="indicator">
                            <i class='bx bx-up-arrow-alt'></i>
                            <span class="textaa">Refreshed a minute ago</span>
                        </div>
                    </div>
                    <i class='bx bxs-trophy cart two'></i>
                </div>

                <div class="box">
                    <div class="right-side">
                        <div class="box-topic" style="color:#A020F0">Pending Feedbacks</div>
                        <div class="number">
                            <asp:LinkButton ID="LinkButton3" runat="server" Style="color:white; text-decoration:none"></asp:LinkButton>
                        </div>
                        <br />
                        <div class="indicator">
                            <i class='bx bx-up-arrow-alt'></i>
                            <span class="textaa">Refreshed a minute ago</span>
                        </div>
                    </div>
                    <i class='bx bx-trophy cart three'></i>
                </div>
            </div>

            <div class="text" runat="server" id="DIV1">Registered Users</div>
            <br />

            <div class="sales-boxes" runat="server" id="DIV2">
                <div class="recent-sales box" style="width:1200px">
                    <div class="title">Recent New Users</div>
                    <br />

                    <div class="sales-details">
                        <asp:GridView ID="GridView1" HeaderStyle-Height="100px" DataSourceID="SqlDataSource2" Font-Size="Small" CssClass="GridView1" runat="server" AutoGenerateColumns="False" Width="1150px"  CellPadding="3" GridLines="Horizontal" BackColor="White">
                            <RowStyle Height="100px" />
                            <Columns>
                                <asp:BoundField DataField="id" HeaderText="S.No." InsertVisible="False" ReadOnly="True" SortExpression="id" />
                                <asp:BoundField DataField="Name" HeaderText="Name" SortExpression="Name" />
                                <asp:BoundField DataField="Email" HeaderText="Email" SortExpression="Email" />
                                <asp:BoundField DataField="Phone" HeaderText="Phone" SortExpression="Phone" />
                                <asp:BoundField DataField="Dob" HeaderText="Dob" SortExpression="Dob" />
                            </Columns>
                            <FooterStyle BackColor="#2a2a2a" ForeColor="#2a2a2a" />
                            <HeaderStyle BackColor="#2a2a2a" Font-Bold="True" ForeColor="white" />
                            <PagerStyle BackColor="#2a2a2a" ForeColor="#18191a" HorizontalAlign="Right" />
                            <RowStyle BackColor="#2a2a2a" ForeColor="white" />
                            <SelectedRowStyle BackColor="#18191a" Font-Bold="True" ForeColor="black" />
                            <SortedAscendingCellStyle BackColor="#2a2a2a" />
                            <SortedAscendingHeaderStyle BackColor="#2a2a2a" />
                            <SortedDescendingCellStyle BackColor="#2a2a2a" />
                            <SortedDescendingHeaderStyle BackColor="#18191a" />
                        </asp:GridView>

                        <asp:SqlDataSource ID="SqlDataSource2" runat="server"
                            ConnectionString="<%$ ConnectionStrings:speakbookConnectionString %>"
                            SelectCommand="
                            SELECT TOP 100 * 
                            FROM Register 
                            ORDER BY id DESC;">
                        </asp:SqlDataSource>

                    </div>
                </div>
            </div>
        </div>

        <br />
    </section>

    <script type="text/javascript">
        function openInNewTab(url) {
            window.open(url, '_blank');
            return false;
        }
    </script>

</asp:Content>
