using System.Net;
using System.Net.Http.Json;
using LibraryHub.Api.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace LibraryHub.Tests;

public class ApiIntegrationTests : IClassFixture<ApiIntegrationTests.TestAppFactory>
{
    private readonly HttpClient _client;

    public ApiIntegrationTests(TestAppFactory factory) => _client = factory.CreateClient();

    public class TestAppFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseSetting("Database:Provider", "InMemory");
            builder.UseSetting("Database:Name", "api-tests-" + Guid.NewGuid());
        }
    }

    [Fact]
    public async Task Health_ReturnsHealthy()
    {
        var response = await _client.GetAsync("/health");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Books_SeededDataReturned()
    {
        var books = await _client.GetFromJsonAsync<List<Book>>("/api/books");
        Assert.NotNull(books);
        Assert.True(books.Count >= 4);
    }

    [Fact]
    public async Task Books_SearchByAuthor()
    {
        var books = await _client.GetFromJsonAsync<List<Book>>("/api/books?search=шевченко");
        Assert.Single(books!);
    }

    [Fact]
    public async Task CreateBook_InvalidIsbn_Returns400()
    {
        var response = await _client.PostAsJsonAsync("/api/books", new { title = "X", author = "Y", isbn = "123", year = 2020, copies = 1 });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateBook_ThenGetById()
    {
        var response = await _client.PostAsJsonAsync("/api/books", new { title = "Pro Git", author = "S. Chacon", isbn = "978-1-4842-0077-3", year = 2014, copies = 2 });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var created = await response.Content.ReadFromJsonAsync<Book>();
        var fetched = await _client.GetFromJsonAsync<Book>($"/api/books/{created!.Id}");
        Assert.Equal("Pro Git", fetched!.Title);

        var duplicate = await _client.PostAsJsonAsync("/api/books", new { title = "Pro Git", author = "S. Chacon", isbn = "9781484200773", year = 2014, copies = 1 });
        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
    }

    [Fact]
    public async Task CreateBook_MissingCopies_Returns400()
    {
        var response = await _client.PostAsJsonAsync("/api/books", new { title = "X", author = "Y", isbn = "9780132350884", year = 2020 });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UnknownBook_Returns404()
    {
        var response = await _client.GetAsync("/api/books/100000");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task LoanFlow_IssueAndReturn()
    {
        var reader = await (await _client.PostAsJsonAsync("/api/readers", new { fullName = "Тест Тестович", email = "Test.Flow@Example.com" }))
            .Content.ReadFromJsonAsync<Reader>();
        Assert.Equal("test.flow@example.com", reader!.Email);

        var issue = await _client.PostAsJsonAsync("/api/loans", new { bookId = 1, readerId = reader.Id });
        Assert.Equal(HttpStatusCode.Created, issue.StatusCode);
        var loan = await issue.Content.ReadFromJsonAsync<Loan>();

        var ret = await _client.PostAsync($"/api/loans/{loan!.Id}/return", null);
        Assert.Equal(HttpStatusCode.OK, ret.StatusCode);

        var again = await _client.PostAsync($"/api/loans/{loan.Id}/return", null);
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
    }

    [Fact]
    public async Task BlockedReader_CannotBorrow()
    {
        var reader = await (await _client.PostAsJsonAsync("/api/readers", new { fullName = "Порушник", email = "bad@example.com" }))
            .Content.ReadFromJsonAsync<Reader>();
        var block = await _client.PostAsync($"/api/readers/{reader!.Id}/block", null);
        Assert.Equal(HttpStatusCode.NoContent, block.StatusCode);

        var issue = await _client.PostAsJsonAsync("/api/loans", new { bookId = 2, readerId = reader.Id });
        Assert.Equal(HttpStatusCode.Conflict, issue.StatusCode);
    }

    [Fact]
    public async Task Version_Endpoint()
    {
        var response = await _client.GetAsync("/api/version");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
