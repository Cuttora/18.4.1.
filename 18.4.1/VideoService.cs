using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YoutubeExplode;
using YoutubeExplode.Converter;
using YoutubeExplode.Videos;

namespace _18._4._1_
{
    public class VideoService
    {
         YoutubeClient _client;

        public VideoService(YoutubeClient client)
        {
            _client = client;
        }

        public async Task<Video> GetVideoInfoAsync(string videoUrl)
        {
            return await _client.Videos.GetAsync(videoUrl);
        }

        public async Task DownloadVideoAsync(string videoUrl, string outputPath)
        {
            await _client.Videos.DownloadAsync(
                videoUrl,
                outputPath,
                builder => builder.SetPreset(ConversionPreset.UltraFast));
        }
    }
}
