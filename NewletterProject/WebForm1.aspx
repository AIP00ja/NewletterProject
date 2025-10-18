<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="NewletterProject.WebForm1" %>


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
    </style>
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
    <div class="app-content-header">
        <div class="container-fluid">
            <div class="row align-items m-0 mb-3 ">
                <!-- Status Dropdown -->
                <div class="col-md-6 col-lg-4">
                    <label for="status" class="form-label">Status</label>
                    <asp:DropDownList runat="server" ID="ddlStatusFilter" AutoPostBack="true" class="form-control">
                    </asp:DropDownList>
                </div>

                <!-- Buttons -->
                <div class="col-md-6 col-lg-8 d-flex justify-content-end" style="margin-top: 3%;">
                    <asp:Button runat="server" ID="btnclear" Text="Clear Filter" CssClass="btn btn-secondary" />
                </div>
            </div>
        </div>
    </div>
<asp:ScriptManager ID="ScriptManager1" runat="server" />
<div class="app-content">
    <div class="container-fluid">
        <div class="row">
            <div class="col-md-12">
                <div class="card mb-4 shadow-sm" style="border-radius: 8px;">
                    <div class="card-header">
                        <h3 class="card-title">Campaign List</h3>
                    </div>
                    <div class="card-body p-0">
                        <div id="data_resp" class="table-responsive">
                            <div><asp:Label runat="server" ID="lblmsg"></asp:Label></div>

                            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                <ContentTemplate>
                                    <asp:GridView ID="gvcamp" runat="server" AutoGenerateColumns="False" 
                                        DataKeyNames="SendID" CssClass="table table-striped table-bordered" 
                                        OnRowCommand="gvcamp_RowCommand">
                                        <Columns>
                                            <asp:BoundField DataField="SendID" HeaderText="ID" />
                                            <asp:TemplateField HeaderText="Name">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkCampaignName" runat="server"
                                                        Text='<%# Eval("CampaignName") %>'
                                                        CommandName="ViewCampaign"
                                                        CommandArgument='<%# Eval("SendID") %>' 
                                                        CssClass="text-dark">
                                                    </asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="Status" HeaderText="Status" />

                                            <asp:TemplateField HeaderText="Action">
                                                <ItemTemplate>
                                                    <asp:Button ID="btnAction" runat="server" CssClass="btn btn-primary"
                                                        CommandName="UpdateCampaignStatus" 
                                                        CommandArgument='<%# Eval("SendID") %>'
                                                        Text='<%# GetButtonText(Eval("Status").ToString()) %>' 
                                                        Enabled='<%# Eval("Status").ToString() != "Completed" %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Progress">
                                                <ItemTemplate>
                                                    <div class="progress" style="height: 20px;">
                                                        <div class="progress-bar" role="progressbar" style="width: <%# Eval("Progress") %>%;" 
                                                             aria-valuenow='<%# Eval("Progress") %>' aria-valuemin="0" aria-valuemax="100">
                                                            <%# Eval("Progress") %>% 
                                                        </div>
                                                    </div>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </ContentTemplate>
                            </asp:UpdatePanel>

                            
                            <asp:UpdatePanel ID="UpdatePanelTimer" runat="server">
                                <ContentTemplate>
                                    <asp:Timer ID="Timer1" runat="server" Interval="5000" OnTick="Timer1_Tick" Enabled="true" />
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="Timer1" EventName="Tick" />
                                </Triggers>
                            </asp:UpdatePanel>

                        </div>
                    </div>
                </div> 
            </div>
        </div>
    </div>
</div>                                     
</main>
            <footer class="app-footer">
                <strong>Copyright &copy; 2014-2024 <a href="https://adminlte.io" class="text-decoration-none">AdminLTE.io</a>.</strong> All rights reserved.
            </footer>
        </div>
    </form>
</body>
</html>
