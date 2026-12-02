using Catalog.Domain.Models;
using Refit;

namespace Catalog.Clients;

public interface IBooksApi
{
    [Get("/api/books")]
    IObservable<List<Book>> GetAll();

    [Get("/api/books/{id}")]
    IObservable<Book> GetById(string id);

    [Get("/api/books/{criteria}/{search}")]
    IObservable<List<Book>> Search(string criteria, string search);

    [Post("/api/books")]
    IObservable<Book> Create([Body] Book book);

    [Put("/api/books")]
    IObservable<HttpResponseMessage> Update([Body] Book book);

    [Delete("/api/books/{id}")]
    IObservable<HttpResponseMessage> Delete(string id);
}
