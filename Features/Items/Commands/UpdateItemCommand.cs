using MediatR;
using MediatRDemo.Models;

namespace MediatRDemo.Features.Items.Commands
{
    public record UpdateItemCommand(int Id, string Name, decimal Price) : IRequest<Item?>;
}