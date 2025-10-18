<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="NewletterProject.Dashboard" %>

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

        .card-title {
            color: #343a40;
            text-decoration: none;
        }

        .card img {
            border-radius: 10px;
        }

        .dashboard-container {
            margin-top: 40px;
        }

        #notificationBadgeg {
            position: absolute;
            top: 5px;
            right: 5px;
            font-size: 12px;
            padding: 3px 6px;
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
                        <li class="nav-item dropdown">
                            <a class="nav-link" href="#" id="notificationDropdownn" role="button" data-bs-toggle="dropdown">
                                <i class="bi bi-bell"></i>
                                <span id="notificationBadgeg" class="badge bg-danger rounded-pill" style="display: none;">0</span>
                            </a>
                            <ul class="dropdown-menu dropdown-menu-end" aria-labelledby="notificationDropdownn" id="notificationListt">
                                <li class="dropdown-header">No new replies</li>
                            </ul>
                        </li>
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
                                    <a href="Login.aspx" class="btn btn-default btn-flat float-end">Sign out</a>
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
               <div class="col-md-12">
        <div class="card text-center shadow-sm py-3">
            <span class="fw-bold fs-4">Newsletter Dashboard</span>
        </div>
    </div>
    
    <div class="container dashboard-container mt-4">
        <!-- Info Cards -->
        <div class="row g-3">
            <!-- Card for Campaigns -->
            <div class="col-md-3 col-sm-6">
                <div class="card text-center shadow-sm h-100">
                    <div class="card-body">
                        <img src="img/emp2.png" class="card-img-top mb-3" alt="Campaign Image" style="width: 70px; height: 70px;" />
                        <a href="Campaign_List.aspx" class="card-title h5">Campaign</a>
                        <p class="card-text mt-2">
                           <span id="campaignCount" runat="server" class="fs-3 fw-bold text-dark">0</span>
                        </p>
                    </div>
                </div>
            </div>

            <!-- Card for Templates -->
            <div class="col-md-3 col-sm-6">
                <div class="card text-center shadow-sm h-100">
                    <div class="card-body">
                        <img src="img/news-icon-2.png" class="card-img-top mb-3" alt="Template Image" style="width: 70px; height: 70px;" />
                        <a href="Template_List.aspx" class="card-title h5">Templates</a>
                        <p class="card-text mt-2">
                           <span id="templatesCount" runat="server" class="fs-3 fw-bold text-dark">0</span>
                        </p>
                    </div>
                </div>
            </div>

            <!-- Card for Completed Emails -->
            <div class="col-md-3 col-sm-6">
                <div class="card text-center shadow-sm h-100">
                    <div class="card-body">
                        <img src="img/email_icon.jpg" class="card-img-top mb-3" alt="Completed Image" style="width: 70px; height: 70px;" />
                        <a href="Campaign_List.aspx" class="card-title h5">Completed</a>
                        <p class="card-text mt-2">
                           <span id="completedCount" runat="server" class="fs-3 fw-bold text-dark">0</span>
                        </p>
                    </div>
                </div>
            </div>

            <!-- Card for Employee Details -->
            <div class="col-md-3 col-sm-6">
                <div class="card text-center shadow-sm h-100">
                    <div class="card-body">
                        <img src="img/emp.jpg" class="card-img-top mb-3" alt="Employee Details" style="width: 70px; height: 70px;" />
                        <a href="Recipient_List.aspx" class="card-title h5">Employees</a>
                        <p class="card-text mt-2">
                           <span id="Employeecount" runat="server" class="fs-3 fw-bold text-dark">0</span>
                        </p>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!-- Graph Section -->
    <div class="row mt-4">
        <div class="col-12">
            <div class="card shadow-sm p-4">
                <div class="d-flex justify-content-end mb-4">
                    <div class="dropdown">
                        <asp:DropDownList ID="ddlyear" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlyear_SelectedIndexChanged" class="form-control">
                        </asp:DropDownList>
                    </div> &nbsp;
                    <div class="dropdown">
                        <asp:DropDownList ID="ddlmonth" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlmonth_SelectedIndexChanged" class="form-control">
                            <asp:ListItem Text="January" Value="1"></asp:ListItem>
                            <asp:ListItem Text="February" Value="2"></asp:ListItem>
                            <asp:ListItem Text="March" Value="3"></asp:ListItem>
                            <asp:ListItem Text="April" Value="4"></asp:ListItem>
                            <asp:ListItem Text="May" Value="5"></asp:ListItem>
                            <asp:ListItem Text="June" Value="6"></asp:ListItem>
                            <asp:ListItem Text="July" Value="7"></asp:ListItem>
                            <asp:ListItem Text="August" Value="8"></asp:ListItem>
                            <asp:ListItem Text="September" Value="9"></asp:ListItem>
                            <asp:ListItem Text="October" Value="10"></asp:ListItem>
                            <asp:ListItem Text="November" Value="11"></asp:ListItem>
                            <asp:ListItem Text="December" Value="12"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>
                <h4 class="fw-bold text-center">Statistics 2025</h4>
                <small class="text-center">Your Advertising Campaign this Year</small>

                <!-- Chart Section -->
                <div class="row mt-4">
                    <div class="col-md-9">
                        <div class="card shadow-sm p-3">
                            <h5>Linear Graph</h5>
                            <canvas id="lineChart"></canvas>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="card shadow-sm">
                            <h5>Pie Chart</h5>
                            <canvas id="piechart"></canvas>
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
   <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
<script>
    window.onload = function () {
        var ctxLine = document.getElementById('lineChart').getContext('2d');
        var ctxPie = document.getElementById('piechart').getContext('2d');

        // Ensure valid JSON format
        var chartData = JSON.parse('<%=chartData%>');

        console.log("Chart Data: ", chartData);

        if (!Array.isArray(chartData) || chartData.length !== 4) {
            console.error("Invalid chartData format!");
            return;
        }

        var lineChart = new Chart(ctxLine, {
            type: 'line',
            data: {
                labels: ['Campaigns', 'Templates', 'Completed+Sent', 'Employees'],
                datasets: [{
                    label: 'Count Over Time',
                    data: chartData,
                    backgroundColor: 'rgba(54, 162, 235, 0.2)',
                    borderColor: 'rgba(54, 162, 235, 1)',
                    borderWidth: 2,
                    fill: true
                }]
            },
            options: {
                responsive: true,
                scales: {
                    y: { beginAtZero: true }
                }
            }
        });

        var pieChart = new Chart(ctxPie, {
            type: 'pie',
            data: {
                labels: ['Campaigns', 'Templates', 'Completed+Sent', 'Employees'],
                datasets: [{
                    label: 'Distribution',
                    data: chartData,
                    backgroundColor: ['#007bff', '#28a745', 'gray', 'orange'],
                    borderColor: ['#ffffff'],
                    borderWidth: 1
                }]
            },
            options: { responsive: true }
        });
    };
</script>
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <script>
        $(document).ready(function () {
            updateNotificationCount();
            setInterval(updateNotificationCount, 5000); // Refresh every 5 seconds

            $("#notificationDropdownn").click(function () {
                $("#notificationListt").toggle();
            });

            $(document).click(function (e) {
                if (!$(e.target).closest(".nav-item.dropdown").length) {
                    $("#notificationListt").hide();
                }
            });
        });

        function updateNotificationCount() {
            $.ajax({
                url: 'EmailReply.aspx/GetUnreadNotifications',
                type: 'POST',
                contentType: 'application/json',
                dataType: 'json',
                success: function (response) {
                    let notifications = response.d;
                    let unreadCount = notifications.length;
                    $("#notificationBadgeg").text(unreadCount).toggle(unreadCount > 0);

                    let notificationList = $("#notificationListt");
                    notificationList.empty();

                    if (unreadCount === 0) {
                        notificationList.append('<li class="dropdown-header">No new replies</li>');
                    } else {
                        $.each(notifications, function (index, item) {
                            let encodedEmail = encodeURIComponent(item.Sender);
                            let replyUrl = `ReplyEmail.aspx?Email=${encodedEmail}&SendID=${item.SendID}&EmployeeTicketID=${item.EmployeeTicketID}`;

                            let notificationItem = `<li class="dropdown-item">
                            <a href="javascript:void(0);" onclick="openReply(${item.EmailID}, '${replyUrl}')">${item.Subject}</a>
                        </li>`;
                            notificationList.append(notificationItem);
                        });
                    }
                },
                error: function (xhr) {
                    console.error("Error fetching notifications:", xhr.responseText);
                }
            });
        }

        function openReply(emailID, replyUrl) {
            $.ajax({
                type: "POST",
                url: "EmailReply.aspx/MarkAsRead",
                data: JSON.stringify({ EmailID: emailID }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function () {
                    updateNotificationCount(); // Refresh notification count
                    window.location.href = replyUrl; // Redirect to ReplayEmail.aspx with parameters
                },
                error: function (xhr) {
                    console.error("Error marking as read:", xhr.responseText);
                }
            });
        }
    </script>
</body>
</html>