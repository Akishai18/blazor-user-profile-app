using System.Collections.Concurrent;
using BtnxApp.Models;


namespace BtnxApp.Services;

public static class UserStore
{
    public static ConcurrentDictionary<int, User> Users { get; } = new();
}
