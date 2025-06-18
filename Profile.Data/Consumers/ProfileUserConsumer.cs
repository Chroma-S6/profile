using Interaction.Contract.Events;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Post.Contract.Events;
using Profile.Contract.Events;
using Profile.Data.DbContext;
using Profile.Data.Dbo;
using Profile.Domain;
using Profile.Domain.Repositories.Interfaces;

namespace Profile.Data.Consumers;

public class ProfileUserConsumer(IUserRepository userRepository) : IConsumer<InteractionUserDataDeleted>, IConsumer<PostUserDataDeleted>
{
    public async Task Consume(ConsumeContext<InteractionUserDataDeleted> context)
    {
        if(!await userRepository.RegisterServiceAsDeleted(context.Message.Id, UserDataService.Interaction))
        {
            return;
        }

        await userRepository.DeleteUser(context.Message.Id);
    }

    public async Task Consume(ConsumeContext<PostUserDataDeleted> context)
    {
        if(!await userRepository.RegisterServiceAsDeleted(context.Message.Id, UserDataService.Post))
        {
            return;
        }

        await userRepository.DeleteUser(context.Message.Id);
    }
}