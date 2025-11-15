using Xabe.FFmpeg;

namespace Skill_Link__Final_Project_.Helper.Extension
{
    public static class FileExtension
    {
        public static async Task<bool> IsVideoDurationUnderAsync(this IFormFile file, int maxSeconds = 60)
        {
            var tempPath = Path.GetTempFileName();

            using (var stream = new FileStream(tempPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var mediaInfo = await FFmpeg.GetMediaInfo(tempPath);

            File.Delete(tempPath);

            return mediaInfo.Duration.TotalSeconds <= maxSeconds;
        }
    }
}
