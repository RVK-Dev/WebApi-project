using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DTO
{
    public record ProductResDTO
    (
       
        //In C#, properties are written in PascalCase: Id
        int id,

        string ProductName,

        string CategoryName,

        int Price,

        string Description,

        string ImageName
    );


}
