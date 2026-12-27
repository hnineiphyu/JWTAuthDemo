using Microsoft.Identity.Client;

namespace JWTAuthDemo.Models
{
    public class TokenModel // to pass token from client to server 
    {
        public string Token { get; set; }
        public string RefreshToken { get; set; }
    }
}
