using System;
using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;

namespace ControleDeContatos.Helper
{
    public class Email : IEmail
    {
        private readonly IConfiguration _configuration;

        public Email(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public bool Enviar(string emailDestino, string assunto, string mensagem)
        {
            try
            {
                var mail = new MailMessage();
                mail.From = new MailAddress("clebgon@gmail.com");
                mail.To.Add(emailDestino);
                mail.Subject = assunto;
                mail.Body = mensagem;
                mail.IsBodyHtml = true;

                var smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.EnableSsl = true;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new NetworkCredential(
                    "clebgon@gmail.com",
                    "amrjjfounxjuorpb" // senha de app SEM espaços
                );

                smtp.Send(mail);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao enviar email: {ex.Message}", ex);
            }
        }

    }
}
