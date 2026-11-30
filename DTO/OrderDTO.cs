using System;
using System.Collections.Generic;
using System.Text;

namespace DTO
{

   public record OrderItemDTO
     (
        int ProductId,
        int Quantity
     );
    public record OrderResDTO
    (
        int Id,
       DateOnly? OrderDate,

        int? OrderSum,

        int? UserId,

        ICollection<OrderItemDTO> OrderItems 
    );

   
    public record OrderReqDTO
    (
       

       DateOnly? OrderDate,

        int? OrderSum,

        int? UserId,

        ICollection<OrderItemDTO> OrderItems
    );





}
