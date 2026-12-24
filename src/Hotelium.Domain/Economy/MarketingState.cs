using Hotelium.Domain.Common;

namespace Hotelium.Domain.Economy
{
    /// <summary>
    /// Enforces INV-11: single active marketing tier at a time in vertical slice.
    /// </summary>
    public sealed class MarketingState
    {
        public MarketingTier ActiveTier { get; private set; }

        public MarketingState(MarketingTier initialTier = MarketingTier.None)
        {
            ActiveTier = initialTier;
        }

        public DomainResult Activate(MarketingTier tier, bool isUnlocked)
        {
            if (tier == MarketingTier.None)
            {
                ActiveTier = MarketingTier.None;
                return DomainResult.Ok();
            }

            if (!isUnlocked)
            {
                return DomainResult.Fail("MARKETING_LOCKED", $"Marketing campaign '{tier}' is not unlocked yet.");
            }

            ActiveTier = tier;
            return DomainResult.Ok();
        }

        public void Deactivate()
        {
            ActiveTier = MarketingTier.None;
        }
    }
}
