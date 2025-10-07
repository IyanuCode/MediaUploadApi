using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MediaUploadApp.Api.DTOs.AuthDto
{
    public class RegisterRequestDto
    {
        public string? Username { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }

        //I stopped here, i need to also do same at .Data
    }
}