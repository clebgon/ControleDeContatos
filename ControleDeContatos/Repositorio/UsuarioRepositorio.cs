using ControleDeContatos.Data;
using ControleDeContatos.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ControleDeContatos.Repositorio
{
    public class UsuarioRepositorio : IUsuarioRepositorio
    {
        private readonly BancoContext _context;

        public UsuarioRepositorio(BancoContext context)
        {
            _context = context;
        }

        public UsuarioModel BuscarPorLogin(string login)
        {
            return _context.Usuarios.FirstOrDefault(x => x.Login.ToUpper() == login.ToUpper());
        }

        public UsuarioModel BuscarPorEmailELogin(string email, string login)
        {
            return _context.Usuarios.FirstOrDefault(x => x.Email.ToUpper() == email.ToUpper() && x.Login.ToUpper() == login.ToUpper());
        }

        // Implementação de ListarPorId
        public UsuarioModel ListarPorId(int id)
        {
            return _context.Usuarios.FirstOrDefault(x => x.Id == id);
        }

        // Implementação de BuscarPorID chamando ListarPorId
        public UsuarioModel BuscarPorID(int id)
        {
            return ListarPorId(id);
        }

        public List<UsuarioModel> BuscarTodos()
        {
            return _context.Usuarios
                .Include(x => x.Contatos)
                .ToList();
        }

        public UsuarioModel Adicionar(UsuarioModel usuario)
        {
            usuario.DataCadastro = DateTime.Now;
            usuario.SetSenhaHash();
            _context.Usuarios.Add(usuario);
            _context.SaveChanges();
            return usuario;
        }

        public UsuarioModel Atualizar(UsuarioModel usuario)
        {
            // Verifica se o usuário enviado é nulo
            if (usuario == null)
                throw new ArgumentNullException(nameof(usuario), "Usuário não pode ser nulo.");

            // Busca o usuário existente no banco
            UsuarioModel usuarioDB = ListarPorId(usuario.Id);

            if (usuarioDB == null)
                throw new Exception("Erro na atualização: usuário não encontrado.");

            // Valida campos obrigatórios
            if (string.IsNullOrWhiteSpace(usuario.Nome))
                throw new ArgumentException("Nome é obrigatório.", nameof(usuario.Nome));

            if (string.IsNullOrWhiteSpace(usuario.Email))
                throw new ArgumentException("Email é obrigatório.", nameof(usuario.Email));

            if (string.IsNullOrWhiteSpace(usuario.Login))
                throw new ArgumentException("Login é obrigatório.", nameof(usuario.Login));

            // Atualiza apenas os campos que podem mudar
            usuarioDB.Nome = usuario.Nome;
            usuarioDB.Email = usuario.Email;
            usuarioDB.Login = usuario.Login;
            usuarioDB.Perfil = usuario.Perfil;
            usuarioDB.DataAtualizacao = DateTime.Now;

            // Atualiza a senha apenas se for informada
            if (!string.IsNullOrWhiteSpace(usuario.Senha))
            {
                usuarioDB.Senha = usuario.Senha;
                usuarioDB.SetSenhaHash(); // Aplica hash na nova senha
            }

            try
            {
                _context.Usuarios.Update(usuarioDB);
                _context.SaveChanges();
            }
            catch (Exception erro)
            {
                // Mensagem de erro detalhada com interpolação
                throw new Exception($"Ops, não conseguimos atualizar seu usuário, tente novamente. Detalhe do erro: {erro.Message}");
            }

            return usuarioDB;
        }

        public bool AlterarSenha(AlterarSenhaModel alterarSenhaModel)
        {
            UsuarioModel usuarioDB = BuscarPorID(alterarSenhaModel.Id);

            if (usuarioDB == null)
                return false;

            // Verifica se a senha atual está correta
            if (!usuarioDB.SenhaValida(alterarSenhaModel.SenhaAtual))
                return false;

            // Verifica se a nova senha é igual à atual
            if (usuarioDB.SenhaValida(alterarSenhaModel.NovaSenha))
                return false;

            usuarioDB.SetNovaSenha(alterarSenhaModel.NovaSenha);
            usuarioDB.DataAtualizacao = DateTime.Now;

            _context.Usuarios.Update(usuarioDB);
            _context.SaveChanges();

            return true;
        }



        public bool Apagar(int id)
        {
            UsuarioModel usuarioDB = ListarPorId(id);

            if (usuarioDB == null)
                throw new Exception("Erro na exclusão: usuário não encontrado.");

            _context.Usuarios.Remove(usuarioDB);
            _context.SaveChanges();

            return true;
        }
        
    }
}