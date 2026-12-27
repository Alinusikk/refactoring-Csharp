using CourierManagementSystem.Api.Exceptions;
using CourierManagementSystem.Api.Models.DTOs.Requests;
using CourierManagementSystem.Api.Models.Entities;
using CourierManagementSystem.Api.Repositories;
using CourierManagementSystem.Api.Services;
using Moq;
using Xunit;

namespace CourierManagementSystem.Tests.Services;

[Trait("Category", "Refactoring")]

public class ProductLookupTests
{
    private readonly Mock<IProductRepository> _repository = new(MockBehavior.Strict);
    private readonly ProductService _service;

    public ProductLookupTests()
    {
        _service = new ProductService(_repository.Object);
    }

    private static ProductRequest NewRequest() => new()
    {
        Name = "Холодильник", Weight = 80m,
        Length = 60m, Width = 60m, Height = 180m
    };

    // Проверяем, что после неудачного поиска не было других обращений к базе.
    private void VerifyOnlyLookup(long id)
    {
        _repository.Verify(r => r.GetByIdAsync(id), Times.Once);
        _repository.Verify(r => r.SaveChangesAsync(), Times.Never);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Update_MissingProduct_ReportsIdAndDoesNotSave()
    {
        const long id = 42;
        _repository.Setup(r => r.GetByIdAsync(id)).ReturnsAsync((Product?)null);

        var error = await Assert.ThrowsAsync<NotFoundException>(
            () => _service.UpdateProductAsync(id, NewRequest()));

        Assert.Equal("Product with ID 42 not found", error.Message);
        VerifyOnlyLookup(id);
    }

    [Fact]
    public async Task Delete_MissingProduct_ReportsIdAndDoesNotSave()
    {
        const long id = 0;
        _repository.Setup(r => r.GetByIdAsync(id)).ReturnsAsync((Product?)null);

        var error = await Assert.ThrowsAsync<NotFoundException>(
            () => _service.DeleteProductAsync(id));

        Assert.Equal("Product with ID 0 not found", error.Message);
        VerifyOnlyLookup(id);
    }

    [Fact]
    public async Task Update_ExistingProduct_UpdatesFoundObjectAndReturnsVolume()
    {
        var product = new Product { Id = 17, Name = "Старый товар" };
        _repository.Setup(r => r.GetByIdAsync(17)).ReturnsAsync(product);
        _repository.Setup(r => r.UpdateAsync(product)).ReturnsAsync(product);
        _repository.Setup(r => r.SaveChangesAsync()).ReturnsAsync(1);

        var result = await _service.UpdateProductAsync(17, NewRequest());

        Assert.Equal(17L, result.Id);
        Assert.Equal("Холодильник", result.Name);
        Assert.Equal(80m, result.Weight);
        Assert.Equal(60m, result.Length);
        Assert.Equal(60m, result.Width);
        Assert.Equal(180m, result.Height);
        Assert.Equal(0.648m, result.Volume);
        _repository.Verify(r => r.GetByIdAsync(17), Times.Once);
        _repository.Verify(r => r.UpdateAsync(product), Times.Once);
        _repository.Verify(r => r.SaveChangesAsync(), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Delete_MaxLongId_DeletesOnlyTheFoundProduct()
    {
        const long id = long.MaxValue;
        var product = new Product { Id = id };
        _repository.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(product);
        _repository.Setup(r => r.DeleteAsync(product)).Returns(Task.CompletedTask);
        _repository.Setup(r => r.SaveChangesAsync()).ReturnsAsync(1);

        await _service.DeleteProductAsync(id);

        _repository.Verify(r => r.GetByIdAsync(id), Times.Once);
        _repository.Verify(r => r.DeleteAsync(product), Times.Once);
        _repository.Verify(r => r.SaveChangesAsync(), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Update_LookupFails_PropagatesErrorWithoutSaving()
    {
        var failure = new TimeoutException();
        _repository.Setup(r => r.GetByIdAsync(7)).ThrowsAsync(failure);

        var error = await Assert.ThrowsAsync<TimeoutException>(
            () => _service.UpdateProductAsync(7, NewRequest()));

        Assert.Same(failure, error);
        VerifyOnlyLookup(7);
    }

    [Fact]
    public async Task Delete_LookupFails_PropagatesErrorWithoutSaving()
    {
        var failure = new TimeoutException();
        _repository.Setup(r => r.GetByIdAsync(8)).ThrowsAsync(failure);

        var error = await Assert.ThrowsAsync<TimeoutException>(
            () => _service.DeleteProductAsync(8));

        Assert.Same(failure, error);
        VerifyOnlyLookup(8);
    }

    [Fact]
    public async Task Update_WriteFails_DoesNotSaveOrRepeatLookup()
    {
        var product = new Product { Id = 9 };
        var failure = new InvalidOperationException();
        _repository.Setup(r => r.GetByIdAsync(9)).ReturnsAsync(product);
        _repository.Setup(r => r.UpdateAsync(product)).ThrowsAsync(failure);

        var error = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.UpdateProductAsync(9, NewRequest()));

        Assert.Same(failure, error);
        _repository.Verify(r => r.UpdateAsync(product), Times.Once);
        _repository.Verify(r => r.GetByIdAsync(9), Times.Once);
        _repository.Verify(r => r.SaveChangesAsync(), Times.Never);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Delete_WriteFails_DoesNotSaveOrRepeatLookup()
    {
        var product = new Product { Id = 10 };
        var failure = new InvalidOperationException();
        _repository.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(product);
        _repository.Setup(r => r.DeleteAsync(product)).ThrowsAsync(failure);

        var error = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.DeleteProductAsync(10));

        Assert.Same(failure, error);
        _repository.Verify(r => r.DeleteAsync(product), Times.Once);
        _repository.Verify(r => r.GetByIdAsync(10), Times.Once);
        _repository.Verify(r => r.SaveChangesAsync(), Times.Never);
        _repository.VerifyNoOtherCalls();
    }
}
