using System;
using System.Collections.Generic;

namespace Hotelium.Domain.Market
{
    public sealed class ReputationState
    {
        private readonly List<GuestReview> _reviews = new List<GuestReview>();

        public float Score { get; private set; }
        /// <summary>GDD §7 formula: 1.0..5.0 stars (50 rep = 3.0★).</summary>
        public float StarRating => 1.0f + (4.0f * Score / 100.0f);
        public IReadOnlyList<GuestReview> Reviews => _reviews;

        public ReputationState(float initialScore = 50f)
        {
            Score = Clamp0100(initialScore);
        }

        public static ReputationState Rehydrate(float score, IEnumerable<GuestReview> reviews)
        {
            if (reviews is null) throw new ArgumentNullException(nameof(reviews));
            var state = new ReputationState(score);
            state._reviews.AddRange(reviews);
            return state;
        }

        public float ApplyStayScore(float stayScore, float newWeight = 0.08f)
        {
            float clampedScore = Clamp0100(stayScore);
            float w = newWeight < 0f ? 0f : (newWeight > 1f ? 1f : newWeight);
            Score = Clamp0100(((1.0f - w) * Score) + (w * clampedScore));
            return Score;
        }

        public float ApplyDirectDelta(float delta)
        {
            Score = Clamp0100(Score + delta);
            return Score;
        }

        public void AddReview(GuestReview review)
        {
            if (review is null) throw new ArgumentNullException(nameof(review));
            _reviews.Add(review);
        }

        private static float Clamp0100(float value)
        {
            if (value < 0f) return 0f;
            if (value > 100f) return 100f;
            return value;
        }
    }
}
