using MediatR;
using MediatRDemo.Data;
using MediatRDemo.Features.Items.Commands;
using MediatRDemo.Models;
using System;

namespace MediatRDemo.Features.Items.Handlers
{
    public class UpdateItemHandler(DataContext db) : IRequestHandler<UpdateItemCommand, Item?>
    {

        public async Task<Item?> Handle(UpdateItemCommand request, CancellationToken ct)
        {
            var item = await db.Items.FindAsync(request.Id, ct);
            if (item is null) return null;

            item.Name = request.Name;
            item.Price = request.Price;
            await db.SaveChangesAsync(ct);
            return item;
        }

    }
}
