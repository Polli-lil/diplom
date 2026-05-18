using Plugin.TextToSpeech;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorldAroundAtlasApp.Services.Voices
{
    public static class VoiceService
    {
        public static async Task SpeakAsync(string text)
        {
            await CrossTextToSpeech.Current.Speak(text);
        }

        public static async Task SpeakWithSettingsAsync(string text)
        {
            await CrossTextToSpeech.Current.Speak(text,
                pitch: 1.0f,
                speakRate: 1.0f,
                volume: 1.0f);
        }

        public static async Task SpeakInRussianAsync(string text)
        {
            var locales = await CrossTextToSpeech.Current.GetInstalledLanguages();
            var russian = locales.FirstOrDefault(l => l.Language == "ru-RU");

            await CrossTextToSpeech.Current.Speak(text, crossLocale: russian);
        }
    }
}
