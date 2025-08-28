using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionNightDemo.Application.Features.CQRS.Commands.ProductCommands
{
    public class RemoveProductCommand
    {
        public int ProductId { get; set; }
        public RemoveProductCommand(int productId)
        {
            ProductId = productId;
        }
    }
}
