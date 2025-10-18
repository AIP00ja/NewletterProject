<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Add_New_Template.aspx.cs" Debug="true" ValidateRequest="false" Inherits="NewletterProject.Add_New_Template" %>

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
    </style>
     <script>
     function initializeEditor() {
         tinymce.init({
             selector: '#basicConf',
             width: '100%',
             height: '400px',
             plugins: 'print preview paste importcss searchreplace autolink directionality code visualblocks visualchars fullscreen image link media template table charmap hr pagebreak nonbreaking anchor insertdatetime advlist lists wordcount help charmap quickbars emoticons',
             toolbar: 'undo redo | bold italic underline strikethrough | fontselect fontsizeselect formatselect | alignleft aligncenter alignright alignjustify | outdent indent | numlist bullist checklist | forecolor backcolor casechange permanentpen formatpainter removeformat | pagebreak | charmap emoticons | fullscreen preview save print | insertfile image media template link anchor codesample | a11ycheck ltr rtl | showcomments addcomment',
             menubar: 'file edit view insert format table tools',
             height: 600,
             quickbars_selection_toolbar: 'bold italic | quicklink h2 h3 blockquote quickimage quicktable',
             quickbars_insert_toolbar: false,
             contextmenu: 'link image table',
         });
     }

     function destroyEditor() {
         if (tinymce.get('basicConf')) {
             tinymce.get('basicConf').remove();
         }
     }

     document.addEventListener('DOMContentLoaded', function () {
         initializeEditor();

         document.getElementById('disable_editor').addEventListener('click', function () {
             destroyEditor();
             document.getElementById('disable_editor').classList.add('d-none');
             document.getElementById('enable_editor').classList.remove('d-none');
         });

         document.getElementById('enable_editor').addEventListener('click', function () {
             initializeEditor();
             document.getElementById('enable_editor').classList.add('d-none');
             document.getElementById('disable_editor').classList.remove('d-none');
         });
     });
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
                  <div class="app-content-header">
      <div class="container-fluid">
          <div class="row">
              <div class="right_col" role="main">
                  <div class="page-title">
                      <div class="title_left">
                          <h3>Layout Editing <small>(Add new layout)</small></h3>
                      </div>
                  </div>
                  <div class="clearfix"></div>
                  <div>

                      <div class="card">
                          <div class="card-header">
                              <h3 class="mb-0">Add New Layout</h3>
                          </div>
                          <div class="card-body">
                              <!-- Layout Name -->
                              <div class="form-group">
                                  <label for="name">Layout Name*</label>
                                  <asp:TextBox type="text" class="form-control" ID="name" runat="server" placeholder="Layout name" required=""></asp:TextBox>
                              </div>
                              <!-- Email Title -->
                              <div class="form-group">
                                  <label for="subject">Email Title*</label>
                                  <asp:TextBox type="text" class="form-control" ID="subject" runat="server" placeholder="Enter email title" required=""></asp:TextBox>
                              </div>
                              <!-- HTML Header -->
                              <div class="form-group">
                                  <label for="header_html">HTML Header</label>
                                  <textarea id="header_html" name="html_header" class="form-control" runat="server">&lt;title&gt;Email Title&lt;title&gt;</textarea>
                              </div>
                              <!-- HTML Version -->
                              <div class="form-group d-flex justify-content-between align-items-center">
                                  <label for="basicConf" class="mb-3">HTML Version</label>
                                  <div>
                                      <button type="button" id="enable_editor" class="btn btn-success btn-sm">Enable Editor</button>
                                      <button type="button" id="disable_editor" class="btn btn-danger btn-sm d-none">Disable Editor</button>
                                  </div>
                              </div>
                              <!-- Template Statistics -->

                              <textarea id="basicConf" name="content_html" runat="server" class="form-control"></textarea>
                              <!-- Text Version -->
                              <div class="form-group mt-3">
                                  <label for="content_txt">Text Version</label>
                                  <textarea id="mailtxt" name="content_txt" class="form-control" runat="server"></textarea>
                              </div>
                          </div>
                      </div>

                      <div class="form-group mb-4">
                          <label for="content_thumbnail" class="form-label fw-semibold">Upload Thumbnail</label>
                          <asp:FileUpload runat="server" ID="FileUpload1" CssClass="form-control p-2" />
                      </div>
                      <div class="form-group d-flex justify-content-end gap-2">
                          <asp:Button ID="btnsubmit" CssClass="btn btn-primary" runat="server" Text="Save" OnClick="btnsubmit_Click" />
                          <asp:Button ID="btnUpdate" CssClass="btn btn-primary" runat="server" Visible="false" Text="Update" OnClick="btnUpdate_Click" />
                          <asp:Button ID="btncancel" CssClass="btn btn-danger" runat="server" Text="Cancel" OnClick="btncancel_Click" />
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

