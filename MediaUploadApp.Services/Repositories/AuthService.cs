
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using MediaUploadApp.Data.Data;
using MediaUploadApp.Data.Models;
using MediaUploadApp.Data.Models.Auth;
using MediaUploadApp.Services.Helper;
using MediaUploadApp.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace MediaUploadApp.Services.Repositories
{
    public class AuthService : IAuthService
    {
        /*---------------------------------D I---------------------------------*/
        private readonly MediaFileDbContext _mediaFileDbContext; // Database context for accessing the database
        private readonly IConfiguration _config;  //Configuration for accessing app settings
        private readonly PasswordHasher<User> _hasher; //Password hasher for verifying passwords

        public AuthService(MediaFileDbContext mediaFileDbContext, IConfiguration config)
        {
            _mediaFileDbContext = mediaFileDbContext;
            _config = config;
            _hasher = new PasswordHasher<User>();
        }

        /*---------------------------------Create User---------------------------------*/
        public async Task<ServiceMessageResponse<User>> CreateUserAsync(User user, string password)
        {
            var response = new ServiceMessageResponse<User>();

            // 1. Validate username
            if (string.IsNullOrWhiteSpace(user.Username))
            {
                response.IsSuccess = false;
                response.Message = "Creating User in Auth Services";
                response.ErrorMessage = "Username cannot be empty";
                return response;
            }
            // 2. Check if user already exists
            var existingUser = await _mediaFileDbContext.Users.FirstOrDefaultAsync(u => u.Username.ToLower() == user.Username.ToLower());
            if (existingUser != null)
            {
                response.IsSuccess = false;
                response.Message = "Creating User in Auth Services";
                response.ErrorMessage = "Username already exists";
                return response;
            }
            // 3. Validate password
            if (string.IsNullOrWhiteSpace(password))
            {
                response.IsSuccess = false;
                response.Message = "Creating User in Auth Services";
                response.ErrorMessage = "Password cannot be empty";
                return response;
            }
            // 4. Hash password
            user.PasswordHash = _hasher.HashPassword(user, password);
            // 5. Save user
            _mediaFileDbContext.Users.Add(user);
            await _mediaFileDbContext.SaveChangesAsync();

            // 6. Return success
            response.IsSuccess = true;
            response.Message = "User Registered Successfully";
            response.Data = user;

            return response;
        }

        /*---------------------------------Find User---------------------------------*/

        public async Task<ServiceMessageResponse<User>> FindUserAsync(string Username, string Password)
        {
            var response = new ServiceMessageResponse<User>();
            //1. Checking for user
            var user = await _mediaFileDbContext.Users.FirstOrDefaultAsync(u => u.Username.ToLower() == Username.ToLower());
            if (user == null)
            {
                response.IsSuccess = false;
                response.Message = "Finding User";
                response.ErrorMessage = "User not found";
                return response;
            }

            //2. Verify password
            if(!VerifyPassword(user, Password))
            {
                response.IsSuccess = false;
                response.Message = "Finding User";
                response.ErrorMessage = "Invalid password";
                return response;
            }

            response.IsSuccess = true;
            response.Message = "User found successfully";
            response.Data = user;
            return response;

        }
        /*---------------------------------Generate Access Token---------------------------------*/
        public string GenerateAccessToken(User user)
        {
            var key = _config["JwtSettings:SecretKey"];
            var issuer = _config["JwtSettings:Issuer"];
            var audience = _config["JwtSettings:Audience"];
            //Claims: User information to be included in the token

            var claims = new[]{
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),// Unique identifier for the user
                new Claim(ClaimTypes.Name, user.Username),// Username of the user
                new Claim(JwtRegisteredClaimNames.Sub, user.Username), // Subject of the token
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),// Unique identifier for the token
                // if i want to assign roles to users, this is where i will add them   
            };
            //Coming To The Token
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key!)); // Symmetric security key for signing the token
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256); // Signing credentials using HMAC SHA256 algorithm
                                                                                                  //it is important to sign the token to ensure its integrity and authenticity and to be sure that it has not been tampered with while in transit

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims), // Set the claims for the token
                Expires = DateTime.UtcNow.AddMinutes(30), // Token expiration time (30 minutes)
                Issuer = issuer, // Issuer of the token
                Audience = audience, // Audience of the token
                SigningCredentials = credentials // Signing credentials
            };

            var tokenHandler = new JwtSecurityTokenHandler(); // Token handler for creating the token
            var token = tokenHandler.CreateToken(tokenDescriptor); // Create the token
            return tokenHandler.WriteToken(token); // Return the serialized token
        }

        /*---------------------------------Generate Refresh Token---------------------------------*/
        public string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using (var rng = System.Security.Cryptography.RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
                return Convert.ToBase64String(randomNumber);
            }
        }

        /*---------------------------------Save Refresh Token to DB---------------------------------*/
        public async Task SaveRefreshTokenAsync(int UserId, string refreshToken)
        {
            var token = new RefreshToken
            {
                Token = refreshToken,
                UserId = UserId,
                Expires = DateTime.UtcNow.AddDays(7)
            };
            _mediaFileDbContext.RefreshTokens.Add(token);
            await _mediaFileDbContext.SaveChangesAsync();
        }


        /*######################## Helper Method ####################################*/
        /*---------------------------------Password Hasher---------------------------------*/
        public bool VerifyPassword(User user, string enteredPassword)
        {
            var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, enteredPassword);
            return result == PasswordVerificationResult.Success;
        }
    }
}