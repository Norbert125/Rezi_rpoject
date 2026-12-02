using Rezi.Domain;

namespace Rezi.Tests;

public class StandingTests
{
    [Fact]
    public void Rank_is_one_more_than_the_candidates_ahead()
    {
        var s = Standing.Of(760, [900, 800, 760, 700, 500]);

        Assert.Equal((2, 3, 5), (s.Ahead, s.Rank, s.Total));
        Assert.Equal(40.0, s.BetterThan);   // 2 of 5 scored below 760
    }

    [Fact]
    public void Tie_shares_the_better_rank()
    {
        var s = Standing.Of(760, [800, 760, 760, 760]);

        Assert.Equal(2, s.Rank);
    }

    [Fact]
    public void BetterThan_is_rounded_to_one_decimal()
    {
        var s = Standing.Of(10, [20, 5, 5]);   // 2 of 3 below = 66.666…%

        Assert.Equal(66.7, s.BetterThan);
    }

    [Theory]
    [InlineData(3, Band.Green)]   // 3 of 4 below = 75%   → green
    [InlineData(2, Band.Amber)]   // 2 of 4 below = 50%   → amber
    [InlineData(1, Band.Gray)]    // 1 of 4 below = 25%   → gray
    public void Band_edges(int candidatesBelow, Band expected)
    {
        var group = Enumerable.Repeat(100, candidatesBelow).Concat(Enumerable.Repeat(900, 4 - candidatesBelow)).ToList();

        Assert.Equal(expected, Standing.Of(500, group).Band);
    }

    [Fact]
    public void Empty_group_gives_rank_one_of_zero()
    {
        var s = Standing.Of(500, []);

        Assert.Equal((1, 0, 0.0), (s.Rank, s.Total, s.BetterThan));
    }
}
