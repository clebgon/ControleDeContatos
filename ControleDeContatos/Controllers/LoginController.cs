using ControleDeContatos.Helper;
using ControleDeContatos.Models;
using ControleDeContatos.Repositorio;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ControleDeContatos.Controllers
{
    public class LoginController : Controller
    {
        private readonly IUsuarioRepositorio _usuarioRepositorio;
        private readonly ISessao _sessao;
        private readonly IEmail _email;

        public LoginController(
            IUsuarioRepositorio usuarioRepositorio,
            ISessao sessao,
            IEmail email)
        {
            _usuarioRepositorio = usuarioRepositorio;
            _sessao = sessao;
            _email = email;
        }

        public IActionResult Index()
        {
            if (_sessao.BuscarSessaoDoUsuario() != null)
                return RedirectToAction("Index", "Home");

            return View();
        }

        public IActionResult RedefinirSenha()
        {
            return View();
        }

        public IActionResult Sair()
        {
            _sessao.RemoverSessaoUsuario();
            return RedirectToAction("Index", "Login");
        }

        // 🔹 AÇÃO DE TESTE DE SMTP (pode remover depois)
        public IActionResult TestarEmail()
        {
            bool ok = _email.Enviar(
                "seuemail@gmail.com",
                "Teste SMTP - Sistema de Contatos",
                "<h3>Funcionou!</h3><p>O envio de e-mail está OK.</p>"
            );

            return Content(ok
                ? "✅ EMAIL ENVIADO COM SUCESSO"
                : "❌ FALHA NO ENVIO");
        }

        [HttpPost]
        public IActionResult Entrar(LoginModel loginModel)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View("Index");

                UsuarioModel usuario =
                    _usuarioRepositorio.BuscarPorLogin(loginModel.Login);

                if (usuario == null || !usuario.SenhaValida(loginModel.Senha))
                {
                    TempData["MensagemErro"] =
                        "Usuário e/ou senha inválido(s).";
                    return View("Index");
                }

                _sessao.CriarSessaoDoUsuario(usuario);
                return RedirectToAction("Index", "Home");
            }
            catch (Exception)
            {
                TempData["MensagemErro"] =
                    "Erro ao realizar login. Tente novamente.";
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public IActionResult EnviarLinkParaRedefinirSenha(
            RedefinirSenhaModel redefinirSenhaModel)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    TempData["MensagemErro"] =
                        "Preencha corretamente os dados.";
                    return RedirectToAction("Index");
                }

                UsuarioModel usuario =
                    _usuarioRepositorio.BuscarPorEmailELogin(
                        redefinirSenhaModel.Email,
                        redefinirSenhaModel.Login);

                if (usuario == null)
                {
                    TempData["MensagemErro"] =
                        "Usuário não encontrado.";
                    return RedirectToAction("Index");
                }

                // 🔐 1️⃣ Gera nova senha (texto)
                string novaSenha = usuario.GerarNovaSenha();

                // 📧 2️⃣ Monta e-mail
                string mensagem = $@"
                    <p>Olá,</p>
                    <p>Sua nova senha é:</p>
                    <h3>{novaSenha}</h3>
                    <p>Recomendamos alterá-la após o login.</p>";

                // 📤 3️⃣ Envia o e-mail
                bool enviado = _email.Enviar(
                    usuario.Email,
                    "Sistema de Contatos - Nova Senha",
                    mensagem);

                if (!enviado)
                {
                    TempData["MensagemErro"] =
                        "Não foi possível enviar o e-mail.";
                    return RedirectToAction("Index");
                }

                // 🔒 4️⃣ Converte senha em hash e salva
                usuario.SetSenhaHash();
                _usuarioRepositorio.Atualizar(usuario);

                TempData["MensagemSucesso"] =
                    "Uma nova senha foi enviada para seu e-mail.";

                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                TempData["MensagemErro"] =
                    "Erro ao redefinir senha. Tente novamente.";
                return RedirectToAction("Index");
            }
        }
    }
}
