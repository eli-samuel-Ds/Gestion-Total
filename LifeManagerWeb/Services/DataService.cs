using System.Text.Json;
using Microsoft.JSInterop;
using LifeManager.Models;

namespace LifeManager.Services;

public class DataService
{
    private readonly IJSRuntime _js;
    private const string TasksKey = "life_manager_tasks";
    private const string RecordsKey = "life_manager_records";
    private const string ListsKey = "life_manager_user_lists";

    public DataService(IJSRuntime js)
    {
        _js = js;
    }

    // --- Habits (Vida) ---
    public async Task<List<TaskItem>> GetTasksAsync()
    {
        var json = await _js.InvokeAsync<string>("localStorageHelper.getItem", TasksKey);
        return string.IsNullOrEmpty(json) ? new List<TaskItem>() : JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new();
    }

    public async Task SaveTasksAsync(List<TaskItem> tasks)
    {
        var json = JsonSerializer.Serialize(tasks);
        await _js.InvokeVoidAsync("localStorageHelper.setItem", TasksKey, json);
    }

    public async Task DeleteTaskAndCleanupRecordsAsync(Guid taskId)
    {
        var tasks = await GetTasksAsync();
        var taskToRemove = tasks.FirstOrDefault(t => t.Id == taskId);
        if (taskToRemove != null)
        {
            tasks.Remove(taskToRemove);
            await SaveTasksAsync(tasks);

            // Cleanup records: remove this taskId from all daily records
            var records = await GetRecordsAsync();
            bool changed = false;
            foreach (var record in records)
            {
                if (record.CompletedTaskIds.Contains(taskId))
                {
                    record.CompletedTaskIds.Remove(taskId);
                    changed = true;
                }
            }

            if (changed)
            {
                await SaveRecordsListAsync(records);
            }
        }
    }

    public async Task<List<DailyRecord>> GetRecordsAsync()
    {
        var json = await _js.InvokeAsync<string>("localStorageHelper.getItem", RecordsKey);
        return string.IsNullOrEmpty(json) ? new List<DailyRecord>() : JsonSerializer.Deserialize<List<DailyRecord>>(json) ?? new();
    }

    public async Task SaveRecordAsync(DailyRecord record)
    {
        var records = await GetRecordsAsync();
        var existing = records.FirstOrDefault(r => r.Date.Date == record.Date.Date);
        if (existing != null)
        {
            existing.CompletedTaskIds = record.CompletedTaskIds;
        }
        else
        {
            records.Add(record);
        }
        await SaveRecordsListAsync(records);
    }

    private async Task SaveRecordsListAsync(List<DailyRecord> records)
    {
        var json = JsonSerializer.Serialize(records);
        await _js.InvokeVoidAsync("localStorageHelper.setItem", RecordsKey, json);
    }

    // --- Lists (Lista) ---
    public async Task<List<UserList>> GetUserListsAsync()
    {
        var json = await _js.InvokeAsync<string>("localStorageHelper.getItem", ListsKey);
        return string.IsNullOrEmpty(json) ? new List<UserList>() : JsonSerializer.Deserialize<List<UserList>>(json) ?? new();
    }

    public async Task SaveUserListsAsync(List<UserList> lists)
    {
        var json = JsonSerializer.Serialize(lists);
        await _js.InvokeVoidAsync("localStorageHelper.setItem", ListsKey, json);
    }
}