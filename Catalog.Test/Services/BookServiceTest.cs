using System.Collections.Generic;
using System.Threading.Tasks;
using Catalog.Repositories.MongoDb;
using Catalog.Domain.Models;
using Moq;
using System.Reactive.Linq;
using System.Reactive.Threading.Tasks;
using Xunit;

namespace Catalog.Services.Test;

public sealed class BookServiceTest
{
    private readonly Mock<IMongoDbRepository<Book, string>> repositoryMock = new Mock<IMongoDbRepository<Book, string>>();

    [Fact]
    public async Task Create()
    {
        // Arrange
        Book book = new()
        {
            Author = "Ralph Johnson",
            Name = "Design Patterns",
            Category = "Computers",
            Price = 54.90
        };
        repositoryMock
            .Setup(o => o.CreateAsync(book))
            .Returns(Observable.Return(new Book
            {
                Id = "613260743633c438d5250513",
                Author = book.Author,
                Name = book.Name,
                Category = book.Category,
                Price = book.Price
            }));
        var service = new BookService(repositoryMock.Object);

        // Act
        var item = await service.CreateAsync(book).ToTask();

        // Assert
        Assert.True(item.Name == book.Name);
    }

    [Fact]
    public async Task GetAll()
    {
        // Arrange
        repositoryMock
            .Setup(o => o.ReadAllAsync())
            .Returns(Observable.Return(new List<Book> {
                new Book {
                    Id = "613260743633c438d5250513",
                    Author = "Ralph Johnson",
                    Name = "Design Patterns",
                    Category = "Computers",
                    Price = 54.90
                },
                new Book {
                    Id = "613260743633c438d5250514",
                    Author = "Robert C. Martin",
                    Name = "Clean Code",
                    Category = "Computers",
                    Price = 43.15
                }
            }));
        var service = new BookService(repositoryMock.Object);

        // Act
        var items = await service.GetAllAsync().ToTask();

        // Assert
        Assert.True(items.Count > 0);
    }

    [Theory]
    [InlineData("Name", "Design Patterns")]
    [InlineData("Category", "Computers")]
    public async Task GetByCriteria(string criteria, string search)
    {
        // Arrange
        repositoryMock
            .Setup(o => o.ReadByCriteriaAsync(criteria, search))
            .Returns(Observable.Return(new List<Book> {
                new Book {
                    Id = "613260743633c438d5250513",
                    Author = "Ralph Johnson",
                    Name = "Design Patterns",
                    Category = "Computers",
                    Price = 54.90
                },
                new Book {
                    Id = "613260743633c438d5250514",
                    Author = "Robert C. Martin",
                    Name = "Clean Code",
                    Category = "Computers",
                    Price = 43.15
                }
            }));
        var service = new BookService(repositoryMock.Object);

        // Act
        var items = await service.GetByCriteriaAsync(criteria, search).ToTask();

        // Assert
        Assert.True(items.Count > 0);
    }

    [Theory]
    [InlineData("Category", "Games")]
    [InlineData("Style", "Computers")]
    public async Task GetByCriteriaNotFound(string criteria, string search)
    {
        // Arrange
        repositoryMock
            .Setup(o => o.ReadByCriteriaAsync(criteria, search))
            .Returns(Observable.Return<List<Book>>(null!));
        var service = new BookService(repositoryMock.Object);

        // Act
        var items = await service.GetByCriteriaAsync(criteria, search).ToTask();

        // Assert
        Assert.Null(items);
    }

    [Theory]
    [InlineData("613260743633c438d5250513")]
    public async Task GetById(string id)
    {
        // Arrange
        repositoryMock
            .Setup(o => o.ReadByIdAsync(id))
            .Returns(Observable.Return(new Book
            {
                Id = id,
                Author = "Ralph Johnson",
                Name = "Design Patterns",
                Category = "Computers",
                Price = 54.90
            }));
        var service = new BookService(repositoryMock.Object);

        // Act
        var item = await service.GetByIdAsync(id).ToTask();

        // Assert
        Assert.NotNull(item);
    }

    [Theory]
    [InlineData("613260743633c438d5250513")]
    public async Task GetByIdNotFound(string id)
    {
        // Arrange
        repositoryMock
            .Setup(o => o.ReadByIdAsync(id))
            .Returns(Observable.Return<Book>(null!));
        var service = new BookService(repositoryMock.Object);

        // Act
        var item = await service.GetByIdAsync(id).ToTask();

        // Assert
        Assert.Null(item);
    }

    [Fact]
    public async Task Update()
    {
        // Arrange
        Book book = new Book
        {
            Id = "613260743633c438d5250513",
            Author = "Ralph Johnson",
            Name = "Design Patterns",
            Category = "Computers",
            Price = 54.90
        };
        repositoryMock.Setup(o => o.ReadByIdAsync(book.Id))
            .Returns(Observable.Return(book));
        repositoryMock.Setup(o => o.UpdateAsync(book))
            .Returns(Observable.Return(true));
        var service = new BookService(repositoryMock.Object);

        // Act
        var exception = await Record.ExceptionAsync(async () =>
            await service.UpdateAsync(book).ToTask());

        // Assert
        Assert.Null(exception);
    }

    [Theory]
    [InlineData("613260743633c438d5250513")]
    public async Task Delete(string id)
    {
        // Arrange
        repositoryMock.Setup(o => o.ReadByIdAsync(id))
            .Returns(Observable.Return(new Book
            {
                Id = id,
                Author = "Ralph Johnson",
                Name = "Design Patterns",
                Category = "Computers",
                Price = 54.90
            }));
        repositoryMock.Setup(o => o.DeleteAsync(id))
            .Returns(Observable.Return(true));
        var service = new BookService(repositoryMock.Object);

        // Act
        var exception = await Record.ExceptionAsync(async () =>
            await service.DeleteAsync(id).ToTask());

        // Assert
        Assert.Null(exception);
    }
}
