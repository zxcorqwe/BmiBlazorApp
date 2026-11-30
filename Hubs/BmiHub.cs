using Microsoft.AspNetCore.SignalR;

namespace BmiBlazorApp.Hubs;

public class BmiHub : Hub
{
    public async Task SendNotification(string message)
    {
        await Clients.All.SendAsync("ReceiveNotification", message);
    }

    public override async Task OnConnectedAsync()
    {
        await Clients.All.SendAsync("ReceiveNotification", "Кто-то подключился к системе!");
        await base.OnConnectedAsync();
    }
}