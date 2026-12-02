using System;
using ExplorersOfTomorrow.Application.Ports;

namespace ExplorersOfTomorrow.Application.Services
{
    /// <summary>
    /// Default <see cref="IRandomProvider"/> backed by a single <see cref="Random"/> instance.
    /// </summary>
    public sealed class SystemRandomProvider : IRandomProvider
    {
        private readonly Random _random;

        public SystemRandomProvider(int? seed = null)
        {
            _random = seed.HasValue ? new Random(seed.Value) : new Random();
        }

        public int NextInt(int minInclusive, int maxExclusive)
        {
            if (maxExclusive <= minInclusive)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(maxExclusive),
                    maxExclusive,
                    $"maxExclusive ({maxExclusive}) must be greater than minInclusive ({minInclusive}).");
            }

            return _random.Next(minInclusive, maxExclusive);
        }
    }
}

