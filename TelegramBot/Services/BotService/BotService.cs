using Telegram.Bot;

namespace TelegramBot.Services.BotService
{
    public class BotService
    {
        private readonly TelegramBotClient _botClient;

        public BotService()
        {
            string token = "8363952396:AAF5trV03fPtd_HKs6lmY2DBcmkYRqZnlNo";
            _botClient = new TelegramBotClient(token);
            _botClient.SetWebhook("https://pd421bot.somee.com/api/bot").Wait(); // створити свій сайт і сертифікат на somee.com

        }
        public TelegramBotClient GetBotClient()
        {
            return _botClient;
        }
    }
}
