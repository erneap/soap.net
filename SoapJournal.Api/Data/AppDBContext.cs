using System;
using Microsoft.EntityFrameworkCore;
using SoapJournal.Library.Entries;
using SoapJournal.Library.Users;

namespace SoapJournal.Api.Data;

public class AppDBContext(DbContextOptions<AppDBContext> options) : DbContext(options)
{
    public DbSet<EntryDB> entries => Set<EntryDB>();
    public DbSet<UserDB> users => Set<UserDB>();
}
