using System;
using System.Collections.Generic;
using System.Text;

namespace DTO
{
    public record CategoryDTO
    (
        //In C#, properties are written in PascalCase: Id
        int id,
        string CategoryName
    );
}
