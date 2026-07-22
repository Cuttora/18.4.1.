using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _18._4._1_
{
    class CommandGetInformations : ICommand
    {
         VideoService _videoService;
         string _videoUrl;

        public CommandGetInformations(VideoService videoService, string videoUrl)
        {
            _videoService = videoService;
            _videoUrl = videoUrl;
        }

        public async Task ExecuteAsync()
        {
            var video = await _videoService.GetVideoInfoAsync(_videoUrl);
            Console.WriteLine($"Название: {video.Title}");
            Console.WriteLine($"Описание: {video.Description}");
        }
    }
}
