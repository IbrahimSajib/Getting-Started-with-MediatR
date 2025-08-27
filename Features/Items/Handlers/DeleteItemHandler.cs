using MediatR;
using MediatRDemo.Data;
using MediatRDemo.Features.Items.Commands;

namespace MediatRDemo.Features.Items.Handlers
{
    public class DeleteItemHandler(DataContext db) : IRequestHandler<DeleteItemCommand, bool>
    {

        public async Task<bool> Handle(DeleteItemCommand request, CancellationToken ct)
        {
            var item = await db.Items.FindAsync(request.Id, ct);
            if (item is null) return false;
            db.Items.Remove(item);
            await db.SaveChangesAsync(ct);
            return true;
        }

    }
}
