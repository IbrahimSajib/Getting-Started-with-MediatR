using MediatR;

namespace MediatRDemo.Features.Items.Commands
{
    public record DeleteItemCommand(int Id) : IRequest<bool>;
}