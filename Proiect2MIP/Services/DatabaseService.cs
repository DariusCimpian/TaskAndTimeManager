using System;
using System.Collections.Generic;
using System.Text;
using SQLite;
using Proiect2MIP.Models; 

namespace Proiect2MIP.Services; 

public class DatabaseService
{
    private SQLiteAsyncConnection _database;

    async Task Init()
    {
        if (_database is not null)
            return;

        _database = new SQLiteAsyncConnection(Constants.DatabasePath, Constants.Flags);

        await _database.CreateTableAsync<Subject>();
        await _database.CreateTableAsync<StudyTask>();
        await _database.CreateTableAsync<StudySession>();
    }

    // --- SUBJECTS ---
    public async Task<List<Subject>> GetSubjectsAsync()
    {
        await Init();
        return await _database.Table<Subject>().ToListAsync();
    }

    public async Task<int> SaveSubjectAsync(Subject item)
    {
        await Init();
        return item.Id != 0 ? await _database.UpdateAsync(item) : await _database.InsertAsync(item);
    }

    public async Task<int> DeleteSubjectAsync(Subject item)
    {
        await Init();
        return await _database.DeleteAsync(item);
    }

    // --- TASKS ---
    public async Task<List<StudyTask>> GetTasksAsync()
    {
        await Init();
        return await _database.Table<StudyTask>().ToListAsync();
    }

    public async Task<List<StudyTask>> GetTasksBySubjectAsync(int subjectId)
    {
        await Init();
        return await _database.Table<StudyTask>().Where(t => t.SubjectId == subjectId).ToListAsync();
    }

    public async Task<int> SaveTaskAsync(StudyTask item)
    {
        await Init();
        return item.Id != 0 ? await _database.UpdateAsync(item) : await _database.InsertAsync(item);
    }

    public async Task<int> DeleteTaskAsync(StudyTask item)
    {
        await Init();
        return await _database.DeleteAsync(item);
    }

    // --- SESSIONS ---
    public async Task<int> SaveSessionAsync(StudySession item)
    {
        await Init();
        return await _database.InsertAsync(item);
    }

    public async Task<List<StudySession>> GetSessionsAsync()
    {
        await Init();
        return await _database.Table<StudySession>().OrderByDescending(x => x.StartTime).ToListAsync();
    }
}