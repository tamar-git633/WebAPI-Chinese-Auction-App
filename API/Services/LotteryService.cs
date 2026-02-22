using API.Interfaces;
using API.Models;
using API.DTOs;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace API.Services
{
    public class LotteryService : IlotteryService
    {
        private readonly IlotteryRepository _lotteryRepository;
        private readonly ILogger<LotteryService> _logger;

        public LotteryService(IlotteryRepository lotteryRepository, ILogger<LotteryService> logger)
        {
            _lotteryRepository = lotteryRepository;
            _logger = logger;
        }

        public async Task<PersonDTOs?> MakeLottery(int presentId)
        {
            try
            {
                var winner = await _lotteryRepository.MakeLottery(presentId);

                if (winner == null)
                {
                    return null;
                }

                await _lotteryRepository.UpdatePresentWinner(presentId, winner.Id);

                // הגדרת שם זמני למתנה מכיוון שלא ניגשנו לאובייקט Present
                string presentDisplay = "מתנה מס' " + presentId;

                await SendWinnerEmail(winner, presentDisplay);
                await LogWinnerToFile(winner, presentDisplay);

                var dto = new PersonDTOs
                {
                    Id = winner.Id,
                    FirstName = winner.FirstName,
                    LastName = winner.LastName,
                    Email = winner.Email,
                    Phone = winner.Phone,
                    UserName = winner.UserName
                };

                return dto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in LotteryService for present {PresentId}", presentId);
                throw;
            }
        }

        private async Task SendWinnerEmail(Person winner, string presentName)
        {
            try
            {
                using (var mail = new MailMessage())
                {
                    mail.From = new MailAddress("R0527167315@gmail.com");
                    mail.To.Add(winner.Email);
                    mail.Subject = "מזל טוב! זכית בהגרלה";
                    mail.Body = "<div dir='rtl'><h2>שלום " + winner.FirstName + "!</h2><p>זכית ב: <strong>" + presentName + "</strong></p></div>";
                    mail.IsBodyHtml = true;

                    using (var smtp = new SmtpClient("smtp.gmail.com", 587))
                    {
                        smtp.Credentials = new NetworkCredential("R0527167315@gmail.com", "hhli hiof qxwm spxi");
                        smtp.EnableSsl = true;
                        await smtp.SendMailAsync(mail);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Email failed to {Email}", winner.Email);
            }
        }

        private async Task LogWinnerToFile(Person winner, string presentName)
        {
            try
            {
                string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "LotteryFiles");
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string filePath = Path.Combine(folderPath, "lottery_winners.txt");
                string content = "Date: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm") + " | Present: " + presentName + " | Winner: " + winner.FirstName + " " + winner.LastName + Environment.NewLine;
                await File.AppendAllTextAsync(filePath, content);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Logging failed");
            }
        }
    }
}