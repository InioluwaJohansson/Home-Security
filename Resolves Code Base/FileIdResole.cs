using Home_Security.Entities;
using Home_Security.Entities.Identity;
using Home_Security.Interfaces.Repositories;
using Home_Security.Interfaces.Repositories.Chats;
using Home_Security.Interfaces.Services;
using Home_Security.Models.DTOs;
using Home_Security.Models.Enums;
using Home_Security.RealTimeServices;
using Action = Home_Security.Entities.Action;

namespace Home_Security.Resolves;

public interface IResolveProfileChatMessages
{
    public Task ResolveProfileChatMessages();
}
public class ResolveProfileChatMessages : IResolveProfileChatMessages
{
    private readonly IChatRepo _chatRepo;
    private readonly IMessageRepo _messageRepo;
    private readonly IPersonRepo _personRepo;
    public ResolveProfileChatMessages(IChatRepo chatRepo, IMessageRepo messageRepo, IPersonRepo personRepo)
    {
        _chatRepo = chatRepo;
        _messageRepo = messageRepo;
        _personRepo = personRepo;
    }
    public async Task ResolveProfileChatMessages()
    {
        var 
    }
}