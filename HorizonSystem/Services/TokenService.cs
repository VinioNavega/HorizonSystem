namespace HorizonSystem.Services
{
     public class TokenService
     {
         /*public static string GenerateToken(Usuario usuario, IConfiguration configuration)
         {
             var claims = new[]
             {
                 new Claim(ClaimTypes.Name, usuario.Login),
                 new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString())
             };

             var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]));
             var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

             var token = new JwtSecurityToken(
                 issuer: configuration["Jwt:Issuer"],
                 audience: configuration["Jwt:Audience"],
                 claims: claims,
                 expires: DateTime.Now.AddMinutes(30),
                 signingCredentials: creds);

             return new JwtSecurityTokenHandler().WriteToken(token);
         }*/
     }
}
