using MediatR;
using MediatRDemo.Models;

namespace MediatRDemo.Features.Items.Queries
{
    public record GetItemByIdQuery(int Id) : IRequest<Item?>;
}