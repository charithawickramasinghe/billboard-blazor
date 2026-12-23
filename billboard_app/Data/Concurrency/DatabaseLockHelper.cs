using billboard_app.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace billboard_app.Data.Concurrency;

public static class DatabaseLockHelper
{
    public static async Task<Company?> LockCompanyForReadAsync(
        ApplicationDbContext context,
        Guid companyId)
    {
        EnsureTransaction(context);

        var companies = await context.Companies
            .FromSqlInterpolated($"""
                                  SELECT *
                                  FROM public."Company"
                                  WHERE "Id" = {companyId}
                                  FOR SHARE
                                  """)
            .AsNoTracking()
            .ToListAsync();

        return companies.SingleOrDefault();
    }

    public static async Task<Outlet?> LockOutletAsync(
        ApplicationDbContext context,
        Guid companyId,
        Guid outletId)
    {
        EnsureTransaction(context);

        var outlets = await context.Outlets
            .FromSqlInterpolated($"""
                                  SELECT *
                                  FROM public.outlets
                                  WHERE "CompanyId" = {companyId}
                                      AND "Id" = {outletId}
                                  FOR UPDATE
                                  """)
            .AsTracking()
            .ToListAsync();

        return outlets.SingleOrDefault();
    }

    private static void EnsureTransaction(
        ApplicationDbContext context)
    {
        if (context.Database.CurrentTransaction == null)
        {
            throw new InvalidOperationException(
                "A database transaction is required " +
                "before acquiring a row lock.");
        }
    }
}