using CourierManagementSystem.Api.Models.ValueObjects;
using CourierManagementSystem.Api.Models.DTOs.Requests;
using CourierManagementSystem.Api.Services;
using Moq;
using Xunit;

namespace CourierManagementSystem.Tests.Services;

[Trait("Category", "Refactoring")]
public class RouteCalculationBoundaryTests
{
    private readonly Mock<IOpenStreetMapService> _map = new(MockBehavior.Strict);
    private RouteService Service => new(_map.Object);

    private static RouteCalculationRequest Route(params decimal[] latitudes) => new()
    {
        Points = latitudes.Select(x => new DeliveryPointRequest { Latitude = x, Longitude = x + 10 }).ToList()
    };

    [Fact]
    public async Task NullPoints_ReturnsZeroWithoutCallingMap()
    {
        var result = await Service.CalculateRouteAsync(new RouteCalculationRequest { Points = null! });
        Assert.Equal(0m, result.DistanceKm);
        Assert.Equal(0, result.DurationMinutes);
        Assert.Null(result.SuggestedTime);
        _map.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(2000, 13)]
    [InlineData(2001, 14)]
    [InlineData(960000, 1450)]
    public async Task DistanceBoundaries_UseCeilingAndLoadingTime(int meters, int expected)
    {
        decimal distance = meters / 1000m;
        _map.Setup(x => x.CalculateDistanceAsync(new GeoPoint(1, 11), new GeoPoint(1, 11))).ReturnsAsync(distance);
        var result = await Service.CalculateRouteAsync(Route(1, 1));
        Assert.Equal(Math.Round(distance, 2), result.DistanceKm);
        Assert.Equal(expected, result.DurationMinutes);
        Assert.NotNull(result.SuggestedTime);
        Assert.Equal(result.SuggestedTime!.Start.AddMinutes(expected), result.SuggestedTime.End);
        _map.Verify(x => x.CalculateDistanceAsync(new GeoPoint(1, 11), new GeoPoint(1, 11)), Times.Once);
        _map.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task ThreePoints_VisitsAdjacentPairsInOrder()
    {
        var sequence = new MockSequence();
        _map.InSequence(sequence).Setup(x => x.CalculateDistanceAsync(new GeoPoint(1, 11), new GeoPoint(2, 12))).ReturnsAsync(2m);
        _map.InSequence(sequence).Setup(x => x.CalculateDistanceAsync(new GeoPoint(2, 12), new GeoPoint(3, 13))).ReturnsAsync(4m);
        var result = await Service.CalculateRouteAsync(Route(1, 2, 3));
        Assert.Equal(6m, result.DistanceKm);
        Assert.Equal(24, result.DurationMinutes);
        _map.Verify(x => x.CalculateDistanceAsync(new GeoPoint(1, 11), new GeoPoint(2, 12)), Times.Once);
        _map.Verify(x => x.CalculateDistanceAsync(new GeoPoint(2, 12), new GeoPoint(3, 13)), Times.Once);
        _map.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task FourPoints_SumsThreeDifferentDistances()
    {
        _map.Setup(x => x.CalculateDistanceAsync(new GeoPoint(1, 11), new GeoPoint(2, 12))).ReturnsAsync(1m);
        _map.Setup(x => x.CalculateDistanceAsync(new GeoPoint(2, 12), new GeoPoint(3, 13))).ReturnsAsync(2m);
        _map.Setup(x => x.CalculateDistanceAsync(new GeoPoint(3, 13), new GeoPoint(4, 14))).ReturnsAsync(3m);
        var result = await Service.CalculateRouteAsync(Route(1, 2, 3, 4));
        Assert.Equal(6m, result.DistanceKm);
        Assert.Equal(29, result.DurationMinutes);
        _map.Verify(x => x.CalculateDistanceAsync(It.IsAny<GeoPoint>(), It.IsAny<GeoPoint>()), Times.Exactly(3));
    }

    [Fact]
    public async Task SecondSegmentFails_StopsBeforeThirdSegment()
    {
        var error = new TimeoutException();
        _map.Setup(x => x.CalculateDistanceAsync(new GeoPoint(1, 11), new GeoPoint(2, 12))).ReturnsAsync(1m);
        _map.Setup(x => x.CalculateDistanceAsync(new GeoPoint(2, 12), new GeoPoint(3, 13))).ThrowsAsync(error);
        Assert.Same(error, await Assert.ThrowsAsync<TimeoutException>(() => Service.CalculateRouteAsync(Route(1, 2, 3, 4))));
        _map.Verify(x => x.CalculateDistanceAsync(new GeoPoint(1, 11), new GeoPoint(2, 12)), Times.Once);
        _map.Verify(x => x.CalculateDistanceAsync(new GeoPoint(2, 12), new GeoPoint(3, 13)), Times.Once);
        _map.VerifyNoOtherCalls();
    }
}
