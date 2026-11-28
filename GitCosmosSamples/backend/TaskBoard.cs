using System;
using System.Collections.Generic;
using System.Linq;

namespace GitCosmosSamples.Tasks;

public sealed record BoardTask(int Id, string Title, bool Completed, int Priority);

public sealed class TaskBoard
{
    private readonly List<BoardTask> tasks = new();
    private int nextId = 1;

    public BoardTask Add(string title, int priority = 2)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("A task needs a title.", nameof(title));

        var task = new BoardTask(nextId++, title.Trim(), false, priority);
        tasks.Add(task);

        return task;
    }

    public bool Complete(int id)
    {
        var index = tasks.FindIndex(task => task.Id == id);
        if (index < 0)
            return false;

        tasks[index] = tasks[index] with { Completed = true };
        return true;
    }

    public IReadOnlyList<BoardTask> Search(string query)
    {
        return tasks
            .Where(task => task.Title.Contains(query, StringComparison.OrdinalIgnoreCase))
            .OrderBy(task => task.Priority)
            .ThenBy(task => task.Title)
            .ToArray();
    }

    public int CountPending()
    {
        return tasks.Count(task => !task.Completed);
    }

    public string Summarize()
    {
        var completed = tasks.Count(task => task.Completed);
        return $"{completed} completed, {CountPending()} pending";
    }
}
