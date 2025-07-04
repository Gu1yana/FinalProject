using System.Net.Mail;
using System.Net;

namespace FinalProject.Services;

public class EmailSender:IEmailSender
{
	private readonly IConfiguration _config;

	public EmailSender(IConfiguration config)
	{
		_config = config;
	}

	public async Task SendEmailAsync(string to, string subject, string body)
	{
		var mail = _config["EmailSettings:AdminMail"];
		var pw = _config["EmailSettings:AdminPassword"];
		var host = _config["EmailSettings:SmtpHost"];
		var port = int.Parse(_config["EmailSettings:SmtpPort"]);

		var client = new SmtpClient(host, port)
		{
			EnableSsl = true,
			Credentials = new NetworkCredential(mail, pw)
		};

		var message = new MailMessage(mail, to, subject, body);
		message.IsBodyHtml = true;

		await client.SendMailAsync(message);
	}
}