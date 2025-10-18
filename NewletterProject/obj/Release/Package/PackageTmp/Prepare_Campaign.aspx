<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Prepare_Campaign.aspx.cs" Inherits="NewletterProject.Prepare_Campaign" %>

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
        .pagination-button {
            margin: 0 5px;
        }       
    </style>
    <script>
        function preventLayoutTab1Redirection() {
            return false;
        }
        function switchToTab1() {
            const tab1Tab = document.getElementById("tab1-tab");
            const tab2Tab = document.getElementById("tab2-tab");
            const tab1Content = document.getElementById("tab1");
            const tab2Content = document.getElementById("tab2");
            tab1Tab.classList.add("active");
            tab1Tab.setAttribute("aria-selected", "true");
            tab1Content.classList.add("active", "show");
            tab2Tab.classList.remove("active");
            tab2Tab.setAttribute("aria-selected", "false");
            tab2Content.classList.remove("active", "show");
        }
        function switchToTab2() {
            const tab1Tab = document.getElementById("tab1-tab");
            const tab2Tab = document.getElementById("tab2-tab");
            const tab1Content = document.getElementById("tab1");
            const tab2Content = document.getElementById("tab2");
            tab2Tab.classList.add("active");
            tab2Tab.setAttribute("aria-selected", "true");
            tab2Content.classList.add("active", "show");
            tab1Tab.classList.remove("active");
            tab1Tab.setAttribute("aria-selected", "false");
            tab1Content.classList.remove("active", "show");
        }
        document.getElementById("ddlLayout").addEventListener("change", preventLayoutTab1Redirection);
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
                                        <p>Prepare New Campaign</p>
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
                <asp:Label runat="server" ID="lblMessage"></asp:Label>
                <div class="app-main">
                    <div class="app-content-header">
                        <div class="container-fluid">
                            <div class="row">
                                <h3 class="mb-0" style="text-align: center; width: 100%;">Your Campaigns</h3>
                                <span style="text-align: center; width: 100%;">(Prepare Campaign)</span>
                            </div>
                        </div>
                    </div>
                    <div class="container mt-2">
                        <ul class="nav nav-tabs" id="campaignTabs" role="tablist">
                            <li class="nav-item" role="presentation">
                                <a class="nav-link active" id="tab1-tab" data-bs-toggle="tab" href="#tab1" role="tab" aria-controls="tab1" aria-selected="true">Select your Recipients</a>
                            </li>
                            <li class="nav-item" role="presentation">
                                <a class="nav-link" id="tab2-tab" data-bs-toggle="tab" href="#tab2" role="tab" aria-controls="tab2" aria-selected="false" tabindex="-1">Save your Campaign</a>
                            </li>
                        </ul>
                        <div class="tab-content" id="campaignTabsContent">
                            <div class="tab-pane fade active show" id="tab1" role="tabpanel" aria-labelledby="tab1-tab">
                                <div class="mt-3">
                                    <asp:ScriptManager ID="ScriptManager1" runat="server" />
                                    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <div class="row">
                                                <div class="col-md-4">
                                                    <label for="Department">Department</label>
                                                    <asp:DropDownList ID="ddlDepartment" runat="server" AutoPostBack="true" CssClass="form-control" OnSelectedIndexChanged="ddlDepartment_SelectedIndexChanged">
                                                        <asp:ListItem Text="Select Department" Value="0" />
                                                    </asp:DropDownList>
                                                </div>
                                                <div class="col-md-4">
                                                    <label for="Designation">Designation</label>
                                                    <asp:DropDownList ID="ddlDesignation" runat="server" AutoPostBack="true" CssClass="form-control" OnSelectedIndexChanged="ddlDesignation_SelectedIndexChanged">
                                                        <asp:ListItem Text="Select Designation" Value="0" />
                                                    </asp:DropDownList>
                                                </div>
                                                <div class="col-md-4">
                                                    <label for="Location">Location</label>
                                                    <asp:DropDownList ID="ddlLocation" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlLocation_SelectedIndexChanged">
                                                        <asp:ListItem Text="Select Location" Value="0" />
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col-md-4">
                                                    <label for="Region">Region</label>
                                                    <asp:DropDownList ID="ddlRegion" runat="server" AutoPostBack="true" CssClass="form-control" OnSelectedIndexChanged="ddlRegion_SelectedIndexChanged">
                                                        <asp:ListItem Text="Select Region" Value="0" />
                                                    </asp:DropDownList>
                                                </div>
                                                <div class="col-md-4">
                                                    <label for="Country">Country</label>
                                                    <asp:DropDownList ID="ddlCountry" runat="server" AutoPostBack="true" CssClass="form-control" OnSelectedIndexChanged="ddlCountry_SelectedIndexChanged">
                                                        <asp:ListItem Text="Select Country" Value="0" />
                                                    </asp:DropDownList>
                                                </div>
                                                <div class="col-md-4">
                                                    <label for="Gender">Gender</label>
                                                    <asp:DropDownList ID="ddlGender" runat="server" AutoPostBack="true" CssClass="form-control" OnSelectedIndexChanged="ddlGender_SelectedIndexChanged">
                                                        <asp:ListItem Text="Select Gender" Value="0" />
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="ddlDepartment" EventName="SelectedIndexChanged" />
                                            <asp:AsyncPostBackTrigger ControlID="ddlDesignation" EventName="SelectedIndexChanged" />
                                            <asp:AsyncPostBackTrigger ControlID="ddlLocation" EventName="SelectedIndexChanged" />  
                                            <asp:AsyncPostBackTrigger ControlID="ddlRegion" EventName="SelectedIndexChanged" />
                                            <asp:AsyncPostBackTrigger ControlID="ddlCountry" EventName="SelectedIndexChanged" />
                                            <asp:AsyncPostBackTrigger ControlID="ddlGender" EventName="SelectedIndexChanged" />
                                        </Triggers>
                                    </asp:UpdatePanel>
                                    <div class="row mt-3">
                                        <div class="col-12 d-flex justify-content-end">
                                            <asp:Button ID="btnGo" runat="server" Text="Go" CssClass="btn btn-primary me-2" OnClick="btnGo_Click" />
                                            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-secondary" OnClick="btnClear_Click" />
                                        </div>
                                    </div>
                                </div>
                                <div class="card-body p-0">
                                    <div id="data_resp" class="table-responsive">
                                        <asp:GridView ID="gridData" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="False" AllowPaging="true" PageSize="40" DataKeyNames="EMP_ID">
                                            <Columns>
                                                <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        <asp:CheckBox ID="ChkHeader" runat="server" Text="Select All" AutoPostBack="true" OnCheckedChanged="ChkHeader_CheckedChanged"/>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="ChkEmpty" runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField HeaderText="EMP_ID" DataField="EMP_ID" SortExpression="EMP_ID" />
                                                <asp:BoundField HeaderText="Department" DataField="DEPARTMENT" SortExpression="DEPARTMENT" />
                                                <asp:BoundField HeaderText="Designation" DataField="DESIGNATION" SortExpression="DESIGNATION" />
                                                <asp:BoundField HeaderText="Location" DataField="LOCATION" SortExpression="LOCATION" />
                                                <asp:BoundField HeaderText="Region" DataField="REGION" SortExpression="REGION" />
                                                <asp:BoundField HeaderText="Country" DataField="COUNTRY" SortExpression="COUNTRY" />
                                                <asp:BoundField HeaderText="Gender" DataField="GENDER" SortExpression="GENDER" />
                                                <asp:BoundField HeaderText="Name" DataField="EMP_NAME" SortExpression="EMP_NAME" />
                                                <asp:BoundField HeaderText="Email" DataField="EMP_EMAILID" SortExpression="EMP_EMAILID" />
                                            </Columns>
                                            <PagerSettings Mode="Numeric" Position="TopAndBottom" PageButtonCount="5" />
                                            <PagerStyle HorizontalAlign="Center" />
                                        </asp:GridView>
                                    </div>
                                    <asp:HiddenField ID="hfEmployeeIds" runat="server" />
                                    <asp:Button runat="server" ID="btnNext" Text="Next" CssClass="btn btn-primary me-2" OnClick="btnNext_Click" />
                                </div>
                            </div>
                            <div>
                            </div>
                            <div class="tab-pane fade" id="tab2" role="tabpanel" aria-labelledby="tab2-tab">

                    <div class="mt-3">
                        <div class="container d-flex justify-content-center align-items-center">
                            <div class="card" style="width: 80%; padding: 20px;">
                                <div class="card-body">
                                    <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <div id="campaign_form">
                                                <div class="form-group row">
                                                    <label for="campaign_name" class="col-sm-4 col-form-label">Campaign Name</label>
                                                    <div class="col-sm-8">
                                                        <asp:TextBox ID="txtCampaignName" runat="server" CssClass="form-control" placeholder="Enter Campaign Name" />
                                                    </div>
                                                </div>
                                                <div class="form-group row mt-3">
                                                    <label for="recipient_qty" class="col-sm-4 col-form-label">Recipients</label>
                                                    <div class="col-sm-8">
                                                        <asp:TextBox ID="txtRecipientQty" runat="server" CssClass="form-control" Text="0" Enabled="false" />
                                                    </div>
                                                </div>
                                                <div class="form-group row mt-3">
                                                    <label for="layout" class="col-sm-4 col-form-label">Layout</label>
                                                    <div class="col-sm-8">
                                                        <asp:DropDownList ID="ddlLayout" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlLayout_SelectedIndexChanged">
                                                            <asp:ListItem Text="Select" Value="0" />
                                                        </asp:DropDownList>
                                                        <div class="form-group row mt-3" id="thumbnailSection" style="display: none;">
                                                            <label for="thumbnail" class="col-sm-4 col-form-label"></label>
                                                            <div class="col-sm-8">
                                                                <asp:Label ID="lblThumbnail" runat="server" Text=""></asp:Label>
                                                                <asp:Image ID="ImageThumbnail" runat="server" ImageUrl="assets/img/JLR-Logo.png" Height="100px" Width="100px" />
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="form-group row mt-4">
                                                        <div class="col-sm-6 offset-sm-4 d-flex justify-content-between">
                                                            <asp:Button ID="btnnsave" runat="server" Text="Save Campaign" CssClass="btn btn-primary" OnClick="btnnsave_Click" />
                                                            <asp:Button ID="btnSendCampaign" runat="server" Text="Send Campaign" CssClass="btn btn-primary" OnClick="btnSendCampaign_Click" />

                                                        </div>
                                                        <div id="schedulePanel" runat="server" visible="false" class="mt-3 p-3 border rounded shadow">
                                                            <h5>Campaign Progress</h5>
                                                            <div class="progress">
                                                                <div id="progressBar" runat="server" class="progress-bar progress-bar-striped progress-bar-animated" role="progressbar"
                                                                    aria-valuenow="0" aria-valuemin="0" aria-valuemax="100" style="width: 0%;">
                                                                </div>
                                                                <asp:Label ID="lblProgress" runat="server" Text="0% Completed"></asp:Label>
                                                            </div>
                                                            <div class="mt-2">
                                                                <asp:Label ID="lblStatus" runat="server" CssClass="font-weight-bold text-info"></asp:Label>
                                                            </div>
                                                            <div class="mt-3 d-flex justify-content-between">
                                                                <asp:Button ID="btnPause" runat="server" Text="Pause" CssClass="btn btn-warning" OnClick="btnPause_Click" />
                                                                <asp:Button ID="btnResume" runat="server" Text="Resume" CssClass="btn btn-success" OnClick="btnResume_Click" />
                                                                <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-danger" OnClick="btnCancel_Click" />
                                                            </div>
                                                            <%--<div class="mt-3 text-center">
                                                                <asp:Button ID="btnOK" runat="server" Text="OK" CssClass="btn btn-primary" OnClick="btnOK_Click" Visible="false" />
                                                            </div>--%>
                                                        </div>
                                                        <div>
                                                            <asp:Label runat="server" ID="lblmsg"></asp:Label>
                                                        </div>
                                                        <asp:Timer ID="Timer1" runat="server" Interval="5000" OnTick="Timer1_Tick" Enabled="false" />
                                                    </div>
                                                </div>
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="ddlLayout" EventName="SelectedIndexChanged" />
                                            <asp:AsyncPostBackTrigger ControlID="Timer1" EventName="Tick" />
                                            <asp:AsyncPostBackTrigger ControlID="btnSendCampaign" EventName="Click" />
                                            <asp:AsyncPostBackTrigger ControlID="btnPause" EventName="Click" />
                                            <asp:AsyncPostBackTrigger ControlID="btnResume" EventName="Click" />
                                            <asp:AsyncPostBackTrigger ControlID="btnCancel" EventName="Click" />
                                        </Triggers>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.1.0/dist/js/bootstrap.bundle.min.js"></script>
</main>

            <footer class="app-footer">
                <strong>Copyright &copy; 2014-2024 <a href="https://adminlte.io" class="text-decoration-none">AdminLTE.io</a>.</strong> All rights reserved.
            </footer>
        </div>
    </form>
    <script type="text/javascript">
        function toggelThumbnail() {
            var layoutdropdown = document.getElementById('<%= ddlLayout.ClientID%>');
            var thumbnail = document.getElementById('thumbnailSection');
            var selctedValue = layoutdropdown.value;
            if (selctedValue !== "0") {
                thumbnailSection.style.display = 'block';

            } else {
                thumbnailSection.style.display = 'none';
            }
        }
    </script>
</body>
</html>

