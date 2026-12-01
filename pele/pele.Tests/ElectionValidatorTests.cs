using pele;
using Xunit;

namespace pele.Tests
{
    public class ElectionValidatorTests
    {
        [Fact]
        public void NoRankedFilesIsValid()
        {
            var errors = ElectionValidator.Validate(new[] { "waterfall.jpg", "meadow.jpg", "glacier.jpg" });

            Assert.Empty(errors);
        }

        [Fact]
        public void PartialTopDownRankingIsValid()
        {
            var errors = ElectionValidator.Validate(new[] { "4-waterfall.jpg", "3-meadow.jpg", "glacier.jpg", "canyon.jpg" });

            Assert.Empty(errors);
        }

        [Fact]
        public void CompleteRankingIsValid()
        {
            var errors = ElectionValidator.Validate(new[] { "3-waterfall.jpg", "2-meadow.jpg", "1-glacier.jpg" });

            Assert.Empty(errors);
        }

        [Fact]
        public void RankWithoutDashIsReported()
        {
            var errors = ElectionValidator.Validate(new[] { "3-meadow.jpg", "2waterfall.jpg", "glacier.jpg" });

            Assert.Equal(new[] { "Missing '-' between rank and subject in 2waterfall.jpg." }, errors);
        }

        [Fact]
        public void RepeatedRankIsReportedAsDuplicate()
        {
            var errors = ElectionValidator.Validate(new[] { "4-waterfall.jpg", "4-meadow.jpg", "glacier.jpg", "canyon.jpg" });

            Assert.Equal(new[] { "Duplicate rank 4." }, errors);
        }

        [Fact]
        public void RankBelowExpectedRangeIsUnexpected()
        {
            // Two of four files are ranked, so 4 and 3 are expected. 2 is one below that range.
            var errors = ElectionValidator.Validate(new[] { "4-waterfall.jpg", "2-meadow.jpg", "glacier.jpg", "canyon.jpg" });

            Assert.Equal(new[] { "Unexpected rank 2." }, errors);
        }

        [Fact]
        public void RankAboveFileCountIsUnexpected()
        {
            var errors = ElectionValidator.Validate(new[] { "5-waterfall.jpg", "glacier.jpg", "canyon.jpg" });

            Assert.Equal(new[] { "Unexpected rank 5." }, errors);
        }

        [Fact]
        public void RankTooLargeToParseIsUnexpected()
        {
            var errors = ElectionValidator.Validate(new[] { "99999999999-waterfall.jpg", "glacier.jpg" });

            Assert.Equal(new[] { "Unexpected rank 99999999999." }, errors);
        }

        [Fact]
        public void EachProblemIsReportedOnce()
        {
            var errors = ElectionValidator.Validate(new[] { "4-waterfall.jpg", "4-meadow.jpg", "1-glacier.jpg", "canyon.jpg" });

            Assert.Equal(new[] { "Duplicate rank 4.", "Unexpected rank 1." }, errors);
        }

        [Fact]
        public void IsRankedRequiresLeadingDigits()
        {
            Assert.True(ElectionValidator.IsRanked("12-waterfall.jpg"));
            Assert.True(ElectionValidator.IsRanked("12waterfall.jpg"));
            Assert.False(ElectionValidator.IsRanked("waterfall-12.jpg"));
        }
    }
}
