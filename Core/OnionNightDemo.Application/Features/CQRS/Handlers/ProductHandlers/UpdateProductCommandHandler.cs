using OnionNightDemo.Application.Features.CQRS.Commands.ProductCommands;
using OnionNightDemo.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionNightDemo.Application.Features.CQRS.Handlers.ProductHandlers
{
    public class UpdateProductCommandHandler
    {
        private readonly DemoContext _context;
        public UpdateProductCommandHandler(DemoContext context)
        {
            _context = context;
        }
        public async Task Handle(UpdateProductCommand command)
        {
            var value = await _context.Products.FindAsync(command.ProductId);
            value.ProductName = command.ProductName;
            value.ProductPrice = command.ProductPrice;
            value.ProductStock = command.ProductStock;
            await _context.SaveChangesAsync();
        }
    }
}
