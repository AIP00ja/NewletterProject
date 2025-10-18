<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Recipient_List.aspx.cs" Inherits="NewletterProject.Recipient_List" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
<link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/bootstrap/5.3.0/css/bootstrap.min.css" />
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.0/font/bootstrap-icons.min.css" />

    <link rel="stylesheet" href="CSS/custom.css" />
    <link rel="stylesheet" href="CSS/adminlte.css" />
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0-beta3/css/all.min.css" />

    <script src="https://cdn.tiny.cloud/1/7abf894dc4t513v84wu4ddhoz6f0ky4lklvyiqc0b4npsccw/tinymce/6/tinymce.min.js" referrerpolicy="origin"></script>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>
    <script src="js/adminlte.min.js"></script>

    <style>
        #basicConf {
            transition: height 0.3s ease;
        }

        .card {
            font-size: 16px;
            font-weight: bold;
            color: #778899;
            padding: 3px;
        }

        .title_left {
            font-size: 16px;
            color: #778899;
            padding: 3px;
        }


         .badge-active {
     background-color: #28a745;
     color: white;
 }

 .badge-inactive {
     background-color: #dc3545;
     color: white;
 }

 .badge-on-leave {
     background-color: #ffc107;
     color: black;
 }

 .table-actions button {
     margin-right: 5px;
 }

 .form-control, .form-select {
     max-width: 300px;
     display: inline-block;
 }
    </style>
     <script>
     function showOptions(optionId) {
         document.querySelectorAll('.filter-options').forEach(option => option.classList.add('d-none'));
         document.getElementById(optionId).classList.remove('d-none');
     }
     </script>
</head>
<body class="layout-fixed sidebar-expand-lg sidebar-mini sidebar-collapse bg-body-tertiary">
    <form runat="server" id="form1">
        <div class="app-wrapper">
            <!-- Navbar -->
            <nav class="app-header navbar navbar-expand bg-body">
                <div class="container-fluid mt-0">
                    <ul class="navbar-nav">
                        <li class="nav-item">
                            <a class="nav-link" data-lte-toggle="sidebar" href="#" role="button">
                                <i class="bi bi-list"></i>
                            </a>
                        </li>
                        <li class="nav-item d-none d-md-block">
                            <a href="#" class="nav-link">Home</a>
                        </li>
                        <li class="nav-item d-none d-md-block">
                            <a href="#" class="nav-link">Contact</a>
                        </li>
                    </ul>
                    <ul class="navbar-nav ms-auto">
                        <li class="nav-item">
                            <a class="nav-link" href="#" data-lte-toggle="fullscreen">
                                <i class="bi bi-arrows-fullscreen"></i>
                            </a>
                        </li>
                        <li class="nav-item dropdown user-menu">
                            <a href="#" class="nav-link dropdown-toggle" data-bs-toggle="dropdown">
                                <img src="assets/img/user2-160x160.jpg" class="user-image rounded-circle shadow" alt="User Image" />
                                <span class="d-none d-md-inline">Alexander Pierce</span>
                            </a>
                            <ul class="dropdown-menu dropdown-menu-lg dropdown-menu-end">
                                <li class="user-header text-bg-primary">
                                    <img src="assets/img/user2-160x160.jpg" class="rounded-circle shadow" alt="User Image" />
                                    <p>Alexander Pierce - Web Developer</p>
                                </li>
                                <li class="user-footer">
                                    <a href="#" class="btn btn-default btn-flat">Profile</a>
                                    <a href="#" class="btn btn-default btn-flat float-end">Sign out</a>
                                </li>
                            </ul>
                        </li>
                    </ul>
                </div>
            </nav>
            <!-- Sidebar -->

            <aside class="app-sidebar bg-body-secondary shadow" data-bs-theme="dark">
                <div class="sidebar-brand">
                    <a href="#" class="brand-link">
                        <img src="assets/img/AdminLTELogo.png" alt="AdminLTE Logo" class="brand-image opacity-75 shadow" />
                        <span class="brand-text fw-light">AVL</span>
                    </a>
                </div>

                <div class="sidebar-wrapper">
                    <nav class="mt-2">
                        <ul class="nav sidebar-menu flex-column" data-lte-toggle="treeview" role="menu" data-accordion="false">
                            <li class="nav-item">
                                <a href="#" class="nav-link" onclick="toggleDropdown('Dashboard')">
                                     <i class="nav-icon bi bi-speedometer"></i>
                                    <p>Dashboard<i class="nav-arrow bi bi-chevron-right"></i></p>
                                </a>
                                <ul id="Dashboard" class="nav nav-treeview child_menu" style="display: none;">
                                    <li class="nav-item"><a href="Dashboard.aspx" class="nav-link"><i class="nav-icon bi bi-circle"></i>
                                        <p>Dashboard</p>
                                    </a></li>

                                </ul>
                            </li>

                            <li class="nav-item">
                                <a href="#" class="nav-link" onclick="toggleDropdown('emailAddresses')">
                                    <i class="nav-icon bi bi-envelope"></i>
                                    <p>Email Addresses <i class="nav-arrow bi bi-chevron-right"></i></p>
                                </a>
                                <ul id="emailAddresses" class="nav nav-treeview child_menu" style="display: none;">
                                    <li class="nav-item"><a href="Add_Recipient.aspx" class="nav-link"><i class="nav-icon bi bi-circle"></i>
                                        <p>Add Recipient</p>
                                    </a></li>
                                    <li class="nav-item"><a href="Recipient_List.aspx" class="nav-link"><i class="nav-icon bi bi-circle"></i>
                                        <p>Recipients list</p>
                                    </a></li>
                                </ul>
                            </li>



                            <li class="nav-item">
                                <a href="#" class="nav-link" onclick="toggleDropdown('emailLayouts')">
                                    <i class="nav-icon bi bi-palette"></i>
                                    <p>Email Layouts <i class="nav-arrow bi bi-chevron-right"></i></p>
                                </a>
                                <ul id="emailLayouts" class="nav nav-treeview child_menu" style="display: none;">
                                    <li class="nav-item"><a href="Add_New_Template.aspx" class="nav-link"><i class="nav-icon bi bi-circle"></i>
                                        <p>New Template Add</p>
                                    </a></li>
                                    <li class="nav-item"><a href="Template_List.aspx" class="nav-link"><i class="nav-icon bi bi-circle"></i>
                                        <p>Template List</p>
                                    </a></li>
                                    <li class="nav-item"><a href="Upload_Thumbnail.aspx" class="nav-link"><i class="nav-icon bi bi-circle"></i>
                                        <p>Upload Thumbnail</p>
                                    </a></li>
                                </ul>
                            </li>

                            <li class="nav-item">
                                <a href="#" class="nav-link" onclick="toggleDropdown('yourCampaigns')">
                                    <i class="nav-icon bi bi-bullseye"></i>
                                    <p>Your Campaigns <i class="nav-arrow bi bi-chevron-right"></i></p>
                                </a>
                                <ul id="yourCampaigns" class="nav nav-treeview child_menu" style="display: none;">
                                    <li class="nav-item"><a href="Prepare_Campaign.aspx " class="nav-link"><i class="nav-icon bi bi-circle"></i>
                                        <p>Prepare new campaign</p>
                                    </a></li>
                                    <li class="nav-item"><a href="Campaign_List.aspx" class="nav-link"><i class="nav-icon bi bi-circle"></i>
                                        <p>Campaign List</p>
                                    </a></li>
                                </ul>
                            </li>


                            <li class="nav-item">
                                <a href="#" class="nav-link" onclick="toggleDropdown('Inbox')">
                                    <i class="nav-icon fa-solid fa-envelope"></i>
                                    <p>Inbox<i class="nav-arrow bi bi-chevron-right"></i></p>
                                </a>
                                <ul id="Inbox" class="nav nav-treeview child_menu" style="display: none;">
                                    <li class="nav-item"><a href="CampaignListTrack.aspx " class="nav-link"><i class="nav-icon bi bi-circle"></i>
                                        <p>CampaignListTrack</p>
                                    </a></li>

                                </ul>

                            </li>
                        </ul>
                    </nav>
                </div>
            </aside>
            <!-- Main Content -->
            <main class="app-main">
        <div class="container my-5">

     <div class="d-flex justify-content-between align-items-center mb-4">
         <h2>Employee List</h2>
         <asp:Button ID="txtAddEmp" runat="server" Text="+ Add Employee" CssClass="btn btn-primary" OnClick="txtAddEmp_Click" />
     </div>

     <div class="mb-4 row">

         <div class="col-md-4">
             <asp:TextBox ID="txtsearchh" runat="server" class="form-control" placeholder="Search by  Id, name, email, country..."></asp:TextBox>
         </div>
         <div class="col-md-2">
             <asp:LinkButton ID="btsearch" runat="server" Text="Search" OnClick="btsearch_Click" CssClass="btn btn-primary w-100" ><i class="fas fa-search"></i> Search</asp:LinkButton>
         </div>
         <div class="col-md-2">
             <button type="button" class="btn btn-primary" data-bs-toggle="modal" data-bs-target="#filterModal">
              <i class="fas fa-filter"></i>&nbsp; &nbsp; Filter
             </button>
             <div class="modal fade" id="filterModal" tabindex="-1" aria-labelledby="filterModalLabel" aria-hidden="true">
                 <div class="modal-dialog">
                     <div class="modal-content">
                         <div class="modal-header">
                             <h5 class="modal-title" id="filterModalLabel">Filter Options</h5>
                             <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                         </div>
                         <div class="modal-body">
                             <div class="btn-group mb-3" role="group">
                                 <button type="button" class="btn btn-secondary" onclick="showOptions('departmentOptions')">Department</button>
                                 <button type="button" class="btn btn-secondary" onclick="showOptions('designationOptions')">Designation</button>
                                 <button type="button" class="btn btn-secondary" onclick="showOptions('locationOptions')">Location</button>
                                 <button type="button" class="btn btn-secondary" onclick="showOptions('regionOptions')">Region</button>
                                 <button type="button" class="btn btn-secondary" onclick="showOptions('countryOptions')">Country</button>
                             </div>
                             <div id="departmentOptions" class="filter-options d-none">
                                 <h6>Department</h6>
                                 <asp:Repeater ID="rptDepartment" runat="server">
                                     <ItemTemplate>
                                         <div class="form-check">
                                             <asp:CheckBox ID="chkDepartment" runat="server" Text='<%# Eval("DEPARTMENT") %>' Value='<%# Eval("DEPARTMENT") %>' />
                                         </div>
                                     </ItemTemplate>
                                 </asp:Repeater>
                             </div>
                             <div id="designationOptions" class="filter-options d-none">
                                 <h6>Designation</h6>
                                 <asp:Repeater ID="rptDesignation" runat="server">
                                     <ItemTemplate>
                                         <div class="form-check">
                                             <asp:CheckBox ID="chkDesignation" runat="server" Text='<%# Eval("DESIGNATION") %>' Value='<%# Eval("DESIGNATION") %>' />
                                         </div>
                                     </ItemTemplate>
                                 </asp:Repeater>
                             </div>
                             <div id="locationOptions" class="filter-options d-none">
                                 <h6>Location</h6>
                                 <asp:Repeater ID="rptLocation" runat="server">
                                     <ItemTemplate>
                                         <div class="form-check">
                                             <asp:CheckBox ID="chkLocation" runat="server" Text='<%# Eval("LOCATION") %>' Value='<%# Eval("LOCATION") %>' />
                                         </div>
                                     </ItemTemplate>
                                 </asp:Repeater>
                             </div>
                             <div id="regionOptions" class="filter-options d-none">
                                 <h6>Region</h6>
                                 <asp:Repeater ID="rptRegion" runat="server">
                                     <ItemTemplate>
                                         <div class="form-check">
                                             <asp:CheckBox ID="chkRegion" runat="server" Text='<%# Eval("REGION") %>' Value='<%# Eval("REGION") %>' />
                                         </div>
                                     </ItemTemplate>
                                 </asp:Repeater>
                             </div>
                             <div id="countryOptions" class="filter-options d-none">
                                 <h6>Country</h6>
                                 <asp:Repeater ID="rptCountry" runat="server">
                                     <ItemTemplate>
                                         <div class="form-check">
                                             <asp:CheckBox ID="chkCountry" runat="server" Text='<%# Eval("COUNTRY") %>' Value='<%# Eval("COUNTRY") %>' />
                                         </div>
                                     </ItemTemplate>
                                 </asp:Repeater>
                             </div>
                         </div>
                         <div class="modal-footer">
                             <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
                             <asp:Button ID="btFilters" runat="server" Text="Apply Filters" class="btn btn-primary" OnClick="btFilters_Click" />
                         </div>
                     </div>
                 </div>
             </div>
         </div>
     </div>
     <asp:LinkButton ID="btDeleteAlll" runat="server" CssClass="btn btn-outline-danger btn-sm" OnClientClick="return confirm('Are you sure you want to delete this record?');" OnClick="btDeleteAlll_Click">
 <i class="bi bi-trash"></i>
     </asp:LinkButton>
     <asp:GridView ID="gvEmployees" runat="server" DataKeyNames="EMP_ID" ShowHeader="true" AutoGenerateColumns="False"
         CssClass="table table-striped table-hover" AllowPaging="True" PageSize="5" OnPageIndexChanging="gvEmployees_PageIndexChanging">
         <Columns>
             <asp:TemplateField>
                 <HeaderTemplate>
                     <asp:CheckBox ID="ChkHeader" runat="server" AutoPostBack="true" OnCheckedChanged="ChkHeader_CheckedChanged" />
                 </HeaderTemplate>
                 <ItemTemplate>
                     <asp:CheckBox ID="ChkEmpty" runat="server" />
                 </ItemTemplate>
             </asp:TemplateField>
             <asp:BoundField DataField="EMP_ID" HeaderText="ID" SortExpression="EMP_ID" />
             <asp:BoundField DataField="EMP_NAME" HeaderText="Employee Name" SortExpression="EMP_NAME" />
             <asp:BoundField DataField="EMP_EMAILID" HeaderText="Email Id" SortExpression="EMP_EMAILID" />
             <asp:BoundField DataField="DEPARTMENT" HeaderText="Department" SortExpression="DEPARTMENT" />
             <asp:BoundField DataField="DESIGNATION" HeaderText="Designation" SortExpression="DESIGNATION" />
             <asp:BoundField DataField="REGION" HeaderText="Region" SortExpression="Region" />
             <asp:BoundField DataField="COUNTRY" HeaderText="Country" SortExpression="COUNTRY" />
             <asp:BoundField DataField="LOCATION" HeaderText="Location" SortExpression="LOCATION" />
             <asp:TemplateField HeaderText="Actions">
                 <ItemTemplate>
                     <div class="table-actions">
                         <asp:Button ID="btEdit" runat="server" Text="Edit" OnClick="btEdit_Click1" CommandArgument='<%# Eval("EMP_ID") %>' />

                         <asp:LinkButton ID="btDelete" runat="server" CssClass="btn btn-outline-danger btn-sm" OnClick="btDelete_Click" OnClientClick="return confirm('Are you sure you want to delete this record?');">
                                 <i class="bi bi-trash"></i>
                         </asp:LinkButton>
                     </div>
                 </ItemTemplate>
             </asp:TemplateField>
         </Columns>
         <PagerSettings Mode="Numeric" Position="Bottom" />
         <PagerStyle HorizontalAlign="Center" />
     </asp:GridView>
     <asp:Label ID="lblMessage" runat="server" ForeColor="Red" Visible="false"></asp:Label>
 </div>
 <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0-alpha1/dist/js/bootstrap.bundle.min.js"></script>

            </main>
            <footer class="app-footer">
                <strong>Copyright &copy; 2014-2024 <a href="https://adminlte.io" class="text-decoration-none">AdminLTE.io</a>.</strong> All rights reserved.
            </footer>
        </div>
    </form>
</body>
</html>

