using System.Net;
using System.Text;
using System.Text.Json;
using Anachronicle.Dashboard.Models;
using Anachronicle.Dashboard.Services;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Anachronicle.Tests.Unit.Dashboard;

/// <summary>
/// Unit tests verifying the client-side HTTP retrieval and error handling of <see cref="TaskService"/>.
/// </summary>
public class TaskServiceTests
{
    private sealed class MockHttpMessageHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage> _responseFactory;

        public MockHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> responseFactory)
        {
            _responseFactory = responseFactory;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            return Task.FromResult(_responseFactory(request));
        }
    }

    [Fact]
    public async Task GetActiveTasksAsync_WhenApiReturns200_ReturnsSuccessWithMappedTasks()
    {
        // Arrange
        const string json = """
        [
            {
                "taskId": "TSK-1",
                "title": "Investigate bug",
                "objective": "Root cause identified",
                "type": "Analysis",
                "status": "InProgress",
                "contextSummary": "Stacktrace in logs",
                "parentTaskId": null,
                "createdAtUtc": "2026-09-22T20:00:00Z",
                "updatedAtUtc": "2026-09-22T20:00:00Z",
                "todos": [
                    {
                        "id": 1,
                        "orderIndex": 0,
                        "description": "Reproduce",
                        "isCompleted": true,
                        "createdAtUtc": "2026-09-22T20:00:00Z",
                        "completedAtUtc": "2026-09-22T20:05:00Z"
                    },
                    {
                        "id": 2,
                        "orderIndex": 1,
                        "description": "Fix bug",
                        "isCompleted": false,
                        "createdAtUtc": "2026-09-22T20:00:00Z",
                        "completedAtUtc": null
                    }
                ]
            }
        ]
        """;

        var handler = new MockHttpMessageHandler(req =>
        {
            req.RequestUri!.PathAndQuery.Should().Contain("api/tasks");
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
        });

        using var client = new HttpClient(handler) { BaseAddress = new Uri("http://localhost:5000/") };
        var service = new TaskService(client, NullLogger<TaskService>.Instance);

        // Act
        var result = await service.GetActiveTasksAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Tasks.Should().HaveCount(1);

        var task = result.Tasks[0];
        task.TaskId.Should().Be("TSK-1");
        task.Title.Should().Be("Investigate bug");
        task.Status.Should().Be("InProgress");
        task.Type.Should().Be("Analysis");
        task.CompletedTodosCount.Should().Be(1);
        task.TotalTodosCount.Should().Be(2);
        task.ProgressPercentage.Should().Be(50);
    }

    [Fact]
    public async Task GetActiveTasksAsync_WhenApiReturns500_ReturnsFailureWithoutThrowing()
    {
        // Arrange
        var handler = new MockHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.InternalServerError));
        using var client = new HttpClient(handler) { BaseAddress = new Uri("http://localhost:5000/") };
        var service = new TaskService(client, NullLogger<TaskService>.Instance);

        // Act
        var result = await service.GetActiveTasksAsync();

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Tasks.Should().BeEmpty();
        result.ErrorMessage.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task GetActiveTasksAsync_WhenNetworkThrows_ReturnsFailureSafely()
    {
        // Arrange
        var handler = new MockHttpMessageHandler(_ => throw new HttpRequestException("Connection refused"));
        using var client = new HttpClient(handler) { BaseAddress = new Uri("http://localhost:5000/") };
        var service = new TaskService(client, NullLogger<TaskService>.Instance);

        // Act
        var result = await service.GetActiveTasksAsync();

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Tasks.Should().BeEmpty();
        result.ErrorMessage.Should().Contain("Connection refused");
    }

    [Fact]
    public void TaskViewModel_ComputedProperties_CalculatesCorrectPercentages()
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;
        var taskEmptyTodos = new TaskViewModel("TSK-1", "T", "O", "Dev", "Open", null, null, now, now, []);
        taskEmptyTodos.TotalTodosCount.Should().Be(0);
        taskEmptyTodos.CompletedTodosCount.Should().Be(0);
        taskEmptyTodos.ProgressPercentage.Should().Be(0);

        var taskTwoTodos = new TaskViewModel("TSK-2", "T", "O", "Dev", "Open", null, null, now, now,
        [
            new TodoItemViewModel(1, 0, "A", true, now, now),
            new TodoItemViewModel(2, 1, "B", true, now, now),
            new TodoItemViewModel(3, 2, "C", false, now, null)
        ]);

        // Assert
        taskTwoTodos.TotalTodosCount.Should().Be(3);
        taskTwoTodos.CompletedTodosCount.Should().Be(2);
        taskTwoTodos.ProgressPercentage.Should().Be(67);
    }

    [Fact]
    public async Task GetTaskByIdAsync_WhenApiReturns200_ReturnsTaskDetail()
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;
        var payload = new TaskDetailViewModel(
            TaskId: "TSK-1",
            Title: "Detail Task",
            Objective: "DoD",
            Type: "Development",
            Status: "InProgress",
            ContextSummary: "## Notes",
            ParentTask: new TaskReferenceViewModel("TSK-0", "Parent", "Open"),
            CreatedAtUtc: now,
            UpdatedAtUtc: now,
            CompletedAtUtc: null,
            Todos: [],
            SubTasks: []);

        var json = JsonSerializer.Serialize(payload);
        var handler = new MockHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json")
        });

        using var client = new HttpClient(handler) { BaseAddress = new Uri("http://localhost:5000/") };
        var service = new TaskService(client, NullLogger<TaskService>.Instance);

        // Act
        var result = await service.GetTaskByIdAsync("TSK-1");

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.IsNotFound.Should().BeFalse();
        result.Task.Should().NotBeNull();
        result.Task!.TaskId.Should().Be("TSK-1");
        result.Task.ParentTask!.TaskId.Should().Be("TSK-0");
    }

    [Fact]
    public async Task GetTaskByIdAsync_WhenApiReturns404_ReturnsNotFoundResult()
    {
        // Arrange
        var handler = new MockHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.NotFound));
        using var client = new HttpClient(handler) { BaseAddress = new Uri("http://localhost:5000/") };
        var service = new TaskService(client, NullLogger<TaskService>.Instance);

        // Act
        var result = await service.GetTaskByIdAsync("TSK-999");

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.IsNotFound.Should().BeTrue();
        result.Task.Should().BeNull();
    }

    [Fact]
    public async Task GetTaskByIdAsync_WhenNetworkThrows_ReturnsFailureSafely()
    {
        // Arrange
        var handler = new MockHttpMessageHandler(_ => throw new HttpRequestException("Timeout"));
        using var client = new HttpClient(handler) { BaseAddress = new Uri("http://localhost:5000/") };
        var service = new TaskService(client, NullLogger<TaskService>.Instance);

        // Act
        var result = await service.GetTaskByIdAsync("TSK-1");

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.IsNotFound.Should().BeFalse();
        result.ErrorMessage.Should().Contain("Timeout");
    }

    [Fact]
    public async Task GetActiveTasksAsync_WhenIncludeCompletedIsTrue_RequestsIncludeCompletedQueryParam()
    {
        // Arrange
        Uri? capturedUri = null;
        var handler = new MockHttpMessageHandler(req =>
        {
            capturedUri = req.RequestUri;
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("[]", Encoding.UTF8, "application/json")
            };
        });

        using var client = new HttpClient(handler) { BaseAddress = new Uri("http://localhost:5000/") };
        var service = new TaskService(client, NullLogger<TaskService>.Instance);

        // Act
        var result = await service.GetActiveTasksAsync(includeCompleted: true);

        // Assert
        result.IsSuccess.Should().BeTrue();
        capturedUri.Should().NotBeNull();
        capturedUri!.PathAndQuery.Should().Be("/api/tasks?includeCompleted=true");
    }

    [Fact]
    public async Task GetTaskNotesAsync_WhenApiReturns200_ReturnsPaginatedNotes()
    {
        // Arrange
        Uri? capturedUri = null;
        const string json = """
        {
            "taskId": "TSK-1",
            "totalCount": 3,
            "hasMore": true,
            "notes": [
                {
                    "id": 11,
                    "content": "Note 1",
                    "author": "Agent",
                    "createdAtUtc": "2026-12-12T10:00:00Z"
                },
                {
                    "id": 12,
                    "content": "Note 2",
                    "author": "Xavier",
                    "createdAtUtc": "2026-12-12T11:00:00Z"
                }
            ]
        }
        """;

        var handler = new MockHttpMessageHandler(req =>
        {
            capturedUri = req.RequestUri;
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
        });

        using var client = new HttpClient(handler) { BaseAddress = new Uri("http://localhost:5000/") };
        var service = new TaskService(client, NullLogger<TaskService>.Instance);

        // Act
        var result = await service.GetTaskNotesAsync("TSK-1", limit: 2, offset: 0);

        // Assert
        capturedUri.Should().NotBeNull();
        capturedUri!.PathAndQuery.Should().Be("/api/tasks/TSK-1/notes?limit=2&offset=0");
        result.IsSuccess.Should().BeTrue();
        result.TotalCount.Should().Be(3);
        result.HasMore.Should().BeTrue();
        result.Notes.Should().HaveCount(2);
        result.Notes[0].Id.Should().Be(11);
        result.Notes[1].Author.Should().Be("Xavier");
    }

    [Fact]
    public async Task GetTaskNotesAsync_WhenApiReturns404_ReturnsNotFoundResult()
    {
        // Arrange
        var handler = new MockHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.NotFound));
        using var client = new HttpClient(handler) { BaseAddress = new Uri("http://localhost:5000/") };
        var service = new TaskService(client, NullLogger<TaskService>.Instance);

        // Act
        var result = await service.GetTaskNotesAsync("TSK-999");

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.IsNotFound.Should().BeTrue();
        result.Notes.Should().BeEmpty();
    }

    [Fact]
    public async Task GetTaskNotesAsync_WhenNetworkThrows_ReturnsFailureSafely()
    {
        // Arrange
        var handler = new MockHttpMessageHandler(_ => throw new HttpRequestException("Network error"));
        using var client = new HttpClient(handler) { BaseAddress = new Uri("http://localhost:5000/") };
        var service = new TaskService(client, NullLogger<TaskService>.Instance);

        // Act
        var result = await service.GetTaskNotesAsync("TSK-1");

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.IsNotFound.Should().BeFalse();
        result.ErrorMessage.Should().Contain("Network error");
    }

    [Fact]
    public async Task GetTaskNotesAsync_WhenTaskIdIsWhitespace_ReturnsValidationFailureWithoutHttpCall()
    {
        // Arrange
        var called = false;
        var handler = new MockHttpMessageHandler(_ =>
        {
            called = true;
            return new HttpResponseMessage(HttpStatusCode.OK);
        });
        using var client = new HttpClient(handler) { BaseAddress = new Uri("http://localhost:5000/") };
        var service = new TaskService(client, NullLogger<TaskService>.Instance);

        // Act
        var result = await service.GetTaskNotesAsync("   ");

        // Assert
        called.Should().BeFalse();
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Contain("required");
    }

    [Fact]
    public async Task GetTaskNotesAsync_WhenParamsOmittedAndTaskIdHasHash_EncodesUrlWithoutQueryString()
    {
        // Arrange
        Uri? capturedUri = null;
        var handler = new MockHttpMessageHandler(req =>
        {
            capturedUri = req.RequestUri;
            return new HttpResponseMessage(HttpStatusCode.InternalServerError);
        });
        using var client = new HttpClient(handler) { BaseAddress = new Uri("http://localhost:5000/") };
        var service = new TaskService(client, NullLogger<TaskService>.Instance);

        // Act
        var result = await service.GetTaskNotesAsync("#1");

        // Assert
        capturedUri.Should().NotBeNull();
        capturedUri!.AbsolutePath.Should().Be("/api/tasks/%231/notes");
        capturedUri.Query.Should().BeEmpty();
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Contain("500");
    }

    [Fact]
    public async Task GetTaskNotesAsync_WhenCancelled_PropagatesOperationCanceledException()
    {
        // Arrange
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        var handler = new MockHttpMessageHandler(_ => throw new TaskCanceledException("Cancelled", null, cts.Token));
        using var client = new HttpClient(handler) { BaseAddress = new Uri("http://localhost:5000/") };
        var service = new TaskService(client, NullLogger<TaskService>.Instance);

        // Act
        var act = () => service.GetTaskNotesAsync("TSK-1", cancellationToken: cts.Token);

        // Assert
        await act.Should().ThrowAsync<OperationCanceledException>();
    }
}
