using System.Net;
using static HealthAuthorizations.IntegrationTests.TestApi;

namespace HealthAuthorizations.IntegrationTests;

[TestFixture]
public sealed class ApiDocumentationTests
{
    private HttpClient _client = null!;

    [OneTimeSetUp]
    public void OneTimeSetUp() => _client = Factory.CreateClient();

    [OneTimeTearDown]
    public void OneTimeTearDown() => _client.Dispose();

    [TestCase("/openapi/v1.json")]
    [TestCase("/swagger/index.html")]
    [TestCase("/scalar/")]
    public async Task Should_ReturnOk_When_RequestingDocumentationWithoutToken(string path)
    {
        // Act
        var response = await _client.GetAsync(path);

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
    }
}
