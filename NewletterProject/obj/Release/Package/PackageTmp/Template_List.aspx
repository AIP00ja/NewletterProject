<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Template_List.aspx.cs" Inherits="NewletterProject.Template_List" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Dashboard</title>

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
        .table th, .table td {
    vertical-align: middle;
}

.btn-custom {
    min-width: 90px;
}

.thumbnail-img {
    width: 100px;
    height: 100px;
}
    </style>
      <script>
      function showOptions(option) {
          document.getElementById("layoutNameOptions").classList.add("d-none");
          document.getElementById("emailTitleOption").classList.add("d-none");
          document.getElementById(option).classList.add("d-none");
      }

      function openCopyModal(templateId, layoutName) {
          document.getElementById('<%= txtLayout.ClientID %>').value = 'Copy of ' + layoutName;


          document.getElementById('<%= hiddenTemplateId.ClientID %>').value = templateId;

          var modalElement = document.getElementById('myModal');
          var modal = new bootstrap.Modal(modalElement);
          modal.show();
      }


      function openTestMeModal(templateId) {
          var testTemplateIdHiddenField = document.getElementById('<%= hiddenTestTemplateId.ClientID %>');
          testTemplateIdHiddenField.value = templateId;

          var modalElement = document.getElementById('testMeModal');
          var modal = new bootstrap.Modal(modalElement); // Ensure Bootstrap Modal is correctly instantiated
          modal.show();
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
                                    <p>Your campaigns <i class="nav-arrow bi bi-chevron-right"></i></p>
                                </a>
                                <ul id="yourCampaigns" class="nav nav-treeview child_menu" style="display: none;">
                                    <li class="nav-item"><a href="CampaignPage.aspx " class="nav-link"><i class="nav-icon bi bi-circle"></i>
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
 <div class="d-flex">

     <div class="content container-fluid">
         <h2 class="text-center mb-4" id="h2">Template List</h2>
         <div class="row mb-3">
             <div class="col-md-6">
                 <asp:TextBox ID="txtsearch" runat="server" class="form-control" placeholder="Search by ID Layout name, email title..."></asp:TextBox>
             </div>
             <div class="col-md-3">
                 <asp:LinkButton ID="btsearch" runat="server" OnClick="btsearch_Click" CssClass="btn btn-primary w-100">
                     <i class="fas fa-search"></i> Search
                 </asp:LinkButton>
             </div>
             <div class="col-md-3">
                 <button type="button" class="btn btn-secondary w-100" data-bs-toggle="modal" data-bs-target="#filterModal">
                     <i class="fas fa-filter"></i>&nbsp; &nbsp; Filter
                 </button>
             </div>
         </div>
         <div class="table-responsive">
             <asp:GridView ID="gv" runat="server" AutoGenerateColumns="False" DataKeyNames="TemplateID"
                 CssClass="table table-bordered"
                 BorderStyle="None"
                 OnRowCommand="gv_RowCommand" OnRowDeleting="gv_RowDeleting" AllowPaging="True" PageSize="5" OnPageIndexChanging="gv_PageIndexChanging1">
                 <Columns>
                     <asp:BoundField DataField="TemplateID" HeaderText="ID" ItemStyle-Width="10%" />
                     <asp:TemplateField HeaderText="Thumbnail" ItemStyle-Width="10%">
                         <ItemTemplate>
                             <asp:HyperLink ID="lnkThumbnail" runat="server"
                                 NavigateUrl='<%# "~/Add_New_Template.aspx?TemplateID=" + Eval("TemplateID") %>'>
                                 <asp:Image ID="imgThumbnail" runat="server"
                                     ImageUrl='<%# Eval("Thumbnail") == DBNull.Value || string.IsNullOrEmpty(Eval("Thumbnail").ToString()) ? "~/img/JLR_EMERIC-LOGO.png" : Eval("Thumbnail") %>'
                                     CssClass="thumbnail-img" />
                             </asp:HyperLink>
                         </ItemTemplate>
                     </asp:TemplateField>
                     <asp:BoundField DataField="LayoutName" HeaderText="Layout Name" ItemStyle-Width="25%" />
                     <asp:BoundField DataField="EmailTitle" HeaderText="Email Title" ItemStyle-Width="30%" />
                     <asp:BoundField DataField="CreatedDate" HeaderText="Created Date" DataFormatString="{0:dd-MM-yyyy}" ItemStyle-Width="15%" />
                     <asp:BoundField DataField="ModifyDate" HeaderText="Modified Date" DataFormatString="{0:dd-MM-yyyy}" ItemStyle-Width="15%" />
                     <asp:TemplateField HeaderText="Preview" ItemStyle-Width="15%">
                         <ItemTemplate>
                             <div style="width: 100px; height: 100px; overflow: hidden; margin: 5% auto; cursor: pointer; position: relative;"
                                 onclick='window.open("<%# "ViewEmail.aspx?TemplateID=" + Eval("TemplateID") %>", "_blank")'>
                                 <div style="width: 100%; height: 100%; transform: scale(0.1); transform-origin: top left;">
                                     <div style="text-align: center; padding: 75px 20px 10px;">
                                         <%# Eval("ContentHTML") ?? "No content available" %>
                                     </div>
                                 </div>
                             </div>
                             <a href='<%# "~/ViewEmail.aspx?TemplateID=" + Eval("TemplateID") %>'
                                 target="_blank"
                                 style="display: block; text-align: center; margin-top: 5px; color: #007bff; text-decoration: none;"></a>
                         </ItemTemplate>

                     </asp:TemplateField>

                     <asp:TemplateField HeaderText="Actions" ItemStyle-Width="15%">
                         <ItemTemplate>

                             <asp:Button
                                 runat="server"
                                 Text="TEST ME"
                                 CommandName="TestMe"
                                 CommandArgument='<%# Eval("TemplateID") %>'
                                 OnClientClick='<%# "openTestMeModal(\"" + Eval("TemplateID") + "\"); return false;" %>'
                                 CssClass="btn btn-sm btn-warning btn-custom mb-2" />
                             <!-- Copy Button -->
                             <asp:Button
                                 runat="server"
                                 Text="Copy"
                                 CommandName="Copy"
                                 CommandArgument='<%# Eval("TemplateID") %>'
                                 OnClientClick='<%# "openCopyModal(\"" + Eval("TemplateID") + "\", \"" + Eval("LayoutName") + "\"); return false;" %>' CssClass="btn btn-sm btn-dark btn-custom mb-2" />


                             <!-- Delete Button -->
                             <asp:Button runat="server" Text="Delete" CommandName="Delete" CommandArgument='<%# Eval("TemplateID") %>'
                                 OnClientClick="return confirm('Are you sure you want to delete this item?');"
                                 CssClass="btn btn-sm btn-danger btn-custom mb-2" />
                         </ItemTemplate>
                     </asp:TemplateField>

                 </Columns>
                 <PagerSettings Mode="Numeric" Position="TopAndBottom" />
                 <PagerStyle HorizontalAlign="Center" />
             </asp:GridView>
             <asp:Label runat="server" ID="lblmessage" CssClass="alert-danger"></asp:Label>
         </div>
     </div>
 </div>

 <!-- Filter Modal -->
 <div class="modal fade" id="filterModal" tabindex="-1" aria-labelledby="filterModalLabel" aria-hidden="true">
     <div class="modal-dialog">
         <div class="modal-content">
             <div class="modal-header">
                 <h5 class="modal-title" id="filterModalLabel">Filter Options</h5>
                 <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
             </div>
             <div class="modal-body">
                 <div class="btn-group mb-3" role="group">
                     <button type="button" class="btn btn-secondary" onclick="showOptions('layoutNameOptions')">Layout Name</button>
                     <button type="button" class="btn btn-secondary" onclick="showOptions('emailTitleOptions')">Email Title</button>
                 </div>
                 <div id="layoutNameOptions" class="filter-options d-none">
                     <h6>Layout Name</h6>
                     <asp:Repeater ID="rptLayoutName" runat="server">
                         <ItemTemplate>
                             <div class="form-check">
                                 <asp:CheckBox ID="chkLayoutName" runat="server" Text='<%# Eval("LayoutName") %>' Value='<%# Eval("LayoutName") %>' />
                             </div>
                         </ItemTemplate>
                     </asp:Repeater>
                     <div id="emailTitleOption" class="filter-options d-none"></div>
                     <h6>Email Title</h6>
                     <asp:Repeater ID="rptEmailTitle" runat="server">
                         <ItemTemplate>
                             <div class="form-check">
                                 <asp:CheckBox ID="chkEmailTitle" runat="server" Text='<%# Eval("EmailTitle") %>' Value='<%# Eval("EmailTitle") %>' />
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

 <!-- Copy Modal -->
 <div class="modal fade" id="myModal" tabindex="-1" aria-labelledby="myModalLabel" aria-hidden="true">
     <div class="modal-dialog">
         <div class="modal-content">
             <div class="modal-header">
                 <h5 class="modal-title" id="myModalLabel">Copying</h5>
                 <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
             </div>
             <div class="modal-body">
                 <label for="txtLayout">Layout Name</label>
                 <asp:HiddenField ID="hiddenTemplateId" runat="server" />
                 <asp:TextBox ID="txtLayout" runat="server" CssClass="form-control" Placeholder="New Layout Name"></asp:TextBox>

             </div>
             <div class="modal-footer">
                 <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancel</button>
                 <asp:Button ID="btnCopy" runat="server" Text="Copy" CssClass="btn btn-primary" OnClick="btnCopy_Click" />
             </div>
         </div>
     </div>
 </div>
 <%--test email model--%>
 <div class="modal fade" id="testMeModal" tabindex="-1" aria-labelledby="testMeModalLabel" aria-hidden="true">
     <div class="modal-dialog">
         <div class="modal-content">
             <div class="modal-header">
                 <h5 class="modal-title" id="testMeModalLabel">Send Test Email</h5>
                 <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
             </div>
             <div class="modal-body">
                 <asp:HiddenField ID="hiddenTestTemplateId" runat="server" />
                 <div class="mb-3">
                     <label for="txtTestEmail" class="form-label">Recipient Email</label>
                     <asp:TextBox ID="txtTestEmail" runat="server" CssClass="form-control" Placeholder="Enter recipient email"></asp:TextBox>
                 </div>
             </div>
             <div class="modal-footer">
                 <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancel</button>
                 <asp:Button ID="btnSendTestEmail" runat="server" Text="Send Email" CssClass="btn btn-primary" OnClick="btnSendTestEmail_Click" />
             </div>
         </div>
     </div>
 </div>

 <!-- Bootstrap JS (Optional) -->
 <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/js/bootstrap.bundle.min.js"></script>

            </main>
            <footer class="app-footer">
                <strong>Copyright &copy; 2014-2024 <a href="https://adminlte.io" class="text-decoration-none">AdminLTE.io</a>.</strong> All rights reserved.
            </footer>
        </div>
    </form>
</body>
</html>
