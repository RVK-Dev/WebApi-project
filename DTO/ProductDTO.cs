using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DTO
{
    public record ProductResDTO
    (
       
        int id,

        string ProductName,

        int CategoryName,

        int Price,

        string Description,

        string ImageName
    );


}
