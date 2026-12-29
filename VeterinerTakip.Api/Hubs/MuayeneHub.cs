using Microsoft.AspNetCore.SignalR;

namespace VeterinerTakip.Api.Hubs;

public class MuayeneHub : Hub
{
    public async Task KatilMuayeneGrubu(string muayeneId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"muayene-{muayeneId}");
    }

    public async Task AyrilMuayeneGrubu(string muayeneId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"muayene-{muayeneId}");
    }
}