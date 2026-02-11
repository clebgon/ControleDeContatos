using ControleDeContatos.Enums;
using ControleDeContatos.Helper;
using System;
using System.ComponentModel.DataAnnotations;

namespace ControleDeContatos.Models
{
    public class UsuarioModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Digite o nome do usuário")]
        public string Nome { get; set; }

        [Required(ErrorMessage = "Digite o login do usuário")]
        public string Login { get; set; }

        [Required(ErrorMessage = "Digite o e-mail do usuário")]
        [EmailAddress(ErrorMessage = "O e-mail informado não é válido")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Informe o perfil do usuário")]
        public PerfilEnum Perfil { get; set; }

        [Required]
        public string Senha { get; set; }

        // 🔐 indica se a senha foi gerada pelo sistema
        public bool SenhaTemporaria { get; set; }

        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        // 🧠 construtor padrão
        public UsuarioModel()
        {
            DataCadastro = DateTime.Now;
            SenhaTemporaria = false;
        }

        // 🔎 valida senha
        public bool SenhaValida(string senha)
        {
            return Senha == senha.GerarHash();
        }

        // 🔒 define senha definitiva
        public void SetSenhaHash()
        {
            Senha = Senha.GerarHash();
            SenhaTemporaria = false;
            DataAtualizacao = DateTime.Now;
        }

        // 🔑 gera senha temporária
        public string GerarNovaSenha()
        {
            string novaSenha = Guid.NewGuid()
                .ToString("N")
                .Substring(0, 8);

            Senha = novaSenha.GerarHash();
            SenhaTemporaria = true;
            DataAtualizacao = DateTime.Now;

            return novaSenha;
        }
    }
}
