using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DTO
{
    public record UserResDTO
    (
        [Required]
        int Id,
        [Required]
        string Name,
        [Required]
        string LastName,
        [EmailAddress]
        string Email
    );

    public record UserReqDTO
    (
       [Required]
       string Password,
       [Required]
       string Name,
       [Required]
       string LastName,
       [EmailAddress]
       string Email
    );

    public record UserLoginDTO
    (
       [EmailAddress]
       string Email,
       [Required]
       string Password
    );
}
