using MediatR;
using MediatRDemo.Data;
using MediatRDemo.Features.Items.Queries;
using MediatRDemo.Models;
using Microsoft.EntityFrameworkCore;

namespace MediatRDemo.Features.Items.Handlers
{
    public class GetAllItemsHandler(DataContext db) : IRequestHandler<GetAllItemsQuery, List<Item>>
    {

        public async Task<List<Item>> Handle(GetAllItemsQuery request, CancellationToken ct)
        {
            return await db.Items.ToListAsync(ct);
        }

    }
}
