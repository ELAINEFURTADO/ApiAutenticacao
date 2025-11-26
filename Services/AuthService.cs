using apiAutenticacao.Data;
using apiAutenticacao.Models;
using apiAutenticacao.Models.DTO;
using apiAutenticacao.Models.Response;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static BCrypt.Net.BCrypt;

namespace apiAutenticacao.Services
{
    public class AuthService
    {

        private readonly AppDbContext _context;

        public AuthService(AppDbContext context) { 
        
        
        
          _context = context;
        
        
        
        }

        public async Task<ResponseLogin> Login( LoginDTO dadosUsuario)
        {



            Usuario? usuarioEncontrado = await _context.Usuarios.
                 FirstOrDefaultAsync(usuario => usuario.Email == dadosUsuario.Email);

            if (usuarioEncontrado != null)
            {

                bool IsValidPassaword = Verify(dadosUsuario.Senha, usuarioEncontrado.Senha);

                if (IsValidPassaword)
                {
                    {
                        return new ResponseLogin
                        {

                            Erro = false,
                            Message = "Login Realizado com Sucesso",
                            Usuario = usuarioEncontrado

                        };
                    }

                }
                return new ResponseLogin
                {

                    Erro = true,
                    Message = "Login não realizado Email ou senha incorreto",
                    Usuario = null


                };
            }

            return new ResponseLogin {

                Erro = true,
                Message = "Usuario não encontrado",


            };
        }


    }
}
