using System.Net;
using System.Text;
using Anachronicle.Client;
using Anachronicle.Contracts.WorkItems;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Anachronicle.Tests.Unit.Client;

public class WorkItemClientTests
{
    private sealed class MockHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> responseFactory) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(responseFactory(request));
    }

    [Fact]
    public async Task GetActiveWorkItemsAsync_WhenApiReturns200_ReturnsSuccessWithWorkItems()
    {
        const string json = """
        [
            {
                "workItemId": "WRK-1",
                "title": "Investigate bug",
                "objective": "Root cause identified",
                "type": "Analysis",
                "status": "InProgress",
                "contextSummary": "Stacktrace in logs",
                "parentWorkItemId": null,
                "createdAtUtc": "2026-09-22T20:00:00Z",
                "updatedAtUtc": "2026-09-22T20:00:00Z",
                "todos": [
                    {
                        "id": 1,
                        "description": "Reproduce",
                        "isCompleted": true,
                        "createdAtUtc": "2026-09-22T20:00:00Z",
                        "completedAtUtc": "2026-09-22T20:05:00Z"
                    }
                ]
            }
        ]
        """;

        var handler = new MockHttpMessageHandler(req =>
        {
            req.RequestUri!.PathAndQuery.Should().Be("/api/work-items");
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
        });

        using var httpClient = new HttpClient(handler) { BaseAddress = new Uri("http://localhost:5000/") };
        var client = new WorkItemClient(httpClient, NullLogger<WorkItemClient>.Instance);

        var result = await client.GetActiveWorkItemsAsync();

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(1);
        result.Value![0].WorkItemId.Should().Be("WRK-1");
        result.Value[0].Type.Should().Be(WorkItemType.Analysis);
        result.Value[0].Status.Should().Be(WorkItemStatus.InProgress);
    }

    [Fact]
    public async Task GetActiveWorkItemsAsync_WhenIncludeCompletedTrue_AppendsQueryParam()
    {
        var handler = new MockHttpMessageHandler(req =>
        {
            req.RequestUri!.PathAndQuery.Should().Be("/api/work-items?includeCompleted=true");
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("[]", Encoding.UTF8, "application/json")
            };
        });

        using var httpClient = new HttpClient(handler) { BaseAddress = new Uri("http://localhost:5000/") };
        var client = new WorkItemClient(httpClient, NullLogger<WorkItemClient>.Instance);

        var result = await client.GetActiveWorkItemsAsync(includeCompleted: true);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task GetWorkItemByIdAsync_WhenNotFound_ReturnsFailureWithIsNotFoundTrue()
    {
        var handler = new MockHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.NotFound));

        using var httpClient = new HttpClient(handler) { BaseAddress = new Uri("http://localhost:5000/") };
        var client = new WorkItemClient(httpClient, NullLogger<WorkItemClient>.Instance);

        var result = await client.GetWorkItemByIdAsync("WRK-999");

        result.IsSuccess.Should().BeFalse();
        result.IsNotFound.Should().BeTrue();
        result.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetWorkItemByIdAsync_WhenBlank_ReturnsFailureWithoutHttpCall()
    {
        var called = false;
        var handler = new MockHttpMessageHandler(_ =>
        {
            called = true;
            return new HttpResponseMessage(HttpStatusCode.OK);
        });

        using var httpClient = new HttpClient(handler) { BaseAddress = new Uri("http://localhost:5000/") };
        var client = new WorkItemClient(httpClient, NullLogger<WorkItemClient>.Instance);

        var result = await client.GetWorkItemByIdAsync("  ");

        called.Should().BeFalse();
        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().BeNull();
    }

    [Fact]
    public async Task GetWorkItemNotesAsync_WithPagination_SendsQueryParamsAndParsesPayload()
    {
        const string json = """
        {
            "workItemId": "WRK-5",
            "totalCount": 10,
            "hasMore": true,
            "notes": [
                {
                    "id": 9,
                    "content": "Checked logs",
                    "author": "Agent",
                    "createdAtUtc": "2026-12-13T10:00:00Z"
                }
            ]
        }
        """;

        var handler = new MockHttpMessageHandler(req =>
        {
            req.RequestUri!.PathAndQuery.Should().Be("/api/work-items/WRK-5/notes?limit=1&offset=2");
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
        });

        using var httpClient = new HttpClient(handler) { BaseAddress = new Uri("http://localhost:5000/") };
        var client = new WorkItemClient(httpClient, NullLogger<WorkItemClient>.Instance);

        var result = await client.GetWorkItemNotesAsync("WRK-5", limit: 1, offset: 2);

        result.IsSuccess.Should().BeTrue();
        result.Value!.WorkItemId.Should().Be("WRK-5");
        result.Value.TotalCount.Should().Be(10);
        result.Value.HasMore.Should().BeTrue();
        result.Value.Notes.Should().ContainSingle(n => n.Id == 9 && n.Author == "Agent");
    }

    [Fact]
    public async Task GetActiveWorkItemsAsync_WhenApiReturns500_ReturnsFailure()
    {
        var handler = new MockHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.InternalServerError));

        using var httpClient = new HttpClient(handler) { BaseAddress = new Uri("http://localhost:5000/") };
        var client = new WorkItemClient(httpClient, NullLogger<WorkItemClient>.Instance);

        var result = await client.GetActiveWorkItemsAsync();

        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(HttpStatusCode.InternalServerError);
        result.ErrorMessage.Should().Contain("500");
    }

    [Fact]
    public async Task GetWorkItemByIdAsync_WithHashId_EncodesUrlAndReturnsDetail()
    {
        const string json = """
        {
            "workItemId": "WRK-1",
            "title": "Detail",
            "objective": "Obj",
            "type": "Development",
            "status": "Open",
            "contextSummary": null,
            "parentWorkItem": null,
            "createdAtUtc": "2026-12-13T10:00:00Z",
            "updatedAtUtc": "2026-12-13T10:00:00Z",
            "completedAtUtc": null,
            "todos": [],
            "subWorkItems": [],
            "notesCount": 0
        }
        """;

        var handler = new MockHttpMessageHandler(req =>
        {
            req.RequestUri!.AbsolutePath.Should().Be("/api/work-items/%231");
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
        });

        using var httpClient = new HttpClient(handler) { BaseAddress = new Uri("http://localhost:5000/") };
        var client = new WorkItemClient(httpClient, NullLogger<WorkItemClient>.Instance);

        var result = await client.GetWorkItemByIdAsync(" #1 ");

        result.IsSuccess.Should().BeTrue();
        result.Value!.WorkItemId.Should().Be("WRK-1");
        result.Value.Status.Should().Be(WorkItemStatus.Open);
    }

    [Fact]
    public async Task GetActiveWorkItemsAsync_WhenCallerCancels_PropagatesOperationCanceledException()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        var handler = new MockHttpMessageHandler(_ => throw new OperationCanceledException(cts.Token));

        using var httpClient = new HttpClient(handler) { BaseAddress = new Uri("http://localhost:5000/") };
        var client = new WorkItemClient(httpClient, NullLogger<WorkItemClient>.Instance);

        var act = () => client.GetActiveWorkItemsAsync(cancellationToken: cts.Token);

        await act.Should().ThrowAsync<OperationCanceledException>();
    }
}
