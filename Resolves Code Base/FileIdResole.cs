using Home_Security.Context;
using Home_Security.Entities;
using Home_Security.Entities.Chats;
using Home_Security.Entities.Identity;
using Home_Security.Implementations.Repositories;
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
    public Task ResolveProfileChatMessage();
}
public class MessageAttachmentRepo: BaseRepository<MessageAttachment>, IMessageAttachmentRepo
{
    public MessageAttachmentRepo(HomeSecurityContext _context)
    {
        context = _context;
    }
}
public interface IMessageAttachmentRepo : IRepo<MessageAttachment>
{
}
public class PersonDetailsRepo: BaseRepository<PersonDetails>, IPersonDetailsRepo
{
    public PersonDetailsRepo(HomeSecurityContext _context)
    {
        context = _context;
    }
}
public interface IPersonDetailsRepo : IRepo<PersonDetails>
{
}
public class ResolveProfileChatMessages : IResolveProfileChatMessages
{
    private readonly IChatRepo _chatRepo;
    private readonly IMessageAttachmentRepo _messageRepo;
    private readonly IPersonDetailsRepo _personRepo;
    private IRecordingRepo _recordingRepo;
    private readonly IFileService _fileService;
    public ResolveProfileChatMessages(IChatRepo chatRepo, IMessageAttachmentRepo messageRepo, IPersonDetailsRepo personRepo, IRecordingRepo recordingRepo, IFileService fileService)
    {
        _chatRepo = chatRepo;
        _messageRepo = messageRepo;
        _personRepo = personRepo;
        _recordingRepo = recordingRepo;
        _fileService = fileService;
    }
    
    public async Task ResolveProfileChatMessage()
    {
        var profiles = await _personRepo.GetAll();

        if (profiles != null)
        {
            foreach (var profile in profiles)
            {
                if (string.IsNullOrWhiteSpace(profile.ImageUrl))
                    continue;

                var extension = Path.GetExtension(profile.ImageUrl);

                if (string.IsNullOrWhiteSpace(extension))
                    continue;

                var file = new CreateFileDto
                {
                    ContentType = extension.TrimStart('.').ToLowerInvariant(),
                    FilePath = profile.ImageUrl,
                    OriginalName = Path.GetFileName(profile.ImageUrl)
                };

                var url = await _fileService.CreateFile(file, profile.CreatedBy);

                profile.ImageUrl = url;
                await _personRepo.Update(profile);
            }
        }

        var messageAth = await _messageRepo.GetAll();

        if (messageAth != null)
        {
            foreach (var ath in messageAth)
            {
                if (string.IsNullOrWhiteSpace(ath.FilePath))
                    continue;

                var extension = Path.GetExtension(ath.FilePath);

                if (string.IsNullOrWhiteSpace(extension))
                    continue;

                var file = new CreateFileDto
                {
                    ContentType = extension.TrimStart('.').ToLowerInvariant(),
                    FilePath = ath.FilePath,
                    OriginalName = string.IsNullOrWhiteSpace(ath.FileName)
                        ? Path.GetFileName(ath.FilePath)
                        : ath.FileName
                };

                var url = await _fileService.CreateFile(file, ath.CreatedBy);

                ath.FilePath = url;
                await _messageRepo.Update(ath);
            }
        }

        var chats = await _chatRepo.GetByExpression(x => x.ImageUrl != null);

        if (chats != null)
        {
            foreach (var chat in chats)
            {
                if (string.IsNullOrWhiteSpace(chat.ImageUrl))
                    continue;

                var extension = Path.GetExtension(chat.ImageUrl);

                if (string.IsNullOrWhiteSpace(extension))
                    continue;

                var file = new CreateFileDto
                {
                    ContentType = extension.TrimStart('.').ToLowerInvariant(),
                    FilePath = chat.ImageUrl,
                    OriginalName = Path.GetFileName(chat.ImageUrl)
                };

                var url = await _fileService.CreateFile(file, chat.CreatedBy);

                chat.ImageUrl = url;
                await _chatRepo.Update(chat);
            }
        }

        var recordings = await _recordingRepo.GetByExpression(x => x.IsDeleted == false);

        if (recordings != null)
        {
            foreach (var recording in recordings)
            {
                if (string.IsNullOrWhiteSpace(recording.FilePath))
                    continue;

                var extension = Path.GetExtension(recording.FilePath);

                if (string.IsNullOrWhiteSpace(extension))
                    continue;

                var file = new CreateFileDto
                {
                    ContentType = extension.TrimStart('.').ToLowerInvariant(),
                    FilePath = recording.FilePath,
                    OriginalName = string.IsNullOrWhiteSpace(recording.FileName)
                        ? Path.GetFileName(recording.FilePath)
                        : recording.FileName
                };

                var url = await _fileService.CreateFile(file, recording.CreatedBy);

                recording.FilePath = url;
                await _recordingRepo.Update(recording);
            }
        }
    }
}