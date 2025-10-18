using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;
using Quartz.Impl;
using Quartz;


namespace NewletterProject
{
    public class Global : System.Web.HttpApplication
    {

        protected void Application_Start(object sender, EventArgs e)
        {
            Task.Run(() =>
            {
                EmailFetcher emailFetcher = new EmailFetcher();
                emailFetcher.StartFetchingEmails();
            });
            try
            {
                var schedulerFactory = new StdSchedulerFactory();
                IScheduler scheduler = schedulerFactory.GetScheduler().Result;
                scheduler.Start();
                Application["Scheduler"] = scheduler;
            }
            catch (Exception ex)
            {
                // Log error (replace with your logging mechanism)
                System.Diagnostics.Debug.WriteLine("Quartz Scheduler Error: " + ex.Message);
            }


        }
       
        protected void Session_Start(object sender, EventArgs e)
        {

        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {

        }

        protected void Application_AuthenticateRequest(object sender, EventArgs e)
        {

        }

        protected void Application_Error(object sender, EventArgs e)
        {

        }

        protected void Session_End(object sender, EventArgs e)
        {

        }

        protected void Application_End(object sender, EventArgs e)
        {
            try
            {
                // Retrieve the scheduler from Application state
                if (Application["Scheduler"] is IScheduler scheduler)
                {
                    scheduler.Shutdown();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Quartz Scheduler Shutdown Error: " + ex.Message);
            }
        }
    }
}