using MediatR;
using MediatRDemo.Models;

namespace MediatRDemo.Features.Items.Commands
{
    public record CreateItemCommand(string Name, decimal Price) : IRequest<Item>;
}