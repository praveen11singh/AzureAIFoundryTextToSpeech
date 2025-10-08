using System;
using System.Threading.Tasks;
using Microsoft.CognitiveServices.Speech;

class Program
{
    static async Task Main(string[] args)
    {
        var subscriptionKey = "";
        var subscriptionRegion = "";

        var config = SpeechConfig.FromSubscription(subscriptionKey, subscriptionRegion);
        config.SpeechSynthesisVoiceName = "en-US-JennyNeural";

        Console.WriteLine("Type something to hear it spoken aloud (type 'exit' to quit):");

        while (true)
        {
            Console.Write(">> ");
            string text = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(text) || text.ToLower() == "exit")
                break;

            using var synthesizer = new SpeechSynthesizer(config);
            using var result = await synthesizer.SpeakTextAsync(text);

            if (result.Reason == ResultReason.SynthesizingAudioCompleted)
            {
                Console.WriteLine($"✅ Speech synthesized for: \"{text}\"");
            }
            else if (result.Reason == ResultReason.Canceled)
            {
                var cancellation = SpeechSynthesisCancellationDetails.FromResult(result);
                Console.WriteLine($"❌ CANCELED: Reason={cancellation.Reason}");

                if (cancellation.Reason == CancellationReason.Error)
                {
                    Console.WriteLine($"ErrorCode={cancellation.ErrorCode}");
                    Console.WriteLine($"ErrorDetails={cancellation.ErrorDetails}");
                }
            }
        }

        Console.WriteLine("Goodbye!");
    }
}