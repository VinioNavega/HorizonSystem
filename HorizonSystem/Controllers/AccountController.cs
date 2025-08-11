using HorizonSystem.Data;
using HorizonSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
// using Microsoft.IdentityModel.Tokens; // Para JWT
// using System.IdentityModel.Tokens.Jwt; // Para JWT
// using System.Security.Claims; // Para claims em JWT
// using Microsoft.AspNetCore.Authorization; // Para [Authorize]
// using Microsoft.AspNetCore.Identity; // Para Identity externa
// using Microsoft.AspNetCore.Authentication.Google; // Exemplo de externa

namespace HorizonSystem.Controllers
{
    using BCrypt.Net;
    using System.Linq;
    using System;
    using Microsoft.Extensions.Logging;    

    public class AccountController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<AccountController> _logger;

        public AccountController(AppDbContext context, ILogger<AccountController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // POST: Login
        [HttpPost]
        public IActionResult Login(string login, string senha)
        {
            try
            {
                _logger.LogInformation("Tentando login para usuário: {Login}", login);

                // Tenta conectar com credenciais do usuário
                var userConnectionString = $"Host=localhost;Database=HorizonDb;Username={login};Password={senha}";
                var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
                optionsBuilder.UseNpgsql(userConnectionString);
                using var tempContext = new AppDbContext(optionsBuilder.Options);
                tempContext.Database.OpenConnection();  // Testa conexão

                // Conexão sucesso: armazena na sessão
                HttpContext.Session.SetString("ConnectionString", userConnectionString);

                // Busca usuário (com conexão do usuário)
                var usuario = tempContext.Usuarios
                    .Include(u => u.Pessoa)
                    .Include(u => u.Pessoa.TipoPessoa)
                    .FirstOrDefault(u => u.Login == login && u.Ativo);

                if (usuario == null)
                {
                    // Para app real com JWT:
                    // var token = GenerateJwtToken(login);
                    // return Ok(new { token });
                    _logger.LogWarning("Usuário {Login} não encontrado. Redirecionando para cadastro.", login);
                    TempData["Login"] = login;
                    TempData["Senha"] = senha;  // Inseguro em produção
                    return RedirectToAction("Cadastro");
                }

                if (!BCrypt.Verify(senha, usuario.Senha))
                {
                    _logger.LogWarning("Senha incorreta para usuário {Login}.", login);
                    TempData["ErrorMessage"] = "Senha incorreta. Tente novamente.";
                    return View("Login");
                }

                // Atualiza Data_Ultimo_Login com SQL raw (exemplo)
                tempContext.Database.ExecuteSqlRaw($"UPDATE \"USUARIO\" SET \"Data_Ultimo_Login\" = CURRENT_TIMESTAMP WHERE \"Id\" = {usuario.Id}");

                HttpContext.Session.SetInt32("UserId", usuario.Id);
                HttpContext.Session.SetString("UserName", usuario.Pessoa.Nome);

                // Para app real com JWT:
                // var token = GenerateJwtToken(usuario);
                // return Ok(new { token });

                return RedirectToAction("EditarPessoa", new { id = usuario.Pessoa_Id });
            }
            catch (PostgresException ex) when (ex.SqlState == "28P01") // Erro de autenticação
            {
                _logger.LogWarning("Falha na autenticação para usuário {Login}. Redirecionando para cadastro.", login);
                TempData["Login"] = login;
                TempData["Senha"] = senha;
                return RedirectToAction("Cadastro");
            }
            catch (PostgresException ex) when (ex.SqlState == "42P01")
            {
                _logger.LogError(ex, "Tabela não encontrada durante login.");
                TempData["ErrorMessage"] = "Erro: Tabela não encontrada no banco. Contate o administrador.";
                return View("Login");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao processar login para {Login}", login);
                TempData["ErrorMessage"] = $"Erro ao processar login: {ex.Message}";
                return View("Login");
            }
        }

        // GET: Cadastro
        [HttpGet]
        public IActionResult Cadastro()
        {
            try
            {
                var tiposPessoa = _context.TiposPessoa.ToList();
                _logger.LogInformation("Tipos de pessoa carregados: {Count}", tiposPessoa.Count);

                if (!tiposPessoa.Any())
                {
                    TempData["ErrorMessage"] = "Nenhum tipo de pessoa encontrado no banco. Contate o administrador.";
                }

                ViewBag.TiposPessoa = tiposPessoa;
                return View();
            }
            catch (PostgresException ex) when (ex.SqlState == "42P01")
            {
                _logger.LogError(ex, "Tabela TIPOS_PESSOA não encontrada no banco.");
                TempData["ErrorMessage"] = "Erro: Tabela TIPOS_PESSOA não encontrada no banco. Contate o administrador.";
                ViewBag.TiposPessoa = new List<TipoPessoa>();
                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao carregar tipos de pessoa.");
                TempData["ErrorMessage"] = $"Erro ao carregar tipos de pessoa: {ex.Message}";
                ViewBag.TiposPessoa = new List<TipoPessoa>();
                return View();
            }
        }

        // POST: Cadastro
        [HttpPost]
        public IActionResult Cadastro(Pessoa pessoa, string login, string senha)
        {
            try
            {
                // Validação: Verificar se o login já existe
                if (_context.Usuarios.Any(u => u.Login == login))
                {
                    TempData["ErrorMessage"] = "Erro ao salvar: O login já está em uso.";
                    ViewBag.TiposPessoa = _context.TiposPessoa.ToList();
                    return View(pessoa);
                }

                // Validação: Verificar se Tipo_Pessoa_Id é válido
                if (pessoa.Tipo_Pessoa_Id <= 0 || !_context.TiposPessoa.Any(t => t.Id == pessoa.Tipo_Pessoa_Id))
                {
                    TempData["ErrorMessage"] = "Erro ao salvar: Selecione um tipo de pessoa válido.";
                    ViewBag.TiposPessoa = _context.TiposPessoa.ToList();
                    return View(pessoa);
                }

                if (ModelState.IsValid)
                {
                    // Salva Pessoa
                    _context.Pessoas.Add(pessoa);
                    _context.SaveChanges();
                    _logger.LogInformation("Pessoa salva com ID {Id}", pessoa.Id);

                    // Cria e salva Usuario
                    var usuario = new Usuario
                    {
                        Login = login,
                        Senha = BCrypt.HashPassword(senha),
                        Pessoa_Id = pessoa.Id,
                        Data_Cadastro = DateTime.Now,
                        Ativo = true
                    };
                    _context.Usuarios.Add(usuario);
                    _context.SaveChanges();
                    _logger.LogInformation("Usuário salvo para login {Login}", login);

                    // Cria usuário real no PostgreSQL com SQL raw (exemplo)
                    _context.Database.ExecuteSqlRaw($@"
                    CREATE USER ""{login}"" WITH PASSWORD '{senha}';
                    GRANT CONNECT ON DATABASE ""HorizonDb"" TO ""{login}"";
                    GRANT USAGE ON SCHEMA public TO ""{login}"";
                    GRANT ALL PRIVILEGES ON ALL TABLES IN SCHEMA public TO ""{login}"";
                    GRANT ALL PRIVILEGES ON ALL SEQUENCES IN SCHEMA public TO ""{login}"";
                ");
                    _logger.LogInformation("Usuário PostgreSQL criado para {Login}", login);

                    // Para app real com JWT:
                    // var token = GenerateJwtToken(usuario);
                    // return Ok(new { token });

                    return RedirectToAction("Login");
                }

                TempData["ErrorMessage"] = "Erro ao salvar: Preencha todos os campos obrigatórios corretamente.";
            }
            catch (PostgresException ex) when (ex.SqlState == "42P01")
            {
                _logger.LogError(ex, "Tabela não encontrada durante cadastro.");
                TempData["ErrorMessage"] = "Erro: Tabela não encontrada no banco. Contate o administrador.";
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Erro ao salvar cadastro.");
                TempData["ErrorMessage"] = $"Erro ao salvar: {ex.InnerException?.Message ?? ex.Message}";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao salvar cadastro.");
                TempData["ErrorMessage"] = $"Erro ao salvar: {ex.Message}";
            }

            ViewBag.TiposPessoa = _context.TiposPessoa.ToList();
            return View(pessoa);
        }

        // GET: EditarPessoa
        [HttpGet]
        // [Authorize] // Para app real com JWT
        public IActionResult EditarPessoa(int id)
        {
            var pessoa = _context.Pessoas
                .Include(p => p.TipoPessoa)
                .FirstOrDefault(p => p.Id == id);

            if (pessoa == null) return NotFound();

            ViewBag.TiposPessoa = _context.TiposPessoa.ToList();
            return View(pessoa);
        }

        // POST: EditarPessoa
        [HttpPost]
        // [Authorize] // Para app real com JWT
        public IActionResult EditarPessoa(Pessoa pessoa)
        {
            if (ModelState.IsValid)
            {
                _context.Update(pessoa);
                _context.SaveChanges();
                return RedirectToAction("EditarPessoa", new { id = pessoa.Id });
            }

            ViewBag.TiposPessoa = _context.TiposPessoa.ToList();
            return View(pessoa);
        }

        // DELETE: DeleteUsuario
        [HttpDelete]
        // [Authorize] // Para app real com JWT
        public IActionResult DeleteUsuario(int id)
        {
            var usuario = _context.Usuarios.Find(id);
            if (usuario != null)
            {
                _context.Usuarios.Remove(usuario);
                _context.SaveChanges();
            }
            return Ok();
        }
    }
    //Callback para autenticação externa
    // [HttpGet]
    // public async Task<iactionresult> ExternalLoginCallback()
    // {
    //     var info = await _signInManager.GetExternalLoginInfoAsync();
    //     if (info == null) return RedirectToAction("Login");
    //     var result = await _signInManager.ExternalLoginSignInAsync(info.LoginProvider, info.ProviderKey, isPersistent: false);
    //     if (result.Succeeded)
    //     {
    //         // Gerar JWT ou sessão
    //         return RedirectToAction("EditarPessoa");
    //     }
    //     // Criar usuário local se novo
    //     return RedirectToAction("Login");
    // }</iactionresult>

}
