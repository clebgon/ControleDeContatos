using ControleDeContatos.Filters;
using ControleDeContatos.Helper;
using ControleDeContatos.Models;
using ControleDeContatos.Repositorio;
using Microsoft.AspNetCore.Mvc;

namespace ControleDeContatos.Controllers
{
    [PaginaParaUsuarioLogado]
    public class ContatoController : Controller
    {
        private readonly IContatoRepositorio _contatoRepositorio;
        private readonly ISessao _sessao;

        public ContatoController(IContatoRepositorio contatoRepositorio, ISessao sessao)
        {
            _contatoRepositorio = contatoRepositorio;
            _sessao = sessao;
        }

        public IActionResult Index()
        {
            var usuario = _sessao.BuscarSessaoDoUsuario();

            if (usuario == null)
            {
                return RedirectToAction("Index", "Login");
            }

            int usuarioId = usuario.Id;

            var contatos = _contatoRepositorio.BuscarTodos(usuarioId);

            return View(contatos);
        }

        public IActionResult Criar()
        {
            return View();
        }

        public IActionResult Editar(int id)
        {
            UsuarioModel usuarioLogado = _sessao.BuscarSessaoDoUsuario();
            ContatoModel contato = _contatoRepositorio.ListarPorId(id);

            if (contato == null || contato.UsuarioId != usuarioLogado.Id)
            {
                return RedirectToAction("Index");
            }

            return View(contato);
        }

        public IActionResult ApagarConfirmacao(int id)
        {
            UsuarioModel usuarioLogado = _sessao.BuscarSessaoDoUsuario();
            ContatoModel contato = _contatoRepositorio.ListarPorId(id);

            if (contato == null || contato.UsuarioId != usuarioLogado.Id)
            {
                return RedirectToAction("Index");
            }

            return View(contato);
        }

        public IActionResult Apagar(int id)
        {
            try
            {
                UsuarioModel usuarioLogado = _sessao.BuscarSessaoDoUsuario();
                ContatoModel contato = _contatoRepositorio.ListarPorId(id);

                if (contato == null || contato.UsuarioId != usuarioLogado.Id)
                {
                    return RedirectToAction("Index");
                }

                bool apagado = _contatoRepositorio.Apagar(id);

                TempData["MensagemSucesso"] = apagado
                    ? "Contato apagado com sucesso!"
                    : "Ops, não conseguimos apagar seu contato!";

                return RedirectToAction("Index");
            }
            catch (System.Exception erro)
            {
                TempData["MensagemErro"] = $"Erro ao apagar contato: {erro.Message}";
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public IActionResult Criar(ContatoModel contato)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    UsuarioModel usuarioLogado = _sessao.BuscarSessaoDoUsuario();
                    contato.UsuarioId = usuarioLogado.Id;

                    _contatoRepositorio.Adicionar(contato);

                    TempData["MensagemSucesso"] = "Contato cadastrado com sucesso";
                    return RedirectToAction("Index");
                }

                return View(contato);
            }
            catch (System.Exception erro)
            {
                TempData["MensagemErro"] = $"Erro ao cadastrar contato: {erro.Message}";
                return View(contato);
            }
        }

        [HttpPost]
        public IActionResult Alterar(ContatoModel contato)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    UsuarioModel usuarioLogado = _sessao.BuscarSessaoDoUsuario();

                    // Garante que o contato pertence ao usuário
                    ContatoModel contatoBanco = _contatoRepositorio.ListarPorId(contato.Id);

                    if (contatoBanco == null || contatoBanco.UsuarioId != usuarioLogado.Id)
                    {
                        return RedirectToAction("Index");
                    }

                    contato.UsuarioId = usuarioLogado.Id;

                    _contatoRepositorio.Atualizar(contato);

                    TempData["MensagemSucesso"] = "Contato alterado com sucesso";
                    return RedirectToAction("Index");
                }

                return View("Editar", contato);
            }
            catch (System.Exception erro)
            {
                TempData["MensagemErro"] = $"Erro ao atualizar contato: {erro.Message}";
                return RedirectToAction("Index");
            }
        }
    }
}
