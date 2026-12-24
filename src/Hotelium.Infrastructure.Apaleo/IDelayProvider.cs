using System;
using System.Threading;
using System.Threading.Tasks;

namespace Hotelium.Infrastructure.Apaleo
{
    public interface IDelayProvider
    {
        Task DelayAsync(TimeSpan delay, CancellationToken cancellationToken);
    }

    public sealed class SystemDelayProvider : IDelayProvider
    {
        public static readonly SystemDelayProvider Instance = new SystemDelayProvider();

        public Task DelayAsync(TimeSpan delay, CancellationToken cancellationToken)
        {
            if (delay <= TimeSpan.Zero)
            {
                return Task.CompletedTask;
            }

            return Task.Delay(delay, cancellationToken);
        }
    }

    public sealed class DelegateDelayProvider : IDelayProvider
    {
        private readonly Func<TimeSpan, CancellationToken, Task> _delayFunc;

        public DelegateDelayProvider(Func<TimeSpan, CancellationToken, Task> delayFunc)
        {
            _delayFunc = delayFunc ?? throw new ArgumentNullException(nameof(delayFunc));
        }

        public Task DelayAsync(TimeSpan delay, CancellationToken cancellationToken)
            => _delayFunc(delay, cancellationToken);
    }
}
