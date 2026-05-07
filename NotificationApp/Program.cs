
using NotificationApp.Interfaces;
using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;

namespace NotificationApp
{
    internal static class Program
    {
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            var services = new ServiceCollection();

            services.AddSingleton<IAppLogger, FileAndUiLogger>();
            services.AddTransient<INotificationService, EmailService>();
            services.AddTransient<INotificationService, SmsService>();
            services.AddTransient<INotificationService, PushNotificationService>();
            services.AddTransient<MainForm>();

            using (ServiceProvider serviceProvider = services.BuildServiceProvider())
            {
                var mainForm = serviceProvider.GetRequiredService<MainForm>();
                Application.Run(mainForm);
            }
        }
    }
}