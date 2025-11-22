using Microsoft.AspNetCore.Mvc;
using Telegram.Bot;
using Telegram.Bot.Types;
using TelegramBot.Services.BotService;

namespace TelegramBot.Controllers
{
    [ApiController]
    [Route("api/bot")]
    public class BotController : Controller
    {
        private readonly TelegramBotClient _botClient;

        public BotController(BotService botService)
        {
            _botClient = botService.GetBotClient();
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok("Bot Started");
        }
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody]Update update)
        {
            if (update.Message != null)
            {
                long chatId = update.Message.Chat.Id;
                string messageText = update.Message.Text ?? "";
                await _botClient.SendMessage(chatId, messageText);
            }
            return Ok();
        }
    }
}
