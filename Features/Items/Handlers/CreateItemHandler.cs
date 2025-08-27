using MediatR;
using MediatRDemo.Data;
using MediatRDemo.Features.Items.Commands;
using MediatRDemo.Models;

namespace MediatRDemo.Features.Items.Handlers
{
    public class CreateItemHandler(DataContext db) : IRequestHandler<CreateItemCommand, Item>
    {

        public async Task<Item> Handle(CreateItemCommand request, CancellationToken ct)
        {
            var item = new Item { Name = request.Name, Price = request.Price };
            db.Items.Add(item);
            await db.SaveChangesAsync(ct);
            return item;
        }

    }
}
