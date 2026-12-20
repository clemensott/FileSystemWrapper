using System;

namespace FileSystemCommon.Services.Database.Models;

public record ServerModel(int Id, string Name, string BaseUrl, string Username, string Password);