using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


    namespace _18._4._1_
    {
        class CommandDownloadVideo : ICommand
        {
            VideoService _videoService;
            string _videoUrl;
            string _outputPath;

            public CommandDownloadVideo(VideoService videoService, string videoUrl, string outputPath)
            {
                _videoService = videoService;
                _videoUrl = videoUrl;
                _outputPath = outputPath;
            }

            public async Task ExecuteAsync()
            {
                await _videoService.DownloadVideoAsync(_videoUrl, _outputPath);
                Console.WriteLine("Скачивание завершено.");
            }
        }
    }
