using YoutubeExplode;
using System;
using System.Threading.Tasks;
using YoutubeExplode;

namespace _18._4._1_
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var youtubeClient = new YoutubeClient();
            var videoService = new VideoService(youtubeClient);
            var invoker = new Invoker();

            Console.Write("Введите ссылку на YouTube-видео: ");
            string url = Console.ReadLine();

            Console.Write("Введите путь для сохранения видео (например, C:\\video.mp4): ");
            string outputPath = Console.ReadLine();

            var infoCmd = new CommandGetInformations(videoService, url);
            var downloadCmd = new CommandDownloadVideo(videoService, url, outputPath);

            Console.WriteLine("\n1 - Получить информацию о видео");
            Console.WriteLine("2 - Скачать видео");
            Console.Write("Ваш выбор: ");
            string choice = Console.ReadLine();

            ICommand selectedCommand = choice switch
            {
                "1" => infoCmd,
                "2" => downloadCmd,
                _ => null
            };

            if (selectedCommand == null)
            {
                Console.WriteLine("Неверный выбор.");
                return;
            }

            invoker.SetCommand(selectedCommand);

            await invoker.ExecuteAsync();
        }
    }
}

