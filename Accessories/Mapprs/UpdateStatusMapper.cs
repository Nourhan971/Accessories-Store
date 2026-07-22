using Accessories.DTOs;
using Accessories.Models;

namespace Accessories.Mapprs
{
    public class UpdateStatusMapper
    {
        public static void MapToOrderStatus (Order order, UpdateStatusDTO dto)
        {
            order.Status = dto.Status;
        }
    }
}
