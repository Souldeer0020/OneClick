using Microsoft.AspNetCore.SignalR.Client;
using OneClickBusiness.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;

namespace OneClickPOS.Notifications
{
    public class MenuhatNotificationBusiness
    {
        private HubConnection _connection;

        public async Task StartAsync()
        {
                _connection = new HubConnectionBuilder()
                .WithUrl("http://localhost:5000/notifications") // URL بتاع الـ Hub
                .WithAutomaticReconnect()
                .Build();

            // لما يوصلك إشعار
            _connection.On<string>("ReceiveNotification", (message) =>
            {
                // هنا تتعامل مع الإشعار (تظهر MessageBox أو Notification)
                MessageBox.Show(string.Format(Messages.NewNotification, message));
            });

            await _connection.StartAsync();
        }
    }
}
