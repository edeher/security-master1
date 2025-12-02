using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Identity.Entities;
using Identity.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Identity.Services.Abstractions;
using Identity.Repositories.Abstractions;
using Identity.Dto.Responses;
using Identity.Dto.Requests;
using Identity.Entities.Configuration;

namespace Identity.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly ILogger<UserService> logger;
        private readonly IOptions<AppSettings> options;
        private readonly IPersonRepository personRepository;
        private readonly SignInManager<ApplicationUser> signInManager;

        public UserService(UserManager<ApplicationUser> userManager, ILogger<UserService> logger,
            IOptions<AppSettings> options, IPersonRepository personRepository,
            SignInManager<ApplicationUser> signInManager)
        {
            this.userManager = userManager;
            this.logger = logger;
            this.options = options;
            this.personRepository = personRepository;
            this.signInManager = signInManager;
        }

        public async Task<BaseResponseGeneric<RegisterResponseDto>> RegisterAsync(RegisterRequestDto request)
        {
            var response = new BaseResponseGeneric<RegisterResponseDto>();
            try
            {
                var user = new ApplicationUser
                {
                    UserName = request.Email,
                    Email = request.Email,
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    Age = request.Age,
                    DocumentNumber = request.DocumentNumber,
                    DocumentType = (DocumentTypeEnum)request.DocumentType,
                    EmailConfirmed = true
                };
                var resultado = await userManager.CreateAsync(user, request.ConfirmPassword);
                if (resultado.Succeeded)
                {
                    user = await userManager.FindByEmailAsync(request.Email);

                    if (user is not null)
                    {
                        await userManager.AddToRoleAsync(user, Constants.RoleCustomer);

                        var person = new Person()
                        {
                            Email = request.Email,
                            FullName = $"{request.FirstName} {request.LastName}"
                        };

                        await personRepository.AddAsync(person);

                        //TODO: Opcionalmente se podría enviar un email

                        response.Success = true;

                        var tokenResponse = await ConstruirToken(user);
                        response.Data = new RegisterResponseDto
                        {
                            UserId = user.Id,
                            Token = tokenResponse.Token,
                            ExpirationDate = tokenResponse.ExpirationDate
                        };
                    }
                }
                else
                {
                    response.Success = false;
                    response.ErrorMessage = string.Join(" ", resultado.Errors.Select(x => x.Description).ToArray());
                    logger.LogWarning(response.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                response.ErrorMessage = "Ocurrió un error al registrar el usuario.";
                logger.LogError(ex, "{ErrorMessage} {Message}", response.ErrorMessage, ex.Message);
            }
            return response;
        }

        public async Task<BaseResponseGeneric<LoginResponseDto>> LoginAsync(LoginRequestDto request)
        {
            var response = new BaseResponseGeneric<LoginResponseDto>();
            try
            {
                var resultado = await signInManager.PasswordSignInAsync(request.Username, request.Password, isPersistent: false, lockoutOnFailure: false);
                if (resultado.Succeeded)
                {
                    var user = await userManager.FindByEmailAsync(request.Username);
                    response.Success = true;
                    response.Data = await ConstruirToken(user);
                }
                else
                {
                    response.Success = false;
                    response.ErrorMessage = "Credenciales incorrectas.";
                }
            }
            catch (Exception ex)
            {
                response.ErrorMessage = "Ocurrió un error.";
                logger.LogError(ex, "{ErrorMessage} {Message}", response.ErrorMessage, ex.Message);
            }
            return response;
        }

        private async Task<LoginResponseDto> ConstruirToken(ApplicationUser user)
        {
            var claims = new List<Claim>()
            {
               new Claim(ClaimTypes.Email,user.Email), //Nunca enviar data sensible en un claim, ya que es leído por el cliente
               new Claim(ClaimTypes.Name,$"{user.FirstName} {user.LastName}"),
               new Claim(JwtRegisteredClaimNames.Aud,options.Value.Jwt.Audience)//Necesario cuando la Api será usada por otras Apis
            };

            var roles = await userManager.GetRolesAsync(user);
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            //firmando el JWT
            var llave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.Value.Jwt.JWTKey)); //nos valemos del proveedor de configuracion appsettings.Development.json para guardar una llaveJWT
            var credenciales = new SigningCredentials(llave, SecurityAlgorithms.HmacSha256);
            var expiracion = DateTime.UtcNow.AddSeconds(options.Value.Jwt.LifetimeInSeconds);//se puede configurar cualquier espacio de tiempo de validez de un token según las reglas de negocio

            var securityToken = new JwtSecurityToken(issuer: options.Value.Jwt.Issuer, audience: options.Value.Jwt.Audience, claims: claims, signingCredentials: credenciales, expires: expiracion);
            return new LoginResponseDto
            {
                Token = new JwtSecurityTokenHandler().WriteToken(securityToken),
                ExpirationDate = expiracion
            };
        }
    }
}
