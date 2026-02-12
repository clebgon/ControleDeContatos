using ControleDeContatos.Enums;
using ControleDeContatos.Helper;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ControleDeContatos.Models
{
    public class UsuarioModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Digite o nome do usuário")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "Digite o login do usuário")]
        public string Login { get; set; } = string.Empty;

        [Required(ErrorMessage = "Digite o e-mail do usuário")]
        [EmailAddress(ErrorMessage = "O e-mail informado não é válido")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe o perfil do usuário")]
        public PerfilEnum Perfil { get; set; }

        [Required]
        public string Senha { get; set; } = string.Empty;

        // 🔐 Indica se a senha foi gerada automaticamente
        public bool SenhaTemporaria { get; set; } = false;

        public DateTime DataCadastro { get; set; } = DateTime.Now;
        public DateTime? DataAtualizacao { get; set; }

        // 🔗 Relacionamento 1:N (Um usuário tem muitos contatos)
        [ValidateNever]
        public virtual List<ContatoModel> Contatos { get; set; } = new List<ContatoModel>();


        // ===============================
        // 🔎 Validação de Senha
        // ===============================
        public bool SenhaValida(string senha)
        {
            return Senha == senha.GerarHash();
        }


        // ===============================
        // 🔒 Define senha definitiva
        // ===============================
        public void SetSenhaHash()
        {
            Senha = Senha.GerarHash();
            SenhaTemporaria = false;
            DataAtualizacao = DateTime.Now;
        }

        public void SetNovaSenha(string novaSenha)
        {
            Senha = novaSenha.GerarHash();
            SenhaTemporaria = false;
            DataAtualizacao = DateTime.Now;
        }


        // ===============================
        // 🔑 Gera senha temporária
        // ===============================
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
