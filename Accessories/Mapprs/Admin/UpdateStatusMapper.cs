using Accessories.DTOs.Admin;
using Accessories.Models;

namespace Accessories.Mapprs.Admin
{
    public class UpdateStatusMapper
    {
        public static void MapToOrderStatus (Order order, UpdateStatusDTO dto)
        {
            order.Status = dto.Status;
        }
    }
}
