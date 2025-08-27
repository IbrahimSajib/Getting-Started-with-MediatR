using MediatR;
using MediatRDemo.Models;

namespace MediatRDemo.Features.Items.Queries
{
    public record GetAllItemsQuery() : IRequest<List<Item>>;
}