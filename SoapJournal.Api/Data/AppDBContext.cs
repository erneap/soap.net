using System;
using Microsoft.EntityFrameworkCore;
using SoapJournal.Library.Bible;
using SoapJournal.Library.Entries;
using SoapJournal.Library.Users;

namespace SoapJournal.Api.Data;

public class AppDBContext(DbContextOptions<AppDBContext> options) : DbContext(options)
{
    public DbSet<EntryDB> entries => Set<EntryDB>();
    public DbSet<UserDB> users => Set<UserDB>();
    public DbSet<BookDB> books => Set<BookDB>();
    public DbSet<PlanDB> plans => Set<PlanDB>();
    public DbSet<Translation> translations => Set<Translation>();
    public DbSet<Question> questions => Set<Question>();
}
