using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using OrderManagement.API.Data;

namespace OrderManagement.API.Services;

public class TraceAuditService
{
    private readonly OrderManagementDbContext _db;
    public TraceAuditService(OrderManagementDbContext db) { _db = db; }

    public async Task SaveLineTraceAsync(string salesContext, object trace, int? userId = null, string? username = null)
    {
        var json = JsonSerializer.Serialize(trace, new JsonSerializerOptions { WriteIndented = false });
        _db.AuditLogs.Add(new API.Models.AuditLog
        {
            EntityType = "PricingTrace",
            EntityId = salesContext,
            Action = "TRACE",
            UserId = userId,
            Username = username,
            Changes = json,
            Timestamp = DateTime.Now
        });
        await _db.SaveChangesAsync();
    }
}


