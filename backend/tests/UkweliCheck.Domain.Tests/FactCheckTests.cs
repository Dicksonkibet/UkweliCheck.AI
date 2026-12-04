using UkweliCheck.Domain.Entities;
using UkweliCheck.Domain.Enums;
using Xunit;

namespace UkweliCheck.Domain.Tests;

public class FactCheckTests
{
    [Fact]
    public void Publish_requires_approval()
    {
        var fc = new FactCheck { Title = "t", VerdictId = Guid.NewGuid(), Status = FactCheckStatus.Draft };
        Assert.Throws<InvalidOperationException>(() => fc.Publish(DateTime.UtcNow));
    }

    [Fact]
    public void Publish_requires_verdict()
    {
        var fc = new FactCheck { Title = "t", Status = FactCheckStatus.Approved };
        Assert.Throws<InvalidOperationException>(() => fc.Publish(DateTime.UtcNow));
    }

    [Fact]
    public void Approved_with_verdict_publishes()
    {
        var fc = new FactCheck { Title = "t", VerdictId = Guid.NewGuid(), Status = FactCheckStatus.Approved };
        fc.Publish(DateTime.UtcNow);
        Assert.Equal(FactCheckStatus.Published, fc.Status);
        Assert.NotNull(fc.PublishedAt);
    }
}
