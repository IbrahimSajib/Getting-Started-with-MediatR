using MediatR;
using MediatRDemo.Data;
using MediatRDemo.Features.Items.Queries;
using MediatRDemo.Models;

namespace MediatRDemo.Features.Items.Handlers
{
    public class GetItemByIdHandler(DataContext db) : IRequestHandler<GetItemByIdQuery, Item?>
    {

        public async Task<Item?> Handle(GetItemByIdQuery request, CancellationToken ct)
        {
            return await db.Items.FindAsync(request.Id, ct);
        }
            
    }
}
