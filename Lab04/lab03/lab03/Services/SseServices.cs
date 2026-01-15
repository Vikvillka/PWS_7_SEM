using lab03.Models;
using System.Threading.Channels;

namespace lab03.Services
{
    public interface ISseService
    {
        Task SendEventAsync(SseMessage message);
        ChannelReader<SseMessage> Subscribe();
        void Unsubscribe(ChannelReader<SseMessage> reader);
    }

    public class SseService : ISseService
    {
        private readonly List<Channel<SseMessage>> _channels = [];
        private readonly object _channelsLock = new();

        public ChannelReader<SseMessage> Subscribe()
        {
            var channel = Channel.CreateUnbounded<SseMessage>();

            lock (_channelsLock)
            {
                _channels.Add(channel);
            }

            return channel.Reader;
        }

        public void Unsubscribe(ChannelReader<SseMessage> reader)
        {
            lock (_channelsLock)
            {
                _channels.RemoveAll(channel => channel.Reader == reader);
            }
        }

        public async Task SendEventAsync(SseMessage message)
        {
            List<Channel<SseMessage>> channelsCopy;

            lock (_channelsLock)
            {
                channelsCopy = [.. _channels];
            }

            var tasks = channelsCopy.Select(async channel =>
            {
                try
                {
                    await channel.Writer.WriteAsync(message);
                }
                catch
                {
                    lock (_channelsLock)
                    {
                        _channels.Remove(channel);
                    }
                }
            });

            await Task.WhenAll(tasks);
        }
    }
}